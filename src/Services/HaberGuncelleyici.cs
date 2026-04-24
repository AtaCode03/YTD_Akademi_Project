using System.Xml;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public class HaberGuncelleyici : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HaberGuncelleyici> _logger;
        private readonly TimeSpan _guncellemeAraligi = TimeSpan.FromMinutes(30);

        private const string RSS_URL = "https://www.trthaber.com/ekonomi_articles.rss";

        public HaberGuncelleyici(IServiceScopeFactory scopeFactory, ILogger<HaberGuncelleyici> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[HaberGuncelleyici] Servis başlatıldı.");

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await HaberleriCekVeKaydetAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[HaberGuncelleyici] Hata oluştu.");
                }

                await Task.Delay(_guncellemeAraligi, stoppingToken);
            }
        }

        private async Task HaberleriCekVeKaydetAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            var response = await httpClient.GetStringAsync(RSS_URL);
            
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response);

            var items = doc.SelectNodes("//item");
            if (items == null || items.Count == 0) return;

            var yeniHaberler = new List<PiyasaHaberi>();
            
            foreach (XmlNode item in items)
            {
                if (yeniHaberler.Count >= 15) break;

                var title = item.SelectSingleNode("title")?.InnerText;
                var link = item.SelectSingleNode("link")?.InnerText;
                var description = item.SelectSingleNode("description")?.InnerText;
                var pubDateStr = item.SelectSingleNode("pubDate")?.InnerText;

                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(link)) continue;

                // TRT Haber bazen CDATA kullanır, InnerText bunu otomatik çözer genelde.

                DateTime pubDate = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(pubDateStr))
                {
                    DateTime.TryParse(pubDateStr, out pubDate);
                }

                bool exists = await context.PiyasaHaberleri.AnyAsync(h => h.Url == link);
                if (!exists)
                {
                    // Clean description HTML tags if any (basic approach)
                    string cleanDesc = System.Text.RegularExpressions.Regex.Replace(description ?? "", "<.*?>", String.Empty);

                    yeniHaberler.Add(new PiyasaHaberi
                    {
                        Baslik = title.Length > 290 ? title.Substring(0, 290) + "..." : title,
                        Ozet = cleanDesc.Length > 490 ? cleanDesc.Substring(0, 490) + "..." : cleanDesc,
                        Url = link,
                        Kaynak = "TRT Haber",
                        Kategori = TahminKategori(title),
                        YayinTarihi = pubDate.ToUniversalTime(),
                        SonGuncelleme = DateTime.UtcNow
                    });
                }
            }

            if (yeniHaberler.Any())
            {
                context.PiyasaHaberleri.AddRange(yeniHaberler);
                await context.SaveChangesAsync();
                _logger.LogInformation($"[HaberGuncelleyici] {yeniHaberler.Count} yeni haber kaydedildi.");
                
                // Keep only top 40 latest news
                var silinecekler = await context.PiyasaHaberleri
                    .OrderByDescending(h => h.YayinTarihi)
                    .Skip(40)
                    .ToListAsync();
                    
                if (silinecekler.Any())
                {
                    context.PiyasaHaberleri.RemoveRange(silinecekler);
                    await context.SaveChangesAsync();
                }
            }
        }
        
        private static string TahminKategori(string? title)
        {
            if (string.IsNullOrEmpty(title)) return "Genel";
            var t = title.ToLower();
            if (t.Contains("merkez bankası") || t.Contains("faiz") || t.Contains("tcmb") || t.Contains("fed") || t.Contains("enflasyon")) return "Makro";
            if (t.Contains("bakan") || t.Contains("spk") || t.Contains("kural") || t.Contains("düzenleme") || t.Contains("yasa")) return "Regülasyon";
            if (t.Contains("bedelli") || t.Contains("temettü") || t.Contains("bilanço") || t.Contains("halka arz") || t.Contains("şirket") || t.Contains("holding")) return "Şirket";
            return "Ekonomi";
        }
    }
}
