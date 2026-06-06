using System.Xml;
using System.Net;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public class HaberGuncelleyici : BackgroundService
    {
        private static readonly (string Source, string Url)[] RssSources =
        {
            ("TRT Haber Ekonomi", "https://www.trthaber.com/ekonomi_articles.rss"),
            ("Bloomberg HT", "https://www.bloomberght.com/rss"),
            ("Investing TR", "https://tr.investing.com/rss/news_301.rss")
        };

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HaberGuncelleyici> _logger;
        private readonly TimeSpan _guncellemeAraligi = TimeSpan.FromMinutes(30);

        public HaberGuncelleyici(IServiceScopeFactory scopeFactory, ILogger<HaberGuncelleyici> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[HaberGuncelleyici] Servis baslatildi.");

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await HaberleriCekVeKaydetAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[HaberGuncelleyici] Hata olustu.");
                }

                await Task.Delay(_guncellemeAraligi, stoppingToken);
            }
        }

        private async Task HaberleriCekVeKaydetAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var newsAnalysis = scope.ServiceProvider.GetRequiredService<INewsAnalysisService>();

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            var yeniHaberler = new List<PiyasaHaberi>();

            foreach (var source in RssSources)
            {
                try
                {
                    var response = await httpClient.GetStringAsync(source.Url, cancellationToken);
                    yeniHaberler.AddRange(await ParseFeedAsync(context, newsAnalysis, source.Source, response, cancellationToken));
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[HaberGuncelleyici] {Source} RSS kaynagi okunamadi.", source.Source);
                }
            }

            if (!yeniHaberler.Any())
            {
                await EksikHaberAnalizleriniTamamlaAsync(context, newsAnalysis, cancellationToken);
                return;
            }

            context.PiyasaHaberleri.AddRange(yeniHaberler);
            await context.SaveChangesAsync(cancellationToken);

            await newsAnalysis.AnalyzeAndStoreAsync(yeniHaberler, cancellationToken);
            _logger.LogInformation("[HaberGuncelleyici] {Count} kaliteli yeni haber kaydedildi ve analiz edildi.", yeniHaberler.Count);

            var silinecekler = await context.PiyasaHaberleri
                .OrderByDescending(h => h.YayinTarihi)
                .Skip(120)
                .ToListAsync(cancellationToken);

            if (silinecekler.Any())
            {
                context.PiyasaHaberleri.RemoveRange(silinecekler);
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        private static async Task<List<PiyasaHaberi>> ParseFeedAsync(
            ApplicationDbContext context,
            INewsAnalysisService newsAnalysis,
            string source,
            string response,
            CancellationToken cancellationToken)
        {
            var doc = new XmlDocument();
            doc.LoadXml(response);

            var items = doc.SelectNodes("//item");
            if (items == null || items.Count == 0)
            {
                return new List<PiyasaHaberi>();
            }

            var haberler = new List<PiyasaHaberi>();
            foreach (XmlNode item in items)
            {
                if (haberler.Count >= 20)
                {
                    break;
                }

                var title = item.SelectSingleNode("title")?.InnerText?.Trim();
                var link = item.SelectSingleNode("link")?.InnerText?.Trim();
                var description = item.SelectSingleNode("description")?.InnerText;
                var pubDateStr = item.SelectSingleNode("pubDate")?.InnerText;

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(link))
                {
                    continue;
                }

                var exists = await context.PiyasaHaberleri.AnyAsync(h => h.Url == link, cancellationToken);
                if (exists)
                {
                    continue;
                }

                var pubDate = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(pubDateStr) && DateTime.TryParse(pubDateStr, out var parsedDate))
                {
                    pubDate = parsedDate.ToUniversalTime();
                }

                var cleanDesc = System.Text.RegularExpressions.Regex.Replace(description ?? "", "<.*?>", string.Empty);
                cleanDesc = WebUtility.HtmlDecode(cleanDesc).Trim();
                var haber = new PiyasaHaberi
                {
                    Baslik = TrimTo(title, 290),
                    Ozet = TrimTo(cleanDesc, 490),
                    Url = link,
                    Kaynak = source,
                    Kategori = TahminKategori(title),
                    YayinTarihi = pubDate,
                    SonGuncelleme = DateTime.UtcNow
                };

                var analysis = newsAnalysis.Analyze(haber);
                if (analysis.IsManipulative || analysis.IsLowQuality)
                {
                    continue;
                }

                haberler.Add(haber);
            }

            return haberler;
        }

        private async Task EksikHaberAnalizleriniTamamlaAsync(
            ApplicationDbContext context,
            INewsAnalysisService newsAnalysis,
            CancellationToken cancellationToken)
        {
            var analizsizHaberler = await context.PiyasaHaberleri
                .Include(h => h.Analiz)
                .Where(h => h.YayinTarihi >= DateTime.UtcNow.AddDays(-7) && h.Analiz == null)
                .OrderByDescending(h => h.YayinTarihi)
                .Take(30)
                .ToListAsync(cancellationToken);

            if (!analizsizHaberler.Any())
            {
                return;
            }

            await newsAnalysis.AnalyzeAndStoreAsync(analizsizHaberler, cancellationToken);
            _logger.LogInformation("[HaberGuncelleyici] {Count} mevcut haber icin eksik analiz tamamlandi.", analizsizHaberler.Count);
        }

        private static string TahminKategori(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "Genel";
            }

            var text = title
                .ToLowerInvariant()
                .Replace('ı', 'i')
                .Replace('ğ', 'g')
                .Replace('ü', 'u')
                .Replace('ş', 's')
                .Replace('ö', 'o')
                .Replace('ç', 'c');

            if (text.Contains("merkez bankasi") || text.Contains("faiz") || text.Contains("tcmb") || text.Contains("fed") || text.Contains("enflasyon"))
            {
                return "Makro";
            }

            if (text.Contains("bakan") || text.Contains("spk") || text.Contains("duzenleme") || text.Contains("yasa"))
            {
                return "Regulasyon";
            }

            if (text.Contains("bedelli") || text.Contains("temettu") || text.Contains("bilanco") || text.Contains("halka arz") || text.Contains("sirket") || text.Contains("holding"))
            {
                return "Sirket";
            }

            return "Ekonomi";
        }

        private static string TrimTo(string value, int maxLength)
        {
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}
