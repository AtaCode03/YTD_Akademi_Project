using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    /// <summary>
    /// Piyasa acildiktan sonra bekleyen emirleri guncel fiyatla otomatik gerceklestiren arka plan servisidir.
    /// </summary>
    public sealed class EmirGerceklestirmeServisi : BackgroundService
    {
        private static readonly TimeSpan MarketOpenTime = TimeSpan.FromHours(10);
        private static readonly TimeSpan MarketCloseTime = TimeSpan.FromHours(18);
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan MaxQuoteFetchAge = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan MaxMarketTimestampLag = TimeSpan.FromMinutes(30);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<EmirGerceklestirmeServisi> _logger;

        public EmirGerceklestirmeServisi(
            IServiceScopeFactory scopeFactory,
            ILogger<EmirGerceklestirmeServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        /// <summary>
        /// Hafta ici piyasa acik oldugunda bekleyen emirleri periyodik kontrol eder; veri gecikirse emirler beklemeye devam eder.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var trTime = TradingService.ConvertToTurkeyTime(DateTime.UtcNow);
                    if (IsBistOpen(trTime))
                    {
                        await ProcessPendingOrdersAsync(stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Bekleyen emir gerceklestirme dongusu hata verdi.");
                }

                await Task.Delay(CheckInterval, stoppingToken);
            }
        }

        /// <summary>
        /// Durumu Bekliyor olan emirleri bulur ve her emri kendi transaction'i icinde sonuca baglar.
        /// </summary>
        private async Task ProcessPendingOrdersAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var stockPriceService = scope.ServiceProvider.GetRequiredService<IBistStockPriceService>();

            var pendingOrderIds = await context.BekleyenEmirler
                .AsNoTracking()
                .Where(e => e.Durum == BekleyenEmirDurumlari.Bekliyor)
                .OrderBy(e => e.EmirTarihi)
                .Select(e => e.Id)
                .ToListAsync(cancellationToken);

            foreach (var orderId in pendingOrderIds)
            {
                try
                {
                    await ProcessSingleOrderAsync(
                        context,
                        stockPriceService,
                        orderId,
                        cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Bekleyen emir islenemedi. OrderId={OrderId}", orderId);
                }
            }
        }

        /// <summary>
        /// Tek bir bekleyen emri guncel acilis fiyatiyla hesaplar; para, portfoy ve islem gecmisi tek transaction icinde yazilir.
        /// </summary>
        private async Task ProcessSingleOrderAsync(
            ApplicationDbContext context,
            IBistStockPriceService stockPriceService,
            long orderId,
            CancellationToken cancellationToken)
        {
            var order = await context.BekleyenEmirler
                .FirstOrDefaultAsync(
                    e => e.Id == orderId && e.Durum == BekleyenEmirDurumlari.Bekliyor,
                    cancellationToken);
            if (order == null)
            {
                return;
            }

            var quote = await GetOpeningQuoteOrNullAsync(
                stockPriceService,
                order.Sembol,
                cancellationToken);
            if (quote == null)
            {
                return;
            }

            var executionPrice = Math.Round(quote.Price, 2, MidpointRounding.AwayFromZero);
            var total = Math.Round(executionPrice * order.Miktar, 2, MidpointRounding.AwayFromZero);
            var executionTime = DateTime.UtcNow;

            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var profile = await context.Profiller
                .FirstOrDefaultAsync(p => p.UserId == order.UserId, cancellationToken);
            if (profile == null)
            {
                return;
            }

            if (order.IslemTipi == "AL")
            {
                await ExecutePendingBuyAsync(
                    context,
                    order,
                    profile,
                    executionPrice,
                    total,
                    executionTime,
                    cancellationToken);
            }
            else if (order.IslemTipi == "SAT")
            {
                ExecutePendingSell(
                    context,
                    order,
                    profile,
                    executionPrice,
                    total,
                    executionTime);
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        /// <summary>
        /// AL emrinde acilis tutari bloke tutar + mevcut bakiye ile karsilanabiliyorsa portfoye ekler, aksi halde blokeyi iade edip iptal eder.
        /// </summary>
        private async Task ExecutePendingBuyAsync(
            ApplicationDbContext context,
            BekleyenEmir order,
            KullaniciBilgileri profile,
            decimal executionPrice,
            decimal total,
            DateTime executionTime,
            CancellationToken cancellationToken)
        {
            if (total > order.BlokeTutar + profile.SimulationBalance)
            {
                profile.SimulationBalance += order.BlokeTutar;
                profile.UpdatedAt = executionTime;
                order.Durum = BekleyenEmirDurumlari.IptalBakiyeYetersiz;
                _logger.LogWarning(
                    "Bekleyen AL emri bakiye yetersizligi nedeniyle iptal edildi. OrderId={OrderId}, UserId={UserId}, Symbol={Symbol}, Required={Required}, Blocked={Blocked}, Balance={Balance}",
                    order.Id,
                    order.UserId,
                    order.Sembol,
                    total,
                    order.BlokeTutar,
                    profile.SimulationBalance);
                return;
            }

            // Acilis fiyati tahmini fiyattan farkliysa aradaki fark kullanicinin kalan bakiyesinden dusulur veya iade edilir.
            profile.SimulationBalance -= total - order.BlokeTutar;

            var portfolio = await context.Portfoyler
                .FirstOrDefaultAsync(
                    p => p.UserId == order.UserId && p.Sembol == order.Sembol,
                    cancellationToken);

            ApplyBuyPosition(
                context,
                order.UserId,
                order.Sembol,
                order.Miktar,
                executionPrice,
                total,
                portfolio);

            MarkExecutedWithHistory(
                context,
                order,
                profile,
                executionPrice,
                total,
                executionTime);
        }

        /// <summary>
        /// SAT emrinde lotlar emir girisinde blokelendigi icin acilista sadece satis tutari bakiyeye eklenir.
        /// </summary>
        private void ExecutePendingSell(
            ApplicationDbContext context,
            BekleyenEmir order,
            KullaniciBilgileri profile,
            decimal executionPrice,
            decimal total,
            DateTime executionTime)
        {
            profile.SimulationBalance += total;
            MarkExecutedWithHistory(
                context,
                order,
                profile,
                executionPrice,
                total,
                executionTime);
        }

        /// <summary>
        /// Bekleyen emri Gerceklesti durumuna alir ve standart IslemGecmisi kaydi olusturur.
        /// </summary>
        private static void MarkExecutedWithHistory(
            ApplicationDbContext context,
            BekleyenEmir order,
            KullaniciBilgileri profile,
            decimal executionPrice,
            decimal total,
            DateTime executionTime)
        {
            order.Durum = BekleyenEmirDurumlari.Gerceklesti;
            profile.TotalTradesCount += 1;
            profile.UpdatedAt = executionTime;

            context.IslemGecmisleri.Add(new IslemGecmisi
            {
                UserId = order.UserId,
                Sembol = order.Sembol,
                IslemTipi = order.IslemTipi,
                Miktar = order.Miktar,
                Fiyat = executionPrice,
                ToplamTutar = total,
                Tarih = executionTime
            });
        }

        /// <summary>
        /// AL gerceklesmesinde yeni pozisyon acilir veya agirlikli ortalama maliyet formulu ile mevcut pozisyon guncellenir.
        /// </summary>
        private static void ApplyBuyPosition(
            ApplicationDbContext context,
            Guid userId,
            string symbol,
            int quantity,
            decimal executionPrice,
            decimal total,
            KullaniciPortfoy? portfolio)
        {
            if (portfolio == null)
            {
                context.Portfoyler.Add(new KullaniciPortfoy
                {
                    UserId = userId,
                    Sembol = symbol,
                    Miktar = quantity,
                    OrtalamaMaliyet = executionPrice
                });
                return;
            }

            // Yeni_Ortalama_Maliyet = ((Eski_Miktar * Eski_Maliyet) + (Yeni_Miktar * Islem_Fiyati)) / (Eski_Miktar + Yeni_Miktar)
            var previousCost = portfolio.Miktar * portfolio.OrtalamaMaliyet;
            var newQuantity = portfolio.Miktar + quantity;
            portfolio.OrtalamaMaliyet = Math.Round(
                (previousCost + total) / newQuantity,
                2,
                MidpointRounding.AwayFromZero);
            portfolio.Miktar = newQuantity;
        }

        /// <summary>
        /// Acilis emri icin guncel fiyat alinabilir ve stale degilse islem fiyatina izin verir.
        /// </summary>
        private async Task<BistStockPriceDto?> GetOpeningQuoteOrNullAsync(
            IBistStockPriceService stockPriceService,
            string symbol,
            CancellationToken cancellationToken)
        {
            try
            {
                var quote = await stockPriceService.GetPriceAsync(
                    symbol,
                    forceRefresh: true,
                    cancellationToken);

                if (IsExecutableOpeningQuote(quote, DateTime.UtcNow))
                {
                    return quote;
                }

                _logger.LogWarning(
                    "Bekleyen emir icin fiyat bayat veya gecersiz. Symbol={Symbol}, Stale={Stale}, Price={Price}, FetchedAt={FetchedAt}, MarketTime={MarketTime}",
                    symbol,
                    quote.Stale,
                    quote.Price,
                    quote.FetchedAt,
                    quote.RegularMarketTime);
            }
            catch (BistStockPriceUnavailableException ex)
            {
                _logger.LogWarning(ex, "Bekleyen emir icin fiyat alinamadi. Symbol={Symbol}", symbol);
            }

            return null;
        }

        /// <summary>
        /// Acilis gerceklesmesinde fiyat stale olmamali, pozitif olmali ve kisa sure once alinmis piyasa zamanina sahip olmalidir.
        /// </summary>
        private static bool IsExecutableOpeningQuote(BistStockPriceDto quote, DateTime utcNow)
        {
            return !quote.Stale &&
                quote.Price > 0 &&
                quote.FetchedAt != default &&
                quote.RegularMarketTime != default &&
                utcNow - quote.FetchedAt.UtcDateTime <= MaxQuoteFetchAge &&
                utcNow - quote.RegularMarketTime.UtcDateTime <= MaxMarketTimestampLag;
        }

        /// <summary>
        /// BIST hafta ici 10:00-18:00 araliginda acik kabul edilir.
        /// </summary>
        private static bool IsBistOpen(DateTime trTime)
        {
            return trTime.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) &&
                trTime.TimeOfDay >= MarketOpenTime &&
                trTime.TimeOfDay < MarketCloseTime;
        }
    }
}
