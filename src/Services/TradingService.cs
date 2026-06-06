using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public sealed class TradingService : ITradingService
    {
        private static readonly CultureInfo TrCulture = new("tr-TR");
        private static readonly TimeSpan MarketOpenTime = TimeSpan.FromHours(10);
        private static readonly TimeSpan MarketCloseTime = TimeSpan.FromHours(18);
        private static readonly TimeSpan MaxQuoteFetchAge = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan MaxMarketTimestampLag = TimeSpan.FromMinutes(30);
        private const decimal HighVolatilityPercent = 5m;
        private const int ConservativeRiskProfileLimit = 40;

        private readonly ApplicationDbContext _context;
        private readonly IBistStockPriceService _stockPriceService;
        private readonly IPortfoyServisi _portfoyServisi;
        private readonly ILogger<TradingService> _logger;

        public TradingService(
            ApplicationDbContext context,
            IBistStockPriceService stockPriceService,
            IPortfoyServisi portfoyServisi,
            ILogger<TradingService> logger)
        {
            _context = context;
            _stockPriceService = stockPriceService;
            _portfoyServisi = portfoyServisi;
            _logger = logger;
        }

        /// <summary>
        /// Merkezi emir akisini yonetir: piyasa aciksa aninda gerceklestirir, kapaliysa emri bloke ederek kuyruga alir.
        /// </summary>
        public async Task<TradingServiceResult> ExecuteAsync(
            Guid userId,
            HisseTradeRequest request,
            CancellationToken cancellationToken = default)
        {
            var symbol = NormalizeSymbol(request.Symbol ?? string.Empty);
            var side = (request.Side ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(symbol) || side is not ("AL" or "SAT") || request.Quantity <= 0)
            {
                return TradingServiceResult.Fail(
                    StatusCodes.Status400BadRequest,
                    "İşlem bilgileri eksik veya hatalı.");
            }

            if (!await IsTradableStockAsync(symbol, cancellationToken))
            {
                return TradingServiceResult.Fail(
                    StatusCodes.Status400BadRequest,
                    "Hisse bulunamadı.");
            }

            var marketStatus = GetMarketStatus(DateTime.UtcNow);
            if (marketStatus.IsOpen)
            {
                return await ExecuteImmediateOrderAsync(
                    userId,
                    symbol,
                    side,
                    request.Quantity,
                    cancellationToken);
            }

            return await QueuePendingOrderAsync(
                userId,
                symbol,
                side,
                request.Quantity,
                cancellationToken);
        }

        /// <summary>
        /// Piyasa acikken fiyat tazeligini dogrular ve emri tek transaction icinde portfoye/bakiyeye yansitir.
        /// </summary>
        private async Task<TradingServiceResult> ExecuteImmediateOrderAsync(
            Guid userId,
            string symbol,
            string side,
            int quantity,
            CancellationToken cancellationToken)
        {
            var quoteResult = await TryGetExecutableQuoteAsync(symbol, cancellationToken);
            if (!quoteResult.Success)
            {
                return quoteResult.Error!;
            }

            var quote = quoteResult.Quote!;

            var profile = await _context.Profiller
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
            if (profile == null)
            {
                return TradingServiceResult.Fail(
                    StatusCodes.Status401Unauthorized,
                    "Oturum bulunamadı.");
            }

            var riskWarning = await BuildRiskWarningAsync(profile, symbol, quote, cancellationToken);
            PortfoyIslemSonucu trade;

            try
            {
                trade = side == "AL"
                    ? await _portfoyServisi.HisseAl(userId, symbol, quantity, cancellationToken)
                    : await _portfoyServisi.HisseSat(userId, symbol, quantity, cancellationToken);
            }
            catch (BistStockPriceUnavailableException)
            {
                return TradingServiceResult.Fail(
                    StatusCodes.Status400BadRequest,
                    "Canlı fiyat verisi alınamadı, işlem yapılamaz.");
            }
            catch (InsufficientBalanceException ex)
            {
                return TradingServiceResult.Fail(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return TradingServiceResult.Fail(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (ArgumentException ex)
            {
                return TradingServiceResult.Fail(StatusCodes.Status400BadRequest, ex.Message);
            }

            var tradeCount = await _context.IslemGecmisleri
                .AsNoTracking()
                .CountAsync(i => i.UserId == userId, cancellationToken);

            return TradingServiceResult.Ok(new
            {
                status = "executed",
                message = side == "AL"
                    ? "Alış emri simülasyona işlendi."
                    : "Satış emri simülasyona işlendi.",
                balance = trade.CashBalance,
                balanceText = FormatCurrency(trade.CashBalance, 2),
                symbol,
                positionQuantity = trade.KalanMiktar,
                executionPrice = trade.Fiyat,
                executionPriceText = FormatCurrency(trade.Fiyat, 2),
                averageCost = trade.OrtalamaMaliyet,
                total = trade.ToplamTutar,
                realizedPnl = trade.GerceklesenKarZarar,
                priceTime = trade.FiyatZamani,
                priceSource = trade.FiyatKaynagi,
                totalTradesCount = tradeCount,
                positionMarketValueText = FormatCurrency(trade.Fiyat * trade.KalanMiktar, 2),
                riskWarning
            });
        }

        /// <summary>
        /// Piyasa kapaliyken emri reddetmek yerine referans son fiyatla bekleyen emir olarak saklar.
        /// </summary>
        private async Task<TradingServiceResult> QueuePendingOrderAsync(
            Guid userId,
            string symbol,
            string side,
            int quantity,
            CancellationToken cancellationToken)
        {
            var referencePriceResult = await TryGetReferencePriceAsync(symbol, cancellationToken);
            if (!referencePriceResult.Success)
            {
                return referencePriceResult.Error!;
            }

            var estimatedPrice = referencePriceResult.Price;

            // Kapali piyasa AL emri icin bloke tutar: Miktar * son bilinen/son kapanis fiyati.
            var blockedCash = side == "AL"
                ? Math.Round(estimatedPrice * quantity, 2, MidpointRounding.AwayFromZero)
                : 0m;

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var profile = await _context.Profiller
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
            if (profile == null)
            {
                return TradingServiceResult.Fail(
                    StatusCodes.Status401Unauthorized,
                    "Oturum bulunamadı.");
            }

            var portfolio = await _context.Portfoyler
                .FirstOrDefaultAsync(p => p.UserId == userId && p.Sembol == symbol, cancellationToken);

            int positionQuantity;
            decimal averageCost;
            decimal blockedAmount;

            if (side == "AL")
            {
                if (profile.SimulationBalance < blockedCash)
                {
                    return TradingServiceResult.Fail(
                        StatusCodes.Status400BadRequest,
                        "Sanal bakiyeniz bu bekleyen emir için yetersiz.");
                }

                // AL emrinde nakit hemen dusulur; kullanici ayni bakiye ile gece boyunca ikinci emir giremez.
                profile.SimulationBalance -= blockedCash;
                positionQuantity = portfolio?.Miktar ?? 0;
                averageCost = portfolio?.OrtalamaMaliyet ?? 0m;
                blockedAmount = blockedCash;
            }
            else
            {
                if (portfolio == null || portfolio.Miktar < quantity)
                {
                    return TradingServiceResult.Fail(
                        StatusCodes.Status400BadRequest,
                        "Satış için yeterli portföy adedi yok.");
                }

                // SAT emrinde lot hemen portfoyden dusulur; ayni lotlar piyasa acilisina kadar tekrar satilamaz.
                (positionQuantity, averageCost) = ApplySellPosition(quantity, portfolio);
                blockedAmount = quantity;
            }

            _context.BekleyenEmirler.Add(new BekleyenEmir
            {
                UserId = userId,
                Sembol = symbol,
                IslemTipi = side,
                Miktar = quantity,
                TahminiFiyat = estimatedPrice,
                BlokeTutar = blockedCash,
                Durum = BekleyenEmirDurumlari.Bekliyor,
                EmirTarihi = DateTime.UtcNow
            });

            profile.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var tradeCount = await _context.IslemGecmisleri
                .AsNoTracking()
                .CountAsync(i => i.UserId == userId, cancellationToken);

            return TradingServiceResult.Ok(new
            {
                status = "queued",
                message = "Piyasa şu an kapalı. Emriniz alınmıştır ve piyasa açılışında güncel fiyattan gerçekleştirilecektir.",
                balance = profile.SimulationBalance,
                balanceText = FormatCurrency(profile.SimulationBalance, 2),
                symbol,
                positionQuantity,
                executionPrice = (decimal?)null,
                averageCost,
                estimatedPrice,
                blockedAmount,
                blockedAmountText = side == "AL" ? FormatCurrency(blockedCash, 2) : $"{quantity} lot",
                totalTradesCount = tradeCount,
                positionMarketValueText = FormatCurrency(estimatedPrice * positionQuantity, 2)
            });
        }

        /// <summary>
        /// AL emri portfoyde yoksa yeni pozisyon acar, varsa agirlikli ortalama maliyet formuluyle maliyeti gunceller.
        /// </summary>
        private (KullaniciPortfoy Portfolio, int PositionQuantity, decimal AverageCost) ApplyBuyPosition(
            Guid userId,
            string symbol,
            int quantity,
            decimal executionPrice,
            decimal total,
            KullaniciPortfoy? portfolio)
        {
            if (portfolio == null)
            {
                portfolio = new KullaniciPortfoy
                {
                    UserId = userId,
                    Sembol = symbol,
                    Miktar = quantity,
                    OrtalamaMaliyet = executionPrice
                };
                _context.Portfoyler.Add(portfolio);
            }
            else
            {
                // Yeni_Ortalama_Maliyet = ((Eski_Miktar * Eski_Maliyet) + (Yeni_Miktar * Islem_Fiyati)) / (Eski_Miktar + Yeni_Miktar)
                var previousCost = portfolio.Miktar * portfolio.OrtalamaMaliyet;
                var newQuantity = portfolio.Miktar + quantity;
                portfolio.OrtalamaMaliyet = Math.Round(
                    (previousCost + total) / newQuantity,
                    2,
                    MidpointRounding.AwayFromZero);
                portfolio.Miktar = newQuantity;
            }

            return (portfolio, portfolio.Miktar, portfolio.OrtalamaMaliyet);
        }

        /// <summary>
        /// SAT emrinde lotlari dusurur; pozisyon sifirlanirsa portfoy satirini siler.
        /// </summary>
        private (int PositionQuantity, decimal AverageCost) ApplySellPosition(
            int quantity,
            KullaniciPortfoy portfolio)
        {
            portfolio.Miktar -= quantity;
            if (portfolio.Miktar == 0)
            {
                _context.Portfoyler.Remove(portfolio);
                return (0, 0m);
            }

            return (portfolio.Miktar, portfolio.OrtalamaMaliyet);
        }

        /// <summary>
        /// Gerceklesen her emri fiyat, miktar, toplam tutar ve milisaniyeli UTC zamanla denetim izine ekler.
        /// </summary>
        private void AddTradeHistory(
            Guid userId,
            string symbol,
            string side,
            int quantity,
            decimal executionPrice,
            decimal total,
            DateTime executionTime)
        {
            _context.IslemGecmisleri.Add(new IslemGecmisi
            {
                UserId = userId,
                Sembol = symbol,
                IslemTipi = side,
                Miktar = quantity,
                Fiyat = executionPrice,
                ToplamTutar = total,
                Tarih = executionTime
            });
        }

        /// <summary>
        /// Anlik emirlerde stale veya gecersiz fiyati reddederek hatali piyasa fiyatiyla islem olusmasini engeller.
        /// </summary>
        private async Task<QuoteLookupResult> TryGetExecutableQuoteAsync(
            string symbol,
            CancellationToken cancellationToken)
        {
            BistStockPriceDto quote;
            try
            {
                quote = await _stockPriceService.GetPriceAsync(
                    symbol,
                    forceRefresh: true,
                    cancellationToken);
            }
            catch (BistStockPriceUnavailableException)
            {
                return QuoteLookupResult.Fail("Fiyat verisi alınamadı, işlem yapılamaz.");
            }

            if (!IsExecutableQuote(quote, DateTime.UtcNow, out var rejectMessage))
            {
                return QuoteLookupResult.Fail(rejectMessage);
            }

            return QuoteLookupResult.Ok(quote);
        }

        /// <summary>
        /// Bekleyen emir icin sadece referans fiyat gerekir; fiyat kesin gerceklesme fiyati olmadigi icin stale bayragi reddetme sebebi yapilmaz.
        /// </summary>
        private async Task<ReferencePriceResult> TryGetReferencePriceAsync(
            string symbol,
            CancellationToken cancellationToken)
        {
            try
            {
                var quote = await _stockPriceService.GetPriceAsync(
                    symbol,
                    forceRefresh: false,
                    cancellationToken);

                if (quote.Price <= 0)
                {
                    return ReferencePriceResult.Fail("Fiyat verisi alınamadı, emir alınamaz.");
                }

                return ReferencePriceResult.Ok(Math.Round(quote.Price, 2, MidpointRounding.AwayFromZero));
            }
            catch (BistStockPriceUnavailableException)
            {
                return ReferencePriceResult.Fail("Fiyat verisi alınamadı, emir alınamaz.");
            }
        }

        /// <summary>
        /// BIST evreninde olmayan veya pasif tanimli sembollere emir girilmesini engeller.
        /// </summary>
        private async Task<bool> IsTradableStockAsync(string symbol, CancellationToken cancellationToken)
        {
            var hasAnyStockRows = await _context.BistStocks
                .AsNoTracking()
                .AnyAsync(cancellationToken);
            if (!hasAnyStockRows)
            {
                return Bist100Symbols.Symbols.Contains(symbol, StringComparer.OrdinalIgnoreCase);
            }

            return await _context.BistStocks
                .AsNoTracking()
                .AnyAsync(s => s.IsActive && s.Symbol == symbol, cancellationToken);
        }

        /// <summary>
        /// Kullanici risk skoru dusuk ve hisse/AI riski yuksekse emri engellemeden loglanabilir bir uyari uretir.
        /// </summary>
        private async Task<string?> BuildRiskWarningAsync(
            KullaniciBilgileri profile,
            string symbol,
            BistStockPriceDto quote,
            CancellationToken cancellationToken)
        {
            var latestAi = await _context.AIDuyarlilikler
                .AsNoTracking()
                .OrderByDescending(a => a.Tarih)
                .ThenByDescending(a => a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            var riskProfileScore = profile.RiskProfileScore ?? 50;
            var highVolatility = Math.Abs(quote.ChangePercent) >= HighVolatilityPercent;
            var aiRisky = latestAi != null &&
                (latestAi.YatirimKarari.Equals("RISKLI", StringComparison.OrdinalIgnoreCase) ||
                 latestAi.YatirimKarari.Equals("HAYIR", StringComparison.OrdinalIgnoreCase) ||
                 latestAi.TahminEdilenDurum.Contains("Risk", StringComparison.OrdinalIgnoreCase) ||
                 latestAi.TahminEdilenDurum.Contains("Temkinli", StringComparison.OrdinalIgnoreCase) ||
                 latestAi.TahminEdilenDurum.Contains("Panik", StringComparison.OrdinalIgnoreCase));

            if (riskProfileScore >= ConservativeRiskProfileLimit || (!highVolatility && !aiRisky))
            {
                return null;
            }

            var warning = highVolatility
                ? "Risk profiliniz düşük; seçilen hissede gün içi oynaklık yüksek."
                : "Risk profiliniz düşük; AI piyasa duyarlılığı temkinli/riskli.";

            _logger.LogWarning(
                "Trading risk warning for user {UserId}, symbol {Symbol}. RiskProfileScore={RiskProfileScore}, ChangePercent={ChangePercent}, AiDecision={AiDecision}, AiStatus={AiStatus}",
                profile.UserId,
                symbol,
                riskProfileScore,
                quote.ChangePercent,
                latestAi?.YatirimKarari,
                latestAi?.TahminEdilenDurum);

            return warning;
        }

        /// <summary>
        /// Anlik emir icin fiyat hem pozitif hem de kisa sure once alinmis olmalidir; stale fiyatla islem yaptirilmaz.
        /// </summary>
        private static bool IsExecutableQuote(
            BistStockPriceDto quote,
            DateTime utcNow,
            out string rejectMessage)
        {
            if (quote.Stale || quote.Price <= 0)
            {
                rejectMessage = "Fiyat verisi alınamadı, işlem yapılamaz.";
                return false;
            }

            if (quote.FetchedAt == default ||
                utcNow - quote.FetchedAt.UtcDateTime > MaxQuoteFetchAge)
            {
                rejectMessage = "Fiyat verisi bayat, işlem yapılamaz.";
                return false;
            }

            if (quote.RegularMarketTime == default ||
                utcNow - quote.RegularMarketTime.UtcDateTime > MaxMarketTimestampLag)
            {
                rejectMessage = "Fiyat verisi bayat, işlem yapılamaz.";
                return false;
            }

            rejectMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// BIST seans kurali: hafta ici 10:00-18:00 arasi anlik islem, diger zamanlarda bekleyen emir.
        /// </summary>
        private static MarketStatus GetMarketStatus(DateTime utcNow)
        {
            var trTime = ConvertToTurkeyTime(utcNow);
            var isOpen = trTime.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) &&
                trTime.TimeOfDay >= MarketOpenTime &&
                trTime.TimeOfDay < MarketCloseTime;

            return new MarketStatus(isOpen);
        }

        /// <summary>
        /// Sunucu saatinden bagimsiz olarak piyasa kurallarini Turkiye saat diliminde hesaplar.
        /// </summary>
        internal static DateTime ConvertToTurkeyTime(DateTime utcNow)
        {
            var normalizedUtc = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(normalizedUtc, timeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                return TimeZoneInfo.ConvertTimeFromUtc(normalizedUtc, timeZone);
            }
            catch (InvalidTimeZoneException)
            {
                return normalizedUtc.AddHours(3);
            }
        }

        private static string NormalizeSymbol(string value)
        {
            return value.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }

        private static string FormatCurrency(decimal value, int decimalDigits)
        {
            return value.ToString($"N{decimalDigits}", TrCulture) + " TL";
        }

        private sealed record MarketStatus(bool IsOpen);

        private sealed record QuoteLookupResult(
            bool Success,
            BistStockPriceDto? Quote,
            TradingServiceResult? Error)
        {
            public static QuoteLookupResult Ok(BistStockPriceDto quote)
            {
                return new QuoteLookupResult(true, quote, null);
            }

            public static QuoteLookupResult Fail(string message)
            {
                return new QuoteLookupResult(
                    false,
                    null,
                    TradingServiceResult.Fail(StatusCodes.Status400BadRequest, message));
            }
        }

        private sealed record ReferencePriceResult(
            bool Success,
            decimal Price,
            TradingServiceResult? Error)
        {
            public static ReferencePriceResult Ok(decimal price)
            {
                return new ReferencePriceResult(true, price, null);
            }

            public static ReferencePriceResult Fail(string message)
            {
                return new ReferencePriceResult(
                    false,
                    0m,
                    TradingServiceResult.Fail(StatusCodes.Status400BadRequest, message));
            }
        }
    }
}
