using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public sealed class PiyasaServisi : IPiyasaServisi
    {
        private static readonly TimeSpan MaxQuoteFetchAge = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan MaxMarketTimestampLag = TimeSpan.FromMinutes(30);

        private readonly IBistStockPriceService _stockPriceService;

        public PiyasaServisi(IBistStockPriceService stockPriceService)
        {
            _stockPriceService = stockPriceService;
        }

        public async Task<BistStockPriceDto> FiyatGetirVeGuncelleAsync(
            string sembol,
            CancellationToken cancellationToken = default)
        {
            var normalizedSymbol = NormalizeSymbol(sembol);

            // forceRefresh: true eski cache fiyatindan emir gerceklesmesini engeller.
            var quote = await _stockPriceService.GetPriceAsync(
                normalizedSymbol,
                forceRefresh: true,
                cancellationToken);

            if (!IsExecutableQuote(quote, DateTime.UtcNow, out var rejectMessage))
            {
                throw new InvalidOperationException(rejectMessage);
            }

            return quote;
        }

        private static bool IsExecutableQuote(
            BistStockPriceDto quote,
            DateTime utcNow,
            out string rejectMessage)
        {
            if (quote.Stale || quote.Price <= 0)
            {
                rejectMessage = "Canli fiyat verisi alinamadi, islem yapilamaz.";
                return false;
            }

            if (quote.FetchedAt == default ||
                utcNow - quote.FetchedAt.UtcDateTime > MaxQuoteFetchAge)
            {
                rejectMessage = "Canli fiyat verisi bayat, islem yapilamaz.";
                return false;
            }

            if (quote.RegularMarketTime == default ||
                utcNow - quote.RegularMarketTime.UtcDateTime > MaxMarketTimestampLag)
            {
                rejectMessage = "Piyasa fiyat zamani bayat, islem yapilamaz.";
                return false;
            }

            rejectMessage = string.Empty;
            return true;
        }

        private static string NormalizeSymbol(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                throw new ArgumentException("Hisse sembolu zorunludur.", nameof(symbol));
            }

            return symbol.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }
    }
}
