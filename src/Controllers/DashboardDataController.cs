using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/dashboard")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class DashboardDataController : ControllerBase
    {
        private const int MinimumRecentNewsCount = 3;
        private const decimal MaxDailyMoverPercent = 10m;
        private readonly ApplicationDbContext _context;

        public DashboardDataController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("market-movers")]
        public async Task<IActionResult> GetMarketMovers()
        {
            Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            Response.Headers.Pragma = "no-cache";

            var trTime = DateTime.UtcNow.AddHours(3);
            var expectedMarketDate = GetExpectedMarketDate(trTime);
            var movers = await _context.MarketMovers
                .AsNoTracking()
                .Where(m => m.YuzdelikDegisim >= -MaxDailyMoverPercent && m.YuzdelikDegisim <= MaxDailyMoverPercent)
                .OrderBy(m => m.IsGainer ? 0 : 1)
                .ThenBy(m => m.Sira)
                .ToListAsync();

            var lastUpdated = movers
                .Select(m => (DateTime?)m.SonGuncelleme)
                .Max();
            var now = DateTime.UtcNow;
            var isStale = lastUpdated == null || (now - lastUpdated.Value).TotalMinutes > 30;

            return Ok(new
            {
                lastUpdated,
                isStale,
                sourceLabel = BuildMarketDataLabel(trTime),
                state = movers.Any() ? (isStale ? "stale" : "ready") : "connecting",
                gainers = PickThreeMovers(movers, expectedMarketDate, true)
                    .Select((m, index) => ToMoverDto(m, index + 1)),
                losers = PickThreeMovers(movers, expectedMarketDate, false)
                    .Select((m, index) => ToMoverDto(m, index + 1))
            });
        }

        [HttpGet("market-sentiment")]
        public async Task<IActionResult> GetMarketSentiment()
        {
            Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            Response.Headers.Pragma = "no-cache";

            var latest = await _context.AIDuyarlilikler
                .AsNoTracking()
                .OrderByDescending(a => a.Tarih)
                .ThenByDescending(a => a.Id)
                .FirstOrDefaultAsync();

            var recentNewsCount = await _context.HaberAnalizleri
                .AsNoTracking()
                .Include(a => a.Haber)
                .CountAsync(a =>
                    a.Haber != null &&
                    a.Haber.YayinTarihi >= DateTime.UtcNow.AddHours(-72) &&
                    !a.IsManipulative &&
                    !a.IsLowQuality);

            var recentSignals = await _context.HaberAnalizleri
                .AsNoTracking()
                .Include(a => a.Haber)
                .Where(a =>
                    a.Haber != null &&
                    a.Haber.YayinTarihi >= DateTime.UtcNow.AddHours(-72) &&
                    !a.IsManipulative &&
                    !a.IsLowQuality)
                .OrderByDescending(a => a.Haber!.YayinTarihi)
                .Take(6)
                .ToListAsync();

            if (latest == null)
            {
                return Ok(new
                {
                    state = "connecting",
                    decision = "Hazirlaniyor",
                    status = "Veri Kaynagina Baglaniliyor",
                    message = "Piyasa duyarliligi icin haber akisi ve teknik veri kaynaklari senkronize ediliyor.",
                    recentNewsCount,
                    requiredNewsCount = MinimumRecentNewsCount,
                    confidenceScore = 0,
                    report = BuildSentimentReport(null, recentNewsCount, recentSignals)
                });
            }

            var state = latest.HasEnoughData
                ? "ready"
                : recentNewsCount < MinimumRecentNewsCount ? "connecting" : "insufficient";
            var message = latest.HasEnoughData
                ? latest.AIOzet
                : "Veri kaynagina baglaniliyor. Haber akisi, teknik veri ve sentiment sinyalleri tamamlaninca analiz otomatik guncellenecek.";

            return Ok(new
            {
                state,
                decision = latest.YatirimKarari,
                status = latest.TahminEdilenDurum,
                message,
                technicalSummary = latest.TeknikAnalizOzeti,
                newsImpact = latest.HaberEtkisi,
                riskFactors = latest.RiskFaktorleri,
                confidenceScore = latest.GuvenSkoru,
                hasEnoughData = latest.HasEnoughData,
                generatedAt = latest.Tarih,
                vakit = latest.Vakit,
                recentNewsCount,
                requiredNewsCount = MinimumRecentNewsCount,
                report = BuildSentimentReport(latest, recentNewsCount, recentSignals)
            });
        }

        private static object ToMoverDto(YTDAkademi.Models.MarketMover mover, int rank)
        {
            return new
            {
                rank,
                symbol = mover.Sembol,
                title = mover.Baslik,
                price = mover.Fiyat,
                changePercent = mover.YuzdelikDegisim,
                changeAmount = mover.MiktarDegisim,
                isGainer = mover.IsGainer,
                updatedAt = mover.SonGuncelleme
            };
        }

        private static List<YTDAkademi.Models.MarketMover> PickThreeMovers(
            List<YTDAkademi.Models.MarketMover> movers,
            DateTime expectedMarketDate,
            bool isGainer)
        {
            var candidates = movers
                .Where(m => m.IsGainer == isGainer)
                .OrderByDescending(m => m.Tarih == expectedMarketDate)
                .ThenByDescending(m => m.SonGuncelleme)
                .ThenBy(m => isGainer ? -m.YuzdelikDegisim : m.YuzdelikDegisim)
                .GroupBy(m => m.Sembol)
                .Select(g => g.First())
                .ToList();

            return (isGainer
                    ? candidates.OrderByDescending(m => m.YuzdelikDegisim)
                    : candidates.OrderBy(m => m.YuzdelikDegisim))
                .Take(3)
                .ToList();
        }

        private static string BuildMarketDataLabel(DateTime trTime)
        {
            var expectedMarketDate = GetExpectedMarketDate(trTime);
            if (expectedMarketDate.DayOfWeek == DayOfWeek.Friday &&
                (trTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
                 trTime.DayOfWeek == DayOfWeek.Monday && trTime.Hour < 10))
            {
                return "Cuma kapanis";
            }

            return trTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || trTime.Hour < 10 || trTime.Hour > 18
                ? "Son kapanis"
                : "Guncel veri";
        }

        private static DateTime GetExpectedMarketDate(DateTime trTime)
        {
            var date = trTime.Date;

            return trTime.DayOfWeek switch
            {
                DayOfWeek.Saturday => date.AddDays(-1),
                DayOfWeek.Sunday => date.AddDays(-2),
                DayOfWeek.Monday when trTime.Hour < 10 => date.AddDays(-3),
                _ when trTime.Hour < 10 => PreviousBusinessDay(date),
                _ => date
            };
        }

        private static DateTime PreviousBusinessDay(DateTime date)
        {
            var previous = date.AddDays(-1);
            while (previous.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                previous = previous.AddDays(-1);
            }

            return previous;
        }

        private static object BuildSentimentReport(
            AIDuyarlilik? latest,
            int recentNewsCount,
            IReadOnlyCollection<HaberAnalizi> recentSignals)
        {
            return new
            {
                title = "AI Piyasa Duyarliligi Raporu",
                generatedAt = latest?.Tarih,
                session = latest?.Vakit ?? "Hazirlaniyor",
                status = latest?.TahminEdilenDurum ?? "Veri Kaynagina Baglaniliyor",
                decision = latest?.YatirimKarari ?? "Hazirlaniyor",
                confidenceScore = latest?.GuvenSkoru ?? 0,
                summary = latest?.AIOzet ?? "Analiz icin teknik veri ve haber sinyalleri senkronize ediliyor.",
                schedule = "AI sonucu gunde iki kez uretilir: acilis slotu 11:00, kapanis slotu 18:00 (TR saati). Hisse fiyatlari bundan bagimsiz olarak piyasa saatlerinde 5 dakikalik araliklarla yenilenir.",
                methodology = new[]
                {
                    "Teknik skor: BIST100 son kapanisi, 20/50 gunluk hareketli ortalamalar, son 1 yil getirisi ve 20 gunluk volatilite birlikte okunur.",
                    "Haber skoru: Son 72 saatteki manipulatif/dusuk kaliteli olmayan haberler sentiment ve onem derecesine gore agirliklandirilir.",
                    "Anlik trend: Guncel BIST100 yuzdesel degisimi pozitif/negatif piyasa ivmesi olarak skora eklenir.",
                    "Karar: teknik skor + haber skoru + anlik trend toplamindan EVET, RISKLI veya HAYIR uretilir."
                },
                inputs = new
                {
                    indexChangePercent = latest?.EndeksDegisimi ?? 0,
                    newsSentimentScore = latest?.HaberPuani ?? 0,
                    recentNewsCount,
                    requiredNewsCount = MinimumRecentNewsCount,
                    technicalSummary = latest?.TeknikAnalizOzeti ?? "Teknik veri bekleniyor.",
                    newsImpact = latest?.HaberEtkisi ?? "Haber analizi bekleniyor.",
                    riskFactors = latest?.RiskFaktorleri ?? "Risk faktorleri henuz uretilmedi."
                },
                newsSignals = recentSignals.Select(ToNewsSignalDto),
                limitations = new[]
                {
                    "Bu cikti yatirim tavsiyesi degildir; egitim ve simulasyon amaclidir.",
                    "Haber basliklari ile fiyat hareketleri korelasyon sinyali uretir, kesin nedensellik kanitlamaz.",
                    "Haber akisi eksikse veya veri kaynagi gecikirse guven skoru dusurulur."
                }
            };
        }

        private static object ToNewsSignalDto(HaberAnalizi signal)
        {
            return new
            {
                title = signal.Haber?.Baslik ?? "Baslik yok",
                source = signal.Haber?.Kaynak ?? "Bilinmeyen kaynak",
                category = signal.Haber?.Kategori ?? "Genel",
                publishedAt = signal.Haber?.YayinTarihi,
                sentiment = signal.Sentiment,
                sentimentScore = signal.SentimentScore,
                importance = signal.OnemDerecesi,
                impact = BuildNewsSignalImpact(signal)
            };
        }

        private static string BuildNewsSignalImpact(HaberAnalizi signal)
        {
            var direction = signal.Sentiment switch
            {
                "Pozitif" => "pozitif",
                "Negatif" => "negatif",
                _ => "notr"
            };

            return $"{signal.OnemDerecesi}/5 onem derecesinde {direction} haber sinyali. Skora katkisi sentiment {signal.SentimentScore:N2} olarak yansitildi.";
        }
    }
}

