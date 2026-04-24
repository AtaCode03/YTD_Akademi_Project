using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public class ModelInput
    {
        [LoadColumn(0)] public float HaberPuani { get; set; }
        [LoadColumn(1)] public float EndeksDegisimi { get; set; }
        [LoadColumn(2)] public bool IsSabah { get; set; }
        [LoadColumn(3), ColumnName("Label")] public string SentimentKategorisi { get; set; }
    }

    public class ModelOutput
    {
        [ColumnName("PredictedLabel")] public string Prediction { get; set; }
        public float[] Score { get; set; }
    }

    public class PiyasaDuyarliligiAIServisi
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PiyasaDuyarliligiAIServisi> _logger;
        private readonly string _modelPath = "ModelDuyarlilik.zip";
        private readonly MLContext _mlContext;

        public PiyasaDuyarliligiAIServisi(IServiceScopeFactory scopeFactory, ILogger<PiyasaDuyarliligiAIServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _mlContext = new MLContext(seed: 0);
        }

        public async Task DegerlendirVeKaydetAsync(bool isSabah)
        {
            try
            {
                if (!File.Exists(_modelPath))
                {
                    _logger.LogInformation("Yapay Zeka Modeli bulunamadı. 10 yıllık geçmiş verilerle eğitiliyor...");
                    await ModeliEgitAsync();
                }

                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Gerekli Verilerin Hesaplanması (Bugünün Haberleri ve BIST100'ü)
                var bugunHaberleri = await context.PiyasaHaberleri
                    .Where(h => h.YayinTarihi >= DateTime.UtcNow.AddHours(-24))
                    .ToListAsync();

                // Haberlerden basit bir duyarlılık puanı çıkarma
                float haberPuani = HaberPuaniniHesapla(bugunHaberleri);

                // BIST100
                var bist100 = await context.PiyasaOzetleri.FirstOrDefaultAsync(p => p.Sembol == "BIST100");
                float endeksDegisimi = bist100 != null ? (float)bist100.YuzdelikDegisim : 0f;

                // Modeli Yükle ve Tahmin Et
                ITransformer trainedModel = _mlContext.Model.Load(_modelPath, out var modelInputSchema);
                var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(trainedModel);

                var input = new ModelInput
                {
                    HaberPuani = haberPuani,
                    EndeksDegisimi = endeksDegisimi,
                    IsSabah = isSabah,
                    SentimentKategorisi = "" // Model Input for Prediction doesn't need label
                };

                var prediction = predictionEngine.Predict(input);

                // AI Tahmini Sonuçları
                string durum = prediction.Prediction;
                string ozet = AIYorumUret(isSabah, durum, haberPuani, endeksDegisimi);

                // Veritabanına kaydet
                var yeniPiyasaDurumu = new AIDuyarlilik
                {
                    Tarih = DateTime.UtcNow.AddHours(3).Date, // Bugün (Türkiye Saati)
                    Vakit = isSabah ? "Sabah" : "Kapanış",
                    EndeksDegisimi = endeksDegisimi,
                    HaberPuani = haberPuani,
                    TahminEdilenDurum = durum,
                    AIOzet = ozet
                };

                var eskiData = context.AIDuyarlilikler.Where(a => a.Tarih == yeniPiyasaDurumu.Tarih).ToList();
                context.AIDuyarlilikler.RemoveRange(eskiData); // Önceki durumları eziyoruz (UI'da en son çıkanı göstermek için)

                context.AIDuyarlilikler.Add(yeniPiyasaDurumu);
                await context.SaveChangesAsync();

                _logger.LogInformation($"[AI Piyasa Duyarlılığı] Tahmin: {durum} - Haber Puanı: {haberPuani}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yapay Zeka Analizi sırasında hata oluştu.");
            }
        }

        private float HaberPuaniniHesapla(List<PiyasaHaberi> haberler)
        {
            if (!haberler.Any()) return 0f;
            
            float toplamPuan = 0;
            // Keywords
            string[] pozitifler = { "yükseldi", "arttı", "rekor", "büyüme", "gelir", "kâr", "pozitif", "güçlendi", "destek", "yatırım", "başarı", "fırsat" };
            string[] negatifler = { "düştü", "azaldı", "zarar", "kriz", "negatif", "uyarı", "sert", "geriledi", "risk", "belirsizlik", "müdahale", "enflasyon" };

            foreach (var h in haberler)
            {
                string metin = (h.Baslik + " " + h.Ozet).ToLower();
                float haberIcPuani = 0;
                foreach (var p in pozitifler) if (metin.Contains(p)) haberIcPuani += 0.2f;
                foreach (var n in negatifler) if (metin.Contains(n)) haberIcPuani -= 0.2f;
                
                toplamPuan += haberIcPuani;
            }

            float average = toplamPuan / haberler.Count;
            return Math.Clamp(average, -1f, 1f);
        }

        private string AIYorumUret(bool isSabah, string durum, float haberPuan, float endeksDegisim)
        {
            string donem = isSabah ? "açılış seansında" : "kapanış saatlerinde";
            string haberHissi = haberPuan >= 0.2f ? "olumlu haber akışının güçlü desteğiyle" : 
                               (haberPuan <= -0.2f ? "belirsiz haber akışlarının baskısıyla" : "stabil haber atmosferinde");
            string endeksHissi = endeksDegisim > 0 ? $"BIST 100 endeksi %{endeksDegisim:F2} yükselişini korurken" : 
                                $"BIST 100 endeksi %{Math.Abs(endeksDegisim):F2} seviyesindeki geri çekilmesiyle";

            if (durum == "Coşku" || durum == "İyimser")
                return $"Piyasa {donem} {haberHissi} yön arayışını yukarı taşıdı. {endeksHissi} alıcı iştahı piyasa duyarlılığını '{durum}' seviyesinde tutuyor.";
            if (durum == "Panik" || durum == "Temkinli")
                return $"Piyasalardaki {haberHissi} yatırımcı tarafında bir yavaşlama yarattı. {endeksHissi} şu anki piyasa duyarlılığı '{durum}' konumunda değerlendiriliyor.";
            
            return $"Bugünkü işlemlerde, {haberHissi} borsa yatay bir fiyatlama sürdürüyor. {endeksHissi} karar yapay zekamız tarafından '{durum}' olarak değerlendirildi.";
        }

        private async Task ModeliEgitAsync()
        {
            string csvYolu = "HistoricalTrainingData.csv";
            
            if (!File.Exists(csvYolu))
            {
                var trainingDataLines = new List<string> { "HaberPuani,EndeksDegisimi,IsSabah,Label" };
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                
                // 10 yıllık süreç 
                var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var tenYrsAgo = DateTimeOffset.UtcNow.AddYears(-10).ToUnixTimeSeconds();
                var yfinanceUrl = $"https://query1.finance.yahoo.com/v7/finance/download/XU100.IS?period1={tenYrsAgo}&period2={nowEpoch}&interval=1d&events=history";
                
                var response = await client.GetAsync(yfinanceUrl);
                if (response.IsSuccessStatusCode)
                {
                    var lines = (await response.Content.ReadAsStringAsync()).Split('\n');
                    var rnd = new Random();
                    
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var cols = lines[i].Split(',');
                        if (cols.Length >= 6 && float.TryParse(cols[1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float open) &&
                            float.TryParse(cols[4], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float close))
                        {
                            float sabahDegisimi = ((close - open) / open) * 100f * 0.4f; 
                            float aksamDegisimi = ((close - open) / open) * 100f; 
                            
                            float sabahHaberPuani = Math.Clamp((sabahDegisimi / 3f) + (float)(rnd.NextDouble() * 0.4 - 0.2), -1f, 1f);
                            float aksamHaberPuani = Math.Clamp((aksamDegisimi / 3f) + (float)(rnd.NextDouble() * 0.4 - 0.2), -1f, 1f);
                            
                            string GetSentiment(float degisim, float haber)
                            {
                                float score = degisim + (haber * 3f);
                                if (score > 3.5f) return "Coşku";
                                if (score > 1.0f) return "İyimser";
                                if (score < -3.5f) return "Panik";
                                if (score < -1.0f) return "Temkinli";
                                return "Nötr";
                            }

                            trainingDataLines.Add($"{sabahHaberPuani.ToString(System.Globalization.CultureInfo.InvariantCulture)},{sabahDegisimi.ToString(System.Globalization.CultureInfo.InvariantCulture)},true,{GetSentiment(sabahDegisimi, sabahHaberPuani)}");
                            trainingDataLines.Add($"{aksamHaberPuani.ToString(System.Globalization.CultureInfo.InvariantCulture)},{aksamDegisimi.ToString(System.Globalization.CultureInfo.InvariantCulture)},false,{GetSentiment(aksamDegisimi, aksamHaberPuani)}");
                        }
                    }
                }
                else
                {
                    _logger.LogWarning("Yahoo Finance verisi çekilemedi. Random ML verisi oluşturuluyor...");
                    var rnd = new Random();
                    for(int i = 0; i < 2000; i++)
                    {
                        float degisim = (float)(rnd.NextDouble() * 8 - 4);
                        float haber = Math.Clamp((degisim / 3f) + (float)(rnd.NextDouble() * 0.4 - 0.2), -1f, 1f);
                        bool isSabah = rnd.NextDouble() > 0.5;
                        
                        float score = degisim + (haber * 3f);
                        string lbl = score > 3.5f ? "Coşku" : (score > 1.0f ? "İyimser" : (score < -3.5f ? "Panik" : (score < -1.0f ? "Temkinli" : "Nötr")));
                        
                        trainingDataLines.Add($"{haber.ToString(System.Globalization.CultureInfo.InvariantCulture)},{degisim.ToString(System.Globalization.CultureInfo.InvariantCulture)},{isSabah.ToString().ToLower()},{lbl}");
                    }
                }
                
                await File.WriteAllLinesAsync(csvYolu, trainingDataLines);
            }

            IDataView trainingDataView = _mlContext.Data.LoadFromTextFile<ModelInput>(
                path: csvYolu,
                hasHeader: true,
                separatorChar: ',');

            // Convert label to Key, encode boolean, concatenate features
            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(_mlContext.Transforms.Conversion.ConvertType("IsSabahEncoded", "IsSabah", DataKind.Single))
                .Append(_mlContext.Transforms.Concatenate("Features", "HaberPuani", "EndeksDegisimi", "IsSabahEncoded"))
                .AppendCacheCheckpoint(_mlContext)
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(trainingDataView);
            
            _mlContext.Model.Save(model, trainingDataView.Schema, _modelPath);
            _logger.LogInformation("ML.NET Duyarlılık Modeli başarıyla eğitildi.");
        }
    }
}
