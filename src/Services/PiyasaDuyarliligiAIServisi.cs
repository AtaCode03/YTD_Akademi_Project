using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public class PiyasaDuyarliligiAIServisi
    {
        private const int MinimumTenYearTradingDays = 2400;
        private const int MinimumRecentNewsCount = 3;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PiyasaDuyarliligiAIServisi> _logger;

        public PiyasaDuyarliligiAIServisi(
            IServiceScopeFactory scopeFactory,
            ILogger<PiyasaDuyarliligiAIServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task DegerlendirVeKaydetAsync(bool isSabah)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var historicalDataService = scope.ServiceProvider.GetRequiredService<IHistoricalMarketDataService>();

                try
                {
                    await historicalDataService.EnsureBist100HistoryAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[AI Piyasa Analizi] Tarihsel veri senkronizasyonu basarisiz oldu; mevcut DB verisiyle yeterlilik kontrolu yapilacak.");
                }

                var analysis = await BuildAnalysisAsync(context, isSabah);
                var today = ToTurkeyTime(DateTime.UtcNow).Date;
                var vakit = isSabah ? "Sabah" : "Kapanis";

                var eskiData = await context.AIDuyarlilikler
                    .Where(a => a.Tarih == today && a.Vakit == vakit)
                    .ToListAsync();
                context.AIDuyarlilikler.RemoveRange(eskiData);

                context.AIDuyarlilikler.Add(analysis);
                await context.SaveChangesAsync();

                _logger.LogInformation(
                    "[AI Piyasa Analizi] Karar: {Karar}, Guven: {Guven}, YeterliVeri: {HasEnoughData}",
                    analysis.YatirimKarari,
                    analysis.GuvenSkoru,
                    analysis.HasEnoughData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yapay zeka piyasa analizi sirasinda hata olustu.");
            }
        }

        private static async Task<AIDuyarlilik> BuildAnalysisAsync(ApplicationDbContext context, bool isSabah)
        {
            var today = ToTurkeyTime(DateTime.UtcNow).Date;
            var vakit = isSabah ? "Sabah" : "Kapanis";
            var tenYearsAgo = DateTime.UtcNow.Date.AddYears(-10);

            var history = await context.Bist100HistoricalPrices
                .AsNoTracking()
                .Where(p => p.Date >= tenYearsAgo)
                .OrderBy(p => p.Date)
                .ToListAsync();

            var bist100 = await context.PiyasaOzetleri
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Sembol == "BIST100");

            var news = await context.HaberAnalizleri
                .AsNoTracking()
                .Include(a => a.Haber)
                .Where(a =>
                    a.Haber != null &&
                    a.Haber.YayinTarihi >= DateTime.UtcNow.AddHours(-72) &&
                    !a.IsManipulative &&
                    !a.IsLowQuality)
                .OrderByDescending(a => a.Haber!.YayinTarihi)
                .Take(30)
                .ToListAsync();

            var missingReasons = new List<string>();
            if (history.Count < MinimumTenYearTradingDays)
            {
                missingReasons.Add($"10 yillik BIST100 verisi yetersiz: {history.Count}/{MinimumTenYearTradingDays} gun.");
            }

            if (bist100 == null)
            {
                missingReasons.Add("Guncel BIST100 piyasa ozeti bulunamadi.");
            }

            if (missingReasons.Any())
            {
                return CreateInsufficientDataResult(today, vakit, missingReasons);
            }

            var technical = BuildTechnicalContext(history);
            var newsContext = BuildNewsContext(news);
            var currentTrendScore = BuildCurrentTrendScore(bist100!);
            var score = technical.Score + newsContext.Score + currentTrendScore;

            var decision = score switch
            {
                >= 2.2m => "EVET",
                <= -1.5m => "HAYIR",
                _ => "RISKLI"
            };

            var riskFactors = BuildRiskFactors(technical, newsContext, bist100!);
            var confidence = CalculateConfidence(history.Count, news.Count, technical, newsContext, score);
            var aiSummary = BuildAiSummary(decision, technical, newsContext, currentTrendScore, score, confidence, bist100!.YuzdelikDegisim);
            var durum = decision switch
            {
                "EVET" => "Iyimser",
                "HAYIR" => "Temkinli",
                _ => "Riskli"
            };

            return new AIDuyarlilik
            {
                Tarih = today,
                Vakit = vakit,
                EndeksDegisimi = (float)bist100!.YuzdelikDegisim,
                HaberPuani = (float)newsContext.AverageSentiment,
                TahminEdilenDurum = durum,
                YatirimKarari = decision,
                TeknikAnalizOzeti = technical.Summary,
                HaberEtkisi = newsContext.Summary,
                RiskFaktorleri = riskFactors,
                GuvenSkoru = confidence,
                HasEnoughData = true,
                AIOzet = aiSummary
            };
        }

        private static AIDuyarlilik CreateInsufficientDataResult(DateTime today, string vakit, List<string> missingReasons)
        {
            var reason = string.Join(" ", missingReasons);
            return new AIDuyarlilik
            {
                Tarih = today,
                Vakit = vakit,
                HaberPuani = 0,
                EndeksDegisimi = 0,
                TahminEdilenDurum = "Yeterli Veri Yok",
                YatirimKarari = "Yeterli Veri Yok",
                TeknikAnalizOzeti = reason,
                HaberEtkisi = "Yeterli ve kaliteli haber analizi olmadigi icin haber etkisi hesaplanmadi.",
                RiskFaktorleri = "Eksik veri nedeniyle risk faktorleri guvenilir sekilde uretilemedi.",
                GuvenSkoru = 0,
                HasEnoughData = false,
                AIOzet = $"Yeterli veri yok. {reason} Veriye dayanmayan yorum uretilmedi."
            };
        }

        private static TechnicalContext BuildTechnicalContext(List<Bist100HistoricalPrice> history)
        {
            var latest = history[^1];
            var last20 = history.TakeLast(20).ToList();
            var last50 = history.TakeLast(50).ToList();
            var last252 = history.TakeLast(Math.Min(252, history.Count)).ToList();

            var ma20 = last20.Average(p => p.Close);
            var ma50 = last50.Average(p => p.Close);
            var yearlyReturn = last252.First().Close > 0
                ? ((latest.Close - last252.First().Close) / last252.First().Close) * 100m
                : 0m;
            var avgVolatility20 = last20.Average(p => p.VolatilityPercent);
            var score = 0m;

            score += latest.Close >= ma20 ? 0.8m : -0.8m;
            score += ma20 >= ma50 ? 0.8m : -0.8m;
            score += yearlyReturn >= 0 ? 0.6m : -0.6m;
            score += avgVolatility20 <= 3m ? 0.4m : -0.5m;

            var summary =
                $"Son kapanis {latest.Close:N2}. 20 gunluk ortalama {ma20:N2}, 50 gunluk ortalama {ma50:N2}. " +
                $"Son 1 yil getiri %{yearlyReturn:N2}, 20 gunluk ortalama volatilite %{avgVolatility20:N2}.";

            return new TechnicalContext(score, summary, yearlyReturn, avgVolatility20);
        }

        private static NewsContext BuildNewsContext(List<HaberAnalizi> news)
        {
            var weightedScore = news.Sum(n => n.SentimentScore * Math.Max(1, n.OnemDerecesi));
            var weight = news.Sum(n => Math.Max(1, n.OnemDerecesi));
            var averageSentiment = weight > 0 ? weightedScore / weight : 0m;
            var macroCount = news.Count(n => n.Haber?.Kategori == "Makro");
            var companyCount = news.Count(n => n.Haber?.Kategori == "Sirket");
            var negativeImportantCount = news.Count(n => n.Sentiment == "Negatif" && n.OnemDerecesi >= 4);

            var score = averageSentiment * 2m;
            if (negativeImportantCount > 0)
            {
                score -= 0.7m;
            }

            var sentimentLabel = news.Count == 0 ? "notr" : averageSentiment switch
            {
                >= 0.2m => "pozitif",
                <= -0.2m => "negatif",
                _ => "notr"
            };

            var summary = news.Count == 0
                ? "Son 72 saatte yeterli kaliteli haber sinyali bulunamadi; haber etkisi notr kabul edildi ve guven skoru buna gore dusuruldu."
                : $"{news.Count} kaliteli haber incelendi. Agirlikli sentiment {sentimentLabel} ({averageSentiment:N2}). " +
                  $"Makro haber: {macroCount}, sirket haberi: {companyCount}, yuksek onemli negatif haber: {negativeImportantCount}.";

            return new NewsContext(score, summary, averageSentiment, negativeImportantCount);
        }

        private static decimal BuildCurrentTrendScore(PiyasaOzeti bist100)
        {
            if (bist100.YuzdelikDegisim >= 1m)
            {
                return 0.8m;
            }

            if (bist100.YuzdelikDegisim <= -1m)
            {
                return -0.8m;
            }

            return 0m;
        }

        private static string BuildRiskFactors(TechnicalContext technical, NewsContext news, PiyasaOzeti bist100)
        {
            var risks = new List<string>();
            if (technical.AverageVolatility20 > 3m)
            {
                risks.Add("20 gunluk volatilite yuksek.");
            }

            if (technical.YearlyReturn < 0)
            {
                risks.Add("Son 1 yillik teknik trend negatif.");
            }

            if (news.NegativeImportantNewsCount > 0)
            {
                risks.Add("Yuksek onemli negatif haber akisi var.");
            }

            if (bist100.YuzdelikDegisim < -1m)
            {
                risks.Add("Guncel BIST100 trendi negatif.");
            }

            return risks.Any() ? string.Join(" ", risks) : "Veri setinde belirgin bir yuksek risk sinyali one cikmadi.";
        }

        private static string BuildAiSummary(
            string decision,
            TechnicalContext technical,
            NewsContext news,
            decimal currentTrendScore,
            decimal totalScore,
            int confidence,
            decimal bistChange)
        {
            var technicalLabel = technical.Score >= 1m ? "pozitif" : technical.Score <= -1m ? "negatif" : "notr";
            var newsLabel = news.Score >= 0.4m ? "pozitif" : news.Score <= -0.4m ? "negatif" : "notr";
            var trendLabel = currentTrendScore > 0 ? "pozitif" : currentTrendScore < 0 ? "negatif" : "notr";

            return
                $"Sonuc {decision}: teknik sinyal {technicalLabel} ({technical.Score:N1}), haber sinyali {newsLabel} ({news.AverageSentiment:N2}), " +
                $"BIST100 gunluk trendi {trendLabel} (%{bistChange:N2}). Toplam skor {totalScore:N1}, guven %{confidence}. " +
                "Bu cikti yatirim tavsiyesi degildir; yalnizca fiyat, volatilite ve haber korelasyonlarinin egitim amacli ozetidir.";
        }

        private static int CalculateConfidence(
            int historyCount,
            int newsCount,
            TechnicalContext technical,
            NewsContext news,
            decimal score)
        {
            var confidence = 55;
            confidence += Math.Min(20, (historyCount - MinimumTenYearTradingDays) / 30);
            confidence += Math.Min(15, newsCount * 2);
            confidence -= newsCount < MinimumRecentNewsCount ? 10 : 0;
            confidence += Math.Abs(score) >= 2m ? 10 : 0;
            confidence -= technical.AverageVolatility20 > 4m ? 10 : 0;
            confidence -= news.NegativeImportantNewsCount > 1 ? 8 : 0;

            return Math.Clamp(confidence, 0, 95);
        }

        private static DateTime ToTurkeyTime(DateTime utcDateTime)
        {
            return utcDateTime.Kind == DateTimeKind.Local
                ? TimeZoneInfo.ConvertTimeToUtc(utcDateTime).AddHours(3)
                : utcDateTime.ToUniversalTime().AddHours(3);
        }

        private sealed record TechnicalContext(
            decimal Score,
            string Summary,
            decimal YearlyReturn,
            decimal AverageVolatility20);

        private sealed record NewsContext(
            decimal Score,
            string Summary,
            decimal AverageSentiment,
            int NegativeImportantNewsCount);
    }
}
