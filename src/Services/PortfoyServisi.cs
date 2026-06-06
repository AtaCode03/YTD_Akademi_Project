using System.Data;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public sealed class PortfoyServisi : IPortfoyServisi
    {
        private static readonly TimeSpan MaxQuoteFetchAge = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan MaxMarketTimestampLag = TimeSpan.FromMinutes(30);

        private readonly ApplicationDbContext _context;
        private readonly IPiyasaServisi _piyasaServisi;

        public PortfoyServisi(
            ApplicationDbContext context,
            IPiyasaServisi piyasaServisi)
        {
            _context = context;
            _piyasaServisi = piyasaServisi;
        }

        public async Task<PortfoyIslemSonucu> HisseAl(
            Guid kullaniciId,
            string sembol,
            int miktar,
            CancellationToken cancellationToken = default)
        {
            var normalizedSymbol = ValidateAndNormalize(kullaniciId, sembol, miktar);
            var quote = await GetLiveExecutionQuoteAsync(normalizedSymbol, cancellationToken);
            var executionPrice = RoundPrice(quote.Price);
            var total = RoundMoney(executionPrice * miktar);
            var executionTime = DateTime.UtcNow;

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                var wallet = await GetOrCreateWalletAsync(kullaniciId, cancellationToken);
                if (total > wallet.CashBalance)
                {
                    throw new InsufficientBalanceException(total, wallet.CashBalance);
                }

                var portfolio = await _context.Portfoyler
                    .FirstOrDefaultAsync(
                        p => p.UserId == kullaniciId && p.Sembol == normalizedSymbol,
                        cancellationToken);

                wallet.CashBalance = RoundMoney(wallet.CashBalance - total);

                if (portfolio == null)
                {
                    portfolio = new KullaniciPortfoy
                    {
                        UserId = kullaniciId,
                        Sembol = normalizedSymbol,
                        Miktar = miktar,
                        OrtalamaMaliyet = executionPrice
                    };

                    _context.Portfoyler.Add(portfolio);
                }
                else
                {
                    var eskiMaliyetTutari = portfolio.Miktar * portfolio.OrtalamaMaliyet;
                    var yeniMiktar = portfolio.Miktar + miktar;
                    portfolio.OrtalamaMaliyet = RoundCost(
                        (eskiMaliyetTutari + executionPrice * miktar) / yeniMiktar);
                    portfolio.Miktar = yeniMiktar;
                }

                AddHistory(
                    kullaniciId,
                    normalizedSymbol,
                    PortfoyIslemTipleri.Buy,
                    miktar,
                    executionPrice,
                    total,
                    executionTime,
                    realizedPnl: 0m);

                await SyncLegacyProfileBalanceAsync(kullaniciId, wallet.CashBalance, executionTime, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return BuildResult(
                    kullaniciId,
                    normalizedSymbol,
                    PortfoyIslemTipleri.Buy,
                    miktar,
                    executionPrice,
                    total,
                    wallet.CashBalance,
                    portfolio.Miktar,
                    portfolio.OrtalamaMaliyet,
                    realizedPnl: 0m,
                    executionTime,
                    quote);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task<PortfoyIslemSonucu> HisseSat(
            Guid kullaniciId,
            string sembol,
            int miktar,
            CancellationToken cancellationToken = default)
        {
            var normalizedSymbol = ValidateAndNormalize(kullaniciId, sembol, miktar);
            var quote = await GetLiveExecutionQuoteAsync(normalizedSymbol, cancellationToken);
            var executionPrice = RoundPrice(quote.Price);
            var total = RoundMoney(executionPrice * miktar);
            var executionTime = DateTime.UtcNow;

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                var wallet = await GetOrCreateWalletAsync(kullaniciId, cancellationToken);
                var portfolio = await _context.Portfoyler
                    .FirstOrDefaultAsync(
                        p => p.UserId == kullaniciId && p.Sembol == normalizedSymbol,
                        cancellationToken);

                if (portfolio == null || portfolio.Miktar < miktar)
                {
                    throw new InvalidOperationException("Satış için yeterli portföy adedi yok.");
                }

                var averageCostBeforeSell = portfolio.OrtalamaMaliyet;
                var realizedPnl = RoundMoney((executionPrice - averageCostBeforeSell) * miktar);

                wallet.CashBalance = RoundMoney(wallet.CashBalance + total);
                portfolio.Miktar -= miktar;

                var remainingQuantity = portfolio.Miktar;
                var remainingAverageCost = remainingQuantity > 0 ? averageCostBeforeSell : 0m;

                if (remainingQuantity == 0)
                {
                    _context.Portfoyler.Remove(portfolio);
                }

                AddHistory(
                    kullaniciId,
                    normalizedSymbol,
                    PortfoyIslemTipleri.Sell,
                    miktar,
                    executionPrice,
                    total,
                    executionTime,
                    realizedPnl);

                await SyncLegacyProfileBalanceAsync(kullaniciId, wallet.CashBalance, executionTime, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return BuildResult(
                    kullaniciId,
                    normalizedSymbol,
                    PortfoyIslemTipleri.Sell,
                    miktar,
                    executionPrice,
                    total,
                    wallet.CashBalance,
                    remainingQuantity,
                    remainingAverageCost,
                    realizedPnl,
                    executionTime,
                    quote);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        private async Task<KullaniciCuzdan> GetOrCreateWalletAsync(
            Guid kullaniciId,
            CancellationToken cancellationToken)
        {
            var wallet = await _context.KullaniciCuzdanlar
                .FirstOrDefaultAsync(c => c.KullaniciId == kullaniciId, cancellationToken);

            if (wallet != null)
            {
                return wallet;
            }

            var initialBalance = await _context.Profiller
                .AsNoTracking()
                .Where(p => p.UserId == kullaniciId)
                .Select(p => (decimal?)p.SimulationBalance)
                .FirstOrDefaultAsync(cancellationToken) ?? 0m;

            wallet = new KullaniciCuzdan
            {
                KullaniciId = kullaniciId,
                CashBalance = RoundMoney(initialBalance)
            };

            _context.KullaniciCuzdanlar.Add(wallet);
            return wallet;
        }

        private async Task SyncLegacyProfileBalanceAsync(
            Guid kullaniciId,
            decimal cashBalance,
            DateTime executionTime,
            CancellationToken cancellationToken)
        {
            var profile = await _context.Profiller
                .FirstOrDefaultAsync(p => p.UserId == kullaniciId, cancellationToken);

            if (profile == null)
            {
                return;
            }

            profile.SimulationBalance = cashBalance;
            profile.TotalTradesCount += 1;
            profile.UpdatedAt = executionTime;
        }

        private void AddHistory(
            Guid kullaniciId,
            string symbol,
            string side,
            int quantity,
            decimal executionPrice,
            decimal total,
            DateTime executionTime,
            decimal realizedPnl)
        {
            _context.IslemGecmisleri.Add(new IslemGecmisi
            {
                UserId = kullaniciId,
                Sembol = symbol,
                IslemTipi = side,
                Miktar = quantity,
                Fiyat = executionPrice,
                ToplamTutar = total,
                Tarih = executionTime,
                GerceklesenKarZarar = realizedPnl
            });
        }

        private static PortfoyIslemSonucu BuildResult(
            Guid kullaniciId,
            string symbol,
            string side,
            int quantity,
            decimal executionPrice,
            decimal total,
            decimal cashBalance,
            int remainingQuantity,
            decimal averageCost,
            decimal realizedPnl,
            DateTime executionTime,
            BistStockPriceDto quote)
        {
            return new PortfoyIslemSonucu
            {
                KullaniciId = kullaniciId,
                HisseSembol = symbol,
                IslemTipi = side,
                Miktar = quantity,
                Fiyat = executionPrice,
                ToplamTutar = total,
                CashBalance = cashBalance,
                KalanMiktar = remainingQuantity,
                OrtalamaMaliyet = averageCost,
                GerceklesenKarZarar = realizedPnl,
                IslemTarihi = executionTime,
                FiyatZamani = quote.RegularMarketTime,
                FiyatKaynagi = quote.Source
            };
        }

        private static string ValidateAndNormalize(Guid kullaniciId, string sembol, int miktar)
        {
            if (kullaniciId == Guid.Empty)
            {
                throw new ArgumentException("Kullanıcı kimliği geçersiz.", nameof(kullaniciId));
            }

            if (string.IsNullOrWhiteSpace(sembol))
            {
                throw new ArgumentException("Hisse sembolü zorunludur.", nameof(sembol));
            }

            if (miktar <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(miktar), "Miktar sıfırdan büyük olmalıdır.");
            }

            return sembol.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }

        private async Task<BistStockPriceDto> GetLiveExecutionQuoteAsync(
            string symbol,
            CancellationToken cancellationToken)
        {
            return await _piyasaServisi.FiyatGetirVeGuncelleAsync(symbol, cancellationToken);
        }

        private static bool IsExecutableQuote(
            BistStockPriceDto quote,
            DateTime utcNow,
            out string rejectMessage)
        {
            if (quote.Stale || quote.Price <= 0)
            {
                rejectMessage = "Canlı fiyat verisi alınamadı, işlem yapılamaz.";
                return false;
            }

            if (quote.FetchedAt == default ||
                utcNow - quote.FetchedAt.UtcDateTime > MaxQuoteFetchAge)
            {
                rejectMessage = "Canlı fiyat verisi bayat, işlem yapılamaz.";
                return false;
            }

            if (quote.RegularMarketTime == default ||
                utcNow - quote.RegularMarketTime.UtcDateTime > MaxMarketTimestampLag)
            {
                rejectMessage = "Piyasa fiyat zamanı bayat, işlem yapılamaz.";
                return false;
            }

            rejectMessage = string.Empty;
            return true;
        }

        private static decimal RoundPrice(decimal value)
        {
            return Math.Round(value, 4, MidpointRounding.AwayFromZero);
        }

        private static decimal RoundCost(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }

        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
