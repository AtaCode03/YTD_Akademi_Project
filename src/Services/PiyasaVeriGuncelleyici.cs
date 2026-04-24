using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    /// <summary>
    /// Arka planda çalışan servis — Piyasa verilerini belirli aralıklarla
    /// bir API'den (CollectAPI, TCMB vb.) çekip veritabanını günceller.
    /// </summary>
    public class PiyasaVeriGuncelleyici : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PiyasaVeriGuncelleyici> _logger;
        private readonly TimeSpan _guncellemeAraligi = TimeSpan.FromMinutes(5); // Her 5 dakikada bir güncelle

        public PiyasaVeriGuncelleyici(
            IServiceScopeFactory scopeFactory,
            ILogger<PiyasaVeriGuncelleyici> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        private int _lastRunHour = -1;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[PiyasaVeriGuncelleyici] Arka plan servisi başlatıldı.");

            // Uygulama tam olarak başlayana kadar kısa bir bekleme
            await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);

            // İlk çalıştırmada seed data'yı kontrol et
            try
            {
                await SeedVerileriniKontrolEtAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PiyasaVeriGuncelleyici] Seed verileri eklenirken hata oluştu.");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Türkiye her zaman UTC+3 
                    var tstTime = DateTime.UtcNow.AddHours(3);
                    int currentHour = tstTime.Hour;

                    bool needsUpdate = false;

                    // Uygulama yeni başladığında (veya restart olduğunda) API limitini korumak için kontrol et
                    if (_lastRunHour == -1)
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var sonGuncelleme = await context.PiyasaOzetleri.MaxAsync(p => (DateTime?)p.SonGuncelleme, stoppingToken);

                        // Eğer veritabanı boşsa veya üzerinden 3 saatten fazla geçmişse ilk açılışta güncelle
                        if (sonGuncelleme == null || (DateTime.UtcNow - sonGuncelleme.Value).TotalHours >= 3)
                        {
                            needsUpdate = true;
                        }
                        else
                        {
                            _logger.LogInformation("[PiyasaVeriGuncelleyici] Veriler yakın zamanda güncellenmiş. API limiti korunuyor.");
                            _lastRunHour = currentHour; // Boşuna çalışmasını engelle
                        }
                    }

                    // Saat 11:00 veya 18:00'de bir kere çalışmasını sağla
                    // (Geçici olarak AI modelini anında eğitmek için tetikliyoruz)
                    needsUpdate = true;
                    if (needsUpdate || (currentHour == 11 && _lastRunHour != 11) || (currentHour == 18 && _lastRunHour != 18))
                    {
                        await PiyasaVerileriniGuncelleAsync();
                        
                        // AI Modelini Tetikle
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var aiService = scope.ServiceProvider.GetRequiredService<PiyasaDuyarliligiAIServisi>();
                            await aiService.DegerlendirVeKaydetAsync(currentHour == 11);
                        }

                        _lastRunHour = currentHour;
                        _logger.LogInformation("[PiyasaVeriGuncelleyici] Veriler güncellendi. (Tetiklenme Saati: {Saat})", currentHour);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[PiyasaVeriGuncelleyici] Güncelleme sırasında hata oluştu.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        /// <summary>
        /// Veritabanında hiç kayıt yoksa başlangıç (seed) verilerini ekler.
        /// </summary>
        private async Task SeedVerileriniKontrolEtAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await context.PiyasaOzetleri.AnyAsync())
            {
                _logger.LogInformation("[PiyasaVeriGuncelleyici] Seed verileri ekleniyor...");

                context.PiyasaOzetleri.AddRange(
                    new PiyasaOzeti
                    {
                        Sembol = "BIST100",
                        Baslik = "BIST 100",
                        Fiyat = 9842.37m,
                        YuzdelikDegisim = 1.24m,
                        MiktarDegisim = 120.63m,
                        Trend = 1,
                        SonGuncelleme = DateTime.UtcNow
                    },
                    new PiyasaOzeti
                    {
                        Sembol = "USDTRY",
                        Baslik = "USD / TRY",
                        Fiyat = 38.4215m,
                        YuzdelikDegisim = -0.32m,
                        MiktarDegisim = -0.1230m,
                        Trend = -1,
                        SonGuncelleme = DateTime.UtcNow
                    },
                    new PiyasaOzeti
                    {
                        Sembol = "EURTRY",
                        Baslik = "EUR / TRY",
                        Fiyat = 41.8740m,
                        YuzdelikDegisim = 0.18m,
                        MiktarDegisim = 0.0753m,
                        Trend = 1,
                        SonGuncelleme = DateTime.UtcNow
                    },
                    new PiyasaOzeti
                    {
                        Sembol = "ALTIN",
                        Baslik = "ALTIN (Gram)",
                        Fiyat = 3245.00m,
                        YuzdelikDegisim = 0.87m,
                        MiktarDegisim = 28.00m,
                        Trend = 1,
                        SonGuncelleme = DateTime.UtcNow
                    }
                );

                await context.SaveChangesAsync();
                _logger.LogInformation("[PiyasaVeriGuncelleyici] Seed verileri başarıyla eklendi.");
            }
        }

        /// <summary>
        /// Piyasa verilerini harici API'lerden (Yahoo Finance ve Truncgil) çekip veritabanını günceller.
        /// </summary>
        private async Task PiyasaVerileriniGuncelleAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var now = DateTime.UtcNow;

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var piyasaVerileri = await context.PiyasaOzetleri.ToDictionaryAsync(p => p.Sembol);

            try
            {
                // 1. Truncgil API (Döviz & Altın için ücretsiz public servis)
                var truncgilResponse = await httpClient.GetAsync("https://finans.truncgil.com/v3/today.json");
                if (truncgilResponse.IsSuccessStatusCode)
                {
                    var truncgilJson = await truncgilResponse.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(truncgilJson);
                    var root = doc.RootElement;
                    var trCulture = new System.Globalization.CultureInfo("tr-TR");

                    // USD/TRY
                    if (root.TryGetProperty("USD", out var usd) && piyasaVerileri.TryGetValue("USDTRY", out var usdModel))
                    {
                        if (decimal.TryParse(usd.GetProperty("Buying").GetString(), System.Globalization.NumberStyles.Any, trCulture, out var fiyat))
                        {
                            var degisimStr = usd.GetProperty("Change").GetString()?.Replace("%", "");
                            decimal.TryParse(degisimStr, System.Globalization.NumberStyles.Any, trCulture, out var yuzde);
                            
                            var oncekiFiyat = fiyat / (1 + (yuzde / 100m));
                            var miktar = fiyat - oncekiFiyat;

                            usdModel.Fiyat = fiyat;
                            usdModel.YuzdelikDegisim = yuzde;
                            usdModel.MiktarDegisim = miktar;
                            usdModel.Trend = yuzde >= 0 ? 1 : -1;
                            usdModel.SonGuncelleme = now;
                        }
                    }

                    // EUR/TRY
                    if (root.TryGetProperty("EUR", out var eur) && piyasaVerileri.TryGetValue("EURTRY", out var eurModel))
                    {
                        if (decimal.TryParse(eur.GetProperty("Buying").GetString(), System.Globalization.NumberStyles.Any, trCulture, out var fiyat))
                        {
                            var degisimStr = eur.GetProperty("Change").GetString()?.Replace("%", "");
                            decimal.TryParse(degisimStr, System.Globalization.NumberStyles.Any, trCulture, out var yuzde);
                            
                            var oncekiFiyat = fiyat / (1 + (yuzde / 100m));
                            var miktar = fiyat - oncekiFiyat;

                            eurModel.Fiyat = fiyat;
                            eurModel.YuzdelikDegisim = yuzde;
                            eurModel.MiktarDegisim = miktar;
                            eurModel.Trend = yuzde >= 0 ? 1 : -1;
                            eurModel.SonGuncelleme = now;
                        }
                    }

                    // ALTIN
                    if (root.TryGetProperty("gram-altin", out var altin) && piyasaVerileri.TryGetValue("ALTIN", out var altinModel))
                    {
                        if (decimal.TryParse(altin.GetProperty("Buying").GetString(), System.Globalization.NumberStyles.Any, trCulture, out var fiyat))
                        {
                            var degisimStr = altin.GetProperty("Change").GetString()?.Replace("%", "");
                            decimal.TryParse(degisimStr, System.Globalization.NumberStyles.Any, trCulture, out var yuzde);
                            
                            var oncekiFiyat = fiyat / (1 + (yuzde / 100m));
                            var miktar = fiyat - oncekiFiyat;

                            altinModel.Fiyat = fiyat;
                            altinModel.YuzdelikDegisim = yuzde;
                            altinModel.MiktarDegisim = miktar;
                            altinModel.Trend = yuzde >= 0 ? 1 : -1;
                            altinModel.SonGuncelleme = now;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] Döviz/Altın verileri çekilirken hata oluştu.");
            }

            try
            {
                // 2. Yahoo Finance API (BIST100 Endeksi için)
                var yahooResponse = await httpClient.GetAsync("https://query1.finance.yahoo.com/v8/finance/chart/XU100.IS");
                if (yahooResponse.IsSuccessStatusCode)
                {
                    var yahooJson = await yahooResponse.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(yahooJson);
                    
                    var result = doc.RootElement.GetProperty("chart").GetProperty("result")[0].GetProperty("meta");
                    var fiyat = result.GetProperty("regularMarketPrice").GetDecimal();
                    var oncekiKapanis = result.GetProperty("chartPreviousClose").GetDecimal();
                    
                    var miktar = fiyat - oncekiKapanis;
                    var yuzde = oncekiKapanis > 0 ? (miktar / oncekiKapanis) * 100m : 0m;

                    if (piyasaVerileri.TryGetValue("BIST100", out var bistModel))
                    {
                        bistModel.Fiyat = fiyat;
                        bistModel.YuzdelikDegisim = yuzde;
                        bistModel.MiktarDegisim = miktar;
                        bistModel.Trend = miktar >= 0 ? 1 : -1;
                        bistModel.SonGuncelleme = now;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] BIST100 verisi çekilirken hata oluştu.");
            }

            // -------------------------------------------------------------
            // 3. CollectAPI (Aktif Borsa Hisse Senetleri - THYAO, ASELS, EREGL vb.)
            // -------------------------------------------------------------
            try
            {
                var req = new HttpRequestMessage(HttpMethod.Get, "https://api.collectapi.com/economy/hisseSenedi");
                req.Headers.Add("authorization", "apikey 0mkvI6a3VdYJamXM2zeS3n:5tTyaFS7v6jvP2rogiMZR3");
                
                var collectRes = await httpClient.SendAsync(req);
                if (collectRes.IsSuccessStatusCode)
                {
                    var json = await collectRes.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(json);
                    
                    if (doc.RootElement.TryGetProperty("success", out var success) && success.GetBoolean() && doc.RootElement.TryGetProperty("result", out var results))
                    {
                        var takipEdilecekHisseler = new[] { "THYAO", "ASELS", "EREGL" };
                        
                        var bist100Hisseleri = new HashSet<string> {
                            "AEFES", "AGHOL", "AKBNK", "AKSA", "AKSEN", "ALARK", "ALTNY", "ANSGR", "ARCLK", "ASELS", 
                            "ASTOR", "BALSU", "BIMAS", "BRSAN", "BRYAT", "BSOKE", "BTCIM", "CANTE", "CCOLA", "CIMSA", 
                            "CVKMD", "CWENE", "DAPGM", "DOAS", "DOHOL", "DSTKF", "ECILC", "EFOR", "EKGYO", "ENERY", 
                            "ENJSA", "ENKAI", "EREGL", "EUPWR", "EUREN", "FENER", "FROTO", "GARAN", "GENIL", "GESAN", 
                            "GLRMK", "GRSEL", "GRTHO", "GSRAY", "GUBRF", "HALKB", "HEKTS", "ISCTR", "ISMEN", "IZENR", 
                            "KCHOL", "KLRHO", "KONTR", "KRDMD", "KTLEV", "KUYAS", "MAGEN", "MAVI", "MGROS", "MIATK", 
                            "MPARK", "OBAMS", "ODAS", "OTKAR", "OYAKC", "PAHOL", "PASEU", "PATEK", "PETKM", "PGSUS", 
                            "PSGYO", "QUAGR", "RALYH", "REEDR", "SAHOL", "SARKY", "SASA", "SISE", "SKBNK", "SOKM", 
                            "TABGD", "TAVHL", "TCELL", "THYAO", "TKFEN", "TOASO", "TRALT", "TRENJ", "TRMET", "TSKB", 
                            "TTKOM", "TUKAS", "TUPRS", "TUREX", "TURSG", "ULKER", "VAKBN", "VESTL", "YKBNK", "ZOREN"
                        };

                        var tumHisseler = new List<MarketMover>();
                        
                        foreach (var item in results.EnumerateArray())
                        {
                            var kod = item.GetProperty("code").GetString();
                            var fStr = item.GetProperty("lastprice").GetRawText();
                            var rStr = item.GetProperty("rate").GetRawText();
                            
                            decimal fiyat = 0m;
                            decimal yuzde = 0m;

                            if(item.TryGetProperty("lastprice", out var lp)) fiyat = lp.GetDecimal();
                            if(item.TryGetProperty("rate", out var rt)) yuzde = rt.GetDecimal();

                            if (!string.IsNullOrEmpty(kod))
                            {
                                var oncekiFiyat = yuzde != -100m ? fiyat / (1 + (yuzde / 100m)) : fiyat;
                                var miktar = fiyat - oncekiFiyat;

                                // Temel sembol güncellemeleri
                                if (takipEdilecekHisseler.Contains(kod))
                                {
                                    if (piyasaVerileri.TryGetValue(kod, out var model))
                                    {
                                        model.Fiyat = fiyat;
                                        model.YuzdelikDegisim = yuzde;
                                        model.MiktarDegisim = miktar;
                                        model.Trend = yuzde >= 0 ? 1 : -1;
                                        model.SonGuncelleme = now;
                                    }
                                    else
                                    {
                                        var yeniBaslik = item.GetProperty("text").GetString() ?? kod;
                                        if(yeniBaslik.Length > 20) yeniBaslik = kod; 
                                        
                                        var yeniHisse = new PiyasaOzeti
                                        {
                                            Sembol = kod,
                                            Baslik = yeniBaslik,
                                            Fiyat = fiyat,
                                            YuzdelikDegisim = yuzde,
                                            MiktarDegisim = miktar,
                                            Trend = yuzde >= 0 ? 1 : -1,
                                            SonGuncelleme = now
                                        };
                                        context.PiyasaOzetleri.Add(yeniHisse);
                                        piyasaVerileri[kod] = yeniHisse;
                                    }
                                }

                                // Market Movers listesi için topla SADECE BIST100 içerisinden
                                if (bist100Hisseleri.Contains(kod))
                                {
                                    var mBaslik = item.GetProperty("text").GetString() ?? kod;
                                    if(mBaslik.Length > 80) mBaslik = mBaslik.Substring(0, 80);
                                    
                                    tumHisseler.Add(new MarketMover
                                    {
                                        Tarih = now.Date,
                                        Sembol = kod,
                                        Baslik = mBaslik,
                                        Fiyat = fiyat,
                                        YuzdelikDegisim = yuzde,
                                        MiktarDegisim = miktar
                                    });
                                }
                            }
                        }

                        // Market Movers Analizi ve Veritabanı Kaydı
                        if (tumHisseler.Any())
                        {
                            var eskiMovers = await context.MarketMovers.ToListAsync();
                            context.MarketMovers.RemoveRange(eskiMovers);

                            var gainers = tumHisseler.OrderByDescending(h => h.YuzdelikDegisim).Take(3).ToList();
                            var losers = tumHisseler.OrderBy(h => h.YuzdelikDegisim).Take(3).ToList();

                            for (int i = 0; i < gainers.Count; i++)
                            {
                                gainers[i].IsGainer = true;
                                gainers[i].Sira = i + 1;
                                context.MarketMovers.Add(gainers[i]);
                            }

                            for (int i = 0; i < losers.Count; i++)
                            {
                                losers[i].IsGainer = false;
                                losers[i].Sira = i + 1;
                                context.MarketMovers.Add(losers[i]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] CollectAPI Hisse Senedi verileri çekilirken hata oluştu.");
            }

            await context.SaveChangesAsync();
        }
    }
}
