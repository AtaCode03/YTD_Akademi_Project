using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public sealed class BistStockPriceService : IBistStockPriceService
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
        private const string CacheKey = "bist100-stock-prices-yahoo";

        private readonly IMemoryCache _cache;
        private readonly IBistStockDataProvider _provider;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BistStockPriceService> _logger;
        private readonly SemaphoreSlim _refreshLock = new(1, 1);
        private IReadOnlyList<BistStockPriceDto>? _lastGoodQuotes;

        public BistStockPriceService(
            IMemoryCache cache,
            IBistStockDataProvider provider,
            IServiceScopeFactory scopeFactory,
            ILogger<BistStockPriceService> logger)
        {
            _cache = cache;
            _provider = provider;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task<IReadOnlyList<BistStockPriceDto>> GetBist100PricesAsync(
            bool forceRefresh = false,
            CancellationToken cancellationToken = default)
        {
            if (!forceRefresh &&
                _cache.TryGetValue(CacheKey, out IReadOnlyList<BistStockPriceDto>? cachedQuotes) &&
                cachedQuotes is { Count: > 0 })
            {
                return cachedQuotes;
            }

            await _refreshLock.WaitAsync(cancellationToken);
            try
            {
                if (!forceRefresh &&
                    _cache.TryGetValue(CacheKey, out cachedQuotes) &&
                    cachedQuotes is { Count: > 0 })
                {
                    return cachedQuotes;
                }

                try
                {
                    var quotes = await _provider.GetPricesAsync(Bist100Symbols.Symbols, cancellationToken);
                    if (quotes.Count > 0)
                    {
                        SetFreshCache(quotes);
                        await PersistQuotesAsync(quotes, cancellationToken);
                        return quotes;
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "BIST100 Yahoo Finance refresh failed. Returning stale in-memory cache if available.");
                }

                if (_lastGoodQuotes is { Count: > 0 })
                {
                    return MarkStale(_lastGoodQuotes);
                }

                throw new BistStockPriceUnavailableException("Veri alınamadı.");
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public async Task<BistStockPriceDto> GetPriceAsync(
            string symbol,
            bool forceRefresh = false,
            CancellationToken cancellationToken = default)
        {
            var normalizedSymbol = NormalizeSymbol(symbol);
            if (!Bist100Symbols.Symbols.Contains(normalizedSymbol, StringComparer.OrdinalIgnoreCase))
            {
                throw new BistStockPriceUnavailableException("Hisse bulunamadı.");
            }

            if (!forceRefresh &&
                _cache.TryGetValue(CacheKey, out IReadOnlyList<BistStockPriceDto>? cachedQuotes) &&
                cachedQuotes is { Count: > 0 })
            {
                var cached = cachedQuotes.FirstOrDefault(q => q.Symbol.Equals(normalizedSymbol, StringComparison.OrdinalIgnoreCase));
                if (cached != null)
                {
                    return cached;
                }
            }

            try
            {
                var quotes = await _provider.GetPricesAsync(new[] { normalizedSymbol }, cancellationToken);
                var quote = quotes.FirstOrDefault(q => q.Symbol.Equals(normalizedSymbol, StringComparison.OrdinalIgnoreCase));
                if (quote != null)
                {
                    await MergeIntoCacheAsync(quote, cancellationToken);
                    return quote;
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Yahoo Finance refresh failed for {Symbol}. Returning stale cache if available.", normalizedSymbol);
            }

            var staleQuote = _lastGoodQuotes?
                .FirstOrDefault(q => q.Symbol.Equals(normalizedSymbol, StringComparison.OrdinalIgnoreCase));
            if (staleQuote != null)
            {
                return MarkStale(staleQuote);
            }

            throw new BistStockPriceUnavailableException("Veri alınamadı.");
        }

        private async Task MergeIntoCacheAsync(BistStockPriceDto quote, CancellationToken cancellationToken)
        {
            var currentQuotes = _lastGoodQuotes?.ToList();

            if (currentQuotes is null || currentQuotes.Count == 0)
            {
                currentQuotes = _cache.TryGetValue(CacheKey, out IReadOnlyList<BistStockPriceDto>? cachedQuotes) && cachedQuotes is { Count: > 0 }
                    ? cachedQuotes.ToList()
                    : new List<BistStockPriceDto>();
            }

            var existingIndex = currentQuotes.FindIndex(q => q.Symbol.Equals(quote.Symbol, StringComparison.OrdinalIgnoreCase));
            if (existingIndex >= 0)
            {
                currentQuotes[existingIndex] = quote;
            }
            else
            {
                currentQuotes.Add(quote);
            }

            var sortedQuotes = currentQuotes
                .OrderBy(q => Array.IndexOf(Bist100Symbols.Symbols, q.Symbol))
                .ToList();
            SetFreshCache(sortedQuotes);
            await PersistQuotesAsync(new[] { quote }, cancellationToken);
        }

        private void SetFreshCache(IReadOnlyList<BistStockPriceDto> quotes)
        {
            var freshQuotes = quotes.Select(q => q with { Stale = false }).ToList();
            _lastGoodQuotes = freshQuotes;
            _cache.Set(CacheKey, freshQuotes, CacheDuration);
        }

        private async Task PersistQuotesAsync(
            IReadOnlyList<BistStockPriceDto> quotes,
            CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var symbols = quotes.Select(q => q.Symbol).ToArray();
                var companyNames = await context.BistStocks
                    .AsNoTracking()
                    .Where(stock => symbols.Contains(stock.Symbol))
                    .ToDictionaryAsync(stock => stock.Symbol, stock => stock.CompanyName, cancellationToken);

                var existingRows = await context.MarketMovers
                    .Where(row => symbols.Contains(row.Sembol))
                    .ToListAsync(cancellationToken);
                var existingBySymbol = existingRows
                    .GroupBy(row => row.Sembol, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

                var allKnownQuotes = (_lastGoodQuotes ?? quotes)
                    .Where(q => symbols.Contains(q.Symbol) || quotes.All(x => x.Symbol != q.Symbol))
                    .ToList();
                var gainerRanks = allKnownQuotes
                    .Where(q => q.ChangePercent >= 0)
                    .OrderByDescending(q => q.ChangePercent)
                    .Select((q, index) => (q.Symbol, Rank: index + 1))
                    .ToDictionary(x => x.Symbol, x => x.Rank, StringComparer.OrdinalIgnoreCase);
                var loserRanks = allKnownQuotes
                    .Where(q => q.ChangePercent < 0)
                    .OrderBy(q => q.ChangePercent)
                    .Select((q, index) => (q.Symbol, Rank: index + 1))
                    .ToDictionary(x => x.Symbol, x => x.Rank, StringComparer.OrdinalIgnoreCase);

                foreach (var quote in quotes)
                {
                    if (!existingBySymbol.TryGetValue(quote.Symbol, out var row))
                    {
                        row = new MarketMover { Sembol = quote.Symbol };
                        context.MarketMovers.Add(row);
                    }

                    row.Tarih = quote.RegularMarketTime.Date;
                    row.SonGuncelleme = quote.RegularMarketTime.UtcDateTime;
                    row.Baslik = companyNames.GetValueOrDefault(quote.Symbol, quote.Symbol);
                    row.Fiyat = quote.Price;
                    row.YuzdelikDegisim = quote.ChangePercent;
                    row.MiktarDegisim = quote.Change;
                    row.IsGainer = quote.ChangePercent >= 0;
                    row.Sira = row.IsGainer
                        ? gainerRanks.GetValueOrDefault(quote.Symbol, 999)
                        : loserRanks.GetValueOrDefault(quote.Symbol, 999);
                }

                await context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "BIST100 Yahoo quotes could not be persisted to MarketMovers.");
            }
        }

        private static IReadOnlyList<BistStockPriceDto> MarkStale(IReadOnlyList<BistStockPriceDto> quotes)
        {
            return quotes.Select(MarkStale).ToList();
        }

        private static BistStockPriceDto MarkStale(BistStockPriceDto quote)
        {
            return quote with { Stale = true };
        }

        private static string NormalizeSymbol(string symbol)
        {
            return symbol.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }
    }
}
