using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public class PiyasaVeriGuncelleyici : BackgroundService
    {
        private const decimal MaxPlausibleBistDailyChangePercent = 10m;
        private const int DefaultMarketDataUpdateIntervalMinutes = 15;
        private const int DefaultWorkerWakeupMinutes = 5;
        private const int DefaultMarketOpenHour = 10;
        private const int DefaultMarketCloseHour = 18;
        private const int DefaultMorningAiHour = 11;
        private const int DefaultClosingAiHour = 18;
        private const decimal DefaultMinimumQuoteCoverageRatio = 0.70m;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PiyasaVeriGuncelleyici> _logger;
        private readonly IConfiguration _configuration;

        private string? _lastMarketDataRunSlot;
        private string? _lastAiRunSlot;

        public PiyasaVeriGuncelleyici(
            IServiceScopeFactory scopeFactory,
            ILogger<PiyasaVeriGuncelleyici> logger,
            IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[PiyasaVeriGuncelleyici] Arka plan servisi baslatildi.");

            await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);

            try
            {
                await SeedVerileriniKontrolEtAsync(stoppingToken);
                await StartupCatchUpAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PiyasaVeriGuncelleyici] Baslangic veri kontrolu sirasinda hata olustu.");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var nowUtc = DateTime.UtcNow;
                    var trTime = ToTurkeyTime(nowUtc);
                    string? dueMarketDataSlot;
                    string? dueAiSlot;

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        dueMarketDataSlot = await GetDueMarketDataSlotAsync(context, trTime, nowUtc, stoppingToken);
                        dueAiSlot = await GetDueAiSlotAsync(context, trTime, stoppingToken);
                    }

                    if (dueMarketDataSlot != null)
                    {
                        await PiyasaVerileriniGuncelleAsync(stoppingToken);
                        _lastMarketDataRunSlot = $"{trTime:yyyyMMdd}-{dueMarketDataSlot}";
                        _logger.LogInformation("[PiyasaVeriGuncelleyici] Piyasa verileri {Slot} araligi icin yenilendi.", dueMarketDataSlot);
                    }

                    if (dueAiSlot != null)
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var aiService = scope.ServiceProvider.GetRequiredService<PiyasaDuyarliligiAIServisi>();
                        await aiService.DegerlendirVeKaydetAsync(dueAiSlot == "Sabah");
                        _lastAiRunSlot = $"{trTime:yyyyMMdd}-{dueAiSlot}";
                        _logger.LogInformation("[PiyasaVeriGuncelleyici] AI duyarlilik analizi {Slot} slotu icin guncellendi.", dueAiSlot);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[PiyasaVeriGuncelleyici] Guncelleme sirasinda hata olustu.");
                }

                await Task.Delay(GetWorkerDelay(), stoppingToken);
            }
        }

        private async Task StartupCatchUpAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var hasLowQuoteCoverage = await HasLowQuoteCoverageAsync(context, cancellationToken);
            var latestSummaryUpdate = await context.PiyasaOzetleri
                .MaxAsync(p => (DateTime?)p.SonGuncelleme, cancellationToken);

            var needsCatchUp = hasLowQuoteCoverage ||
                               latestSummaryUpdate == null ||
                               DateTime.UtcNow - latestSummaryUpdate.Value > TimeSpan.FromHours(2);

            if (!needsCatchUp)
            {
                return;
            }

            _logger.LogInformation("[PiyasaVeriGuncelleyici] Baslangicta eksik/eski fiyat verisi bulundu. Tek seferlik guncelleme basliyor.");
            await PiyasaVerileriniGuncelleAsync(cancellationToken);
        }

        private async Task<string?> GetDueMarketDataSlotAsync(
            ApplicationDbContext context,
            DateTime trTime,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            var sonMoverGuncelleme = await context.MarketMovers
                .MaxAsync(m => (DateTime?)m.SonGuncelleme, cancellationToken);
            var sonPiyasaGuncelleme = await context.PiyasaOzetleri
                .MaxAsync(p => (DateTime?)p.SonGuncelleme, cancellationToken);
            var hasLowQuoteCoverage = await HasLowQuoteCoverageAsync(context, cancellationToken);

            var isTradingDay = IsBistTradingDay(trTime);
            var marketOpen = TimeSpan.FromHours(ConfigInt("MarketData:TradingOpenHour", DefaultMarketOpenHour, 0, 23));
            var marketClose = TimeSpan.FromHours(ConfigInt("MarketData:TradingCloseHour", DefaultMarketCloseHour, 1, 23));
            var refreshWindowEnd = marketClose.Add(TimeSpan.FromMinutes(15));
            var inMarketRefreshWindow = isTradingDay && trTime.TimeOfDay >= marketOpen && trTime.TimeOfDay <= refreshWindowEnd;

            if (!isTradingDay && sonMoverGuncelleme != null && sonPiyasaGuncelleme != null)
            {
                return null;
            }

            var intervalMinutes = ConfigInt("MarketData:UpdateIntervalMinutes", DefaultMarketDataUpdateIntervalMinutes, 5, 180);
            var outsideStaleHours = ConfigInt("MarketData:StaleOutsideMarketHours", 12, 1, 72);
            var threshold = inMarketRefreshWindow
                ? TimeSpan.FromMinutes(intervalMinutes)
                : TimeSpan.FromHours(outsideStaleHours);

            var roundedMinute = trTime.Minute / intervalMinutes * intervalMinutes;
            var slot = inMarketRefreshWindow ? $"{trTime:HH}:{roundedMinute:00}" : "catchup";
            var slotKey = $"{trTime:yyyyMMdd}-{slot}";
            if (_lastMarketDataRunSlot == slotKey)
            {
                return null;
            }

            if (sonMoverGuncelleme == null || sonPiyasaGuncelleme == null)
            {
                return slot;
            }

            if (hasLowQuoteCoverage)
            {
                return slot;
            }

            var latestSlotTime = sonMoverGuncelleme.Value > sonPiyasaGuncelleme.Value
                ? sonMoverGuncelleme.Value
                : sonPiyasaGuncelleme.Value;
            var lastUpdateAge = nowUtc - latestSlotTime;

            if (lastUpdateAge < threshold)
            {
                return null;
            }

            return slot;
        }

        private async Task<string?> GetDueAiSlotAsync(
            ApplicationDbContext context,
            DateTime trTime,
            CancellationToken cancellationToken)
        {
            if (!IsBistTradingDay(trTime))
            {
                return null;
            }

            var morningHour = ConfigInt("AIAnalysis:OpeningHour", DefaultMorningAiHour, 0, 23);
            var closingHour = ConfigInt("AIAnalysis:ClosingHour", DefaultClosingAiHour, 0, 23);
            var slot = trTime.Hour >= closingHour
                ? "Kapanis"
                : trTime.Hour >= morningHour ? "Sabah" : null;

            if (slot == null)
            {
                return null;
            }

            var slotKey = $"{trTime:yyyyMMdd}-{slot}";
            if (_lastAiRunSlot == slotKey)
            {
                return null;
            }

            var today = trTime.Date;
            var existing = await context.AIDuyarlilikler
                .Where(a => a.Tarih == today && a.Vakit == slot)
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existing?.HasEnoughData == true)
            {
                _lastAiRunSlot = slotKey;
                return null;
            }

            return slot;
        }

        private static bool IsBistTradingDay(DateTime trTime)
        {
            return trTime.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;
        }

        private async Task SeedVerileriniKontrolEtAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (await context.PiyasaOzetleri.AnyAsync(cancellationToken))
            {
                return;
            }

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
                });

            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("[PiyasaVeriGuncelleyici] Seed verileri basariyla eklendi.");
        }

        private async Task PiyasaVerileriniGuncelleAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var now = DateTime.UtcNow;
            var trTime = ToTurkeyTime(now);

            using var httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var piyasaVerileri = await context.PiyasaOzetleri
                .OrderByDescending(p => p.SonGuncelleme)
                .ToListAsync(cancellationToken);

            var piyasaVeriMap = piyasaVerileri
                .GroupBy(p => p.Sembol, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            await GuncelleDovizVeAltinAsync(context, piyasaVeriMap, httpClient, now, cancellationToken);
            await GuncelleBist100Async(context, piyasaVeriMap, httpClient, now, cancellationToken);

            // NOT: MarketMovers güncellemesi artık BistStockPriceRefreshHostedService tarafından yapılıyor.
            // İki servisin aynı tabloyu aynı anda silip yazması (race condition) engellendi.
            // PiyasaVeriGuncelleyici sadece PiyasaOzetleri (döviz, altın, BIST100 endeksi) verilerini günceller.
            _logger.LogInformation("[PiyasaVeriGuncelleyici] Doviz/altin/endeks verileri guncellendi. Hisse fiyatlari BistStockPriceRefreshHostedService tarafindan yonetiliyor.");

            await context.SaveChangesAsync(cancellationToken);
        }

        private async Task GuncelleDovizVeAltinAsync(
            ApplicationDbContext context,
            Dictionary<string, PiyasaOzeti> piyasaVeriMap,
            HttpClient httpClient,
            DateTime now,
            CancellationToken cancellationToken)
        {
            try
            {
                var truncgilResponse = await httpClient.GetAsync("https://finans.truncgil.com/v3/today.json", cancellationToken);
                if (!truncgilResponse.IsSuccessStatusCode)
                {
                    return;
                }

                var truncgilJson = await truncgilResponse.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(truncgilJson);
                var root = doc.RootElement;
                var trCulture = new CultureInfo("tr-TR");

                UpdateCurrencySummary(context, piyasaVeriMap, root, "USD", "USDTRY", "USD / TRY", now, trCulture);
                UpdateCurrencySummary(context, piyasaVeriMap, root, "EUR", "EURTRY", "EUR / TRY", now, trCulture);
                UpdateCurrencySummary(context, piyasaVeriMap, root, "gram-altin", "ALTIN", "ALTIN (Gram)", now, trCulture);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] Doviz/altin verileri cekilirken hata olustu.");
            }
        }

        private async Task GuncelleBist100Async(
            ApplicationDbContext context,
            Dictionary<string, PiyasaOzeti> piyasaVeriMap,
            HttpClient httpClient,
            DateTime now,
            CancellationToken cancellationToken)
        {
            try
            {
                var bistQuote = await YahooChartOkuAsync(httpClient, Uri.EscapeDataString("XU100.IS"), "BIST100", now, "1d", "1m", cancellationToken)
                                ?? await YahooChartOkuAsync(httpClient, Uri.EscapeDataString("XU100.IS"), "BIST100", now, "5d", "1d", cancellationToken);
                if (bistQuote == null)
                {
                    return;
                }

                var bistModel = UpsertSummary(context, piyasaVeriMap, "BIST100", "BIST 100");
                bistModel.Fiyat = bistQuote.Fiyat;
                bistModel.YuzdelikDegisim = bistQuote.YuzdelikDegisim;
                bistModel.MiktarDegisim = bistQuote.MiktarDegisim;
                bistModel.Trend = bistQuote.YuzdelikDegisim >= 0 ? 1 : -1;
                bistModel.SonGuncelleme = now;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] BIST100 verisi cekilirken hata olustu.");
            }
        }

        private async Task<bool> TryCollectApiHisseleriGuncelleAsync(
            ApplicationDbContext context,
            HttpClient httpClient,
            DateTime now,
            DateTime trTime,
            CancellationToken cancellationToken)
        {
            try
            {
                var collectApiKey = _configuration["CollectApi:ApiKey"];
                if (string.IsNullOrWhiteSpace(collectApiKey))
                {
                    _logger.LogInformation("[PiyasaVeriGuncelleyici] CollectAPI anahtari tanimli degil. Yahoo Finance fallback kullanilacak.");
                    return false;
                }

                var activeSymbols = await GetActiveBistSymbolsAsync(context, cancellationToken);
                var activeSymbolSet = activeSymbols.ToHashSet(StringComparer.OrdinalIgnoreCase);
                var companyNames = await GetActiveCompanyNamesAsync(context, cancellationToken);
                var req = new HttpRequestMessage(HttpMethod.Get, "https://api.collectapi.com/economy/hisseSenedi");
                req.Headers.Add("authorization", $"apikey {collectApiKey}");

                var collectRes = await httpClient.SendAsync(req, cancellationToken);
                if (!collectRes.IsSuccessStatusCode)
                {
                    return false;
                }

                var json = await collectRes.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("success", out var success) ||
                    !success.GetBoolean() ||
                    !doc.RootElement.TryGetProperty("result", out var results))
                {
                    return false;
                }

                var trCulture = new CultureInfo("tr-TR");
                var quotes = new List<MarketMover>();
                foreach (var item in results.EnumerateArray())
                {
                    var kod = NormalizeSymbol(item.TryGetProperty("code", out var codeElement) ? codeElement.GetString() : null);
                    if (string.IsNullOrWhiteSpace(kod) || !activeSymbolSet.Contains(kod))
                    {
                        continue;
                    }

                    if (!TryReadDecimal(item, "lastprice", trCulture, out var fiyat) ||
                        !TryReadDecimal(item, "rate", trCulture, out var yuzde) ||
                        fiyat <= 0 ||
                        !IsPlausibleBistDailyChange(yuzde))
                    {
                        continue;
                    }

                    var oncekiFiyat = yuzde != -100m ? fiyat / (1 + (yuzde / 100m)) : fiyat;
                    var miktar = fiyat - oncekiFiyat;
                    var title = item.TryGetProperty("text", out var titleElement) ? titleElement.GetString() : null;
                    if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
                    {
                        title = companyNames.TryGetValue(kod, out var companyName) ? companyName : kod;
                    }

                    quotes.Add(new MarketMover
                    {
                        Tarih = GetExpectedMarketDate(trTime),
                        SonGuncelleme = now,
                        Sembol = kod,
                        Baslik = TrimTo(title, 100),
                        Fiyat = fiyat,
                        YuzdelikDegisim = Math.Round(yuzde, 2),
                        MiktarDegisim = miktar
                    });
                }

                if (quotes.Count < 6)
                {
                    _logger.LogWarning("[PiyasaVeriGuncelleyici] CollectAPI yeterli BIST fiyat verisi uretmedi. Kayit: {Count}", quotes.Count);
                    return false;
                }

                await ReplaceMarketQuotesAsync(context, quotes, cancellationToken);
                _logger.LogInformation("[PiyasaVeriGuncelleyici] Hisse fiyatlari CollectAPI ile guncellendi. Kayit: {Count}", quotes.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] CollectAPI hisse verileri cekilirken hata olustu.");
                return false;
            }
        }

        private async Task<bool> YahooMarketMoversGuncelleAsync(
            ApplicationDbContext context,
            HttpClient httpClient,
            DateTime now,
            CancellationToken cancellationToken)
        {
            try
            {
                var symbols = await GetActiveBistSymbolsAsync(context, cancellationToken);
                var companyNames = await GetActiveCompanyNamesAsync(context, cancellationToken);
                var quotes = await YahooBatchQuotesOkuAsync(httpClient, symbols, companyNames, now, cancellationToken);
                var concurrency = ConfigInt("MarketData:YahooConcurrency", 8, 2, 16);
                using var semaphore = new SemaphoreSlim(concurrency);

                var fetchedSymbols = quotes
                    .Select(q => q.Sembol)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missingSymbols = symbols
                    .Where(symbol => !fetchedSymbols.Contains(symbol))
                    .ToList();

                var tasks = missingSymbols.Select(async symbol =>
                {
                    await semaphore.WaitAsync(cancellationToken);
                    try
                    {
                        var quote = await YahooHisseOkuAsync(httpClient, symbol, now, cancellationToken);
                        if (quote != null && companyNames.TryGetValue(symbol, out var title))
                        {
                            quote.Baslik = TrimTo(title, 100);
                        }

                        return quote;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogDebug(ex, "[PiyasaVeriGuncelleyici] {Symbol} Yahoo verisi okunamadi.", symbol);
                        return null;
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

                quotes.AddRange((await Task.WhenAll(tasks))
                    .Where(q => q != null)
                    .Select(q => q!)
                    .ToList());

                if (quotes.Count < 6)
                {
                    _logger.LogWarning("[PiyasaVeriGuncelleyici] Yahoo Finance yeterli BIST fiyat verisi uretmedi. Kayit: {Count}", quotes.Count);
                    return false;
                }

                await ReplaceMarketQuotesAsync(context, quotes, cancellationToken);
                _logger.LogInformation("[PiyasaVeriGuncelleyici] Hisse fiyatlari Yahoo Finance fallback ile guncellendi. Kayit: {Count}", quotes.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PiyasaVeriGuncelleyici] Yahoo Finance hisse fallback verileri cekilirken hata olustu.");
                return false;
            }
        }

        private static async Task ReplaceMarketQuotesAsync(
            ApplicationDbContext context,
            IEnumerable<MarketMover> quotes,
            CancellationToken cancellationToken)
        {
            var latestQuotes = quotes
                .Where(q => q.Fiyat > 0 && IsPlausibleBistDailyChange(q.YuzdelikDegisim))
                .GroupBy(q => q.Sembol, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.OrderByDescending(q => q.SonGuncelleme).First())
                .OrderBy(q => q.Sembol)
                .ToList();

            var gainers = latestQuotes
                .OrderByDescending(q => q.YuzdelikDegisim)
                .Take(3)
                .Select((q, index) => new { q.Sembol, Rank = index + 1 })
                .ToDictionary(x => x.Sembol, x => x.Rank, StringComparer.OrdinalIgnoreCase);

            var losers = latestQuotes
                .OrderBy(q => q.YuzdelikDegisim)
                .Take(3)
                .Select((q, index) => new { q.Sembol, Rank = index + 1 })
                .ToDictionary(x => x.Sembol, x => x.Rank, StringComparer.OrdinalIgnoreCase);

            var eskiMovers = await context.MarketMovers.ToListAsync(cancellationToken);
            context.MarketMovers.RemoveRange(eskiMovers);

            foreach (var quote in latestQuotes)
            {
                quote.IsGainer = quote.YuzdelikDegisim >= 0;
                quote.Sira = quote.IsGainer
                    ? gainers.GetValueOrDefault(quote.Sembol, 999)
                    : losers.GetValueOrDefault(quote.Sembol, 999);
                context.MarketMovers.Add(quote);
            }
        }

        private async Task<bool> HasLowQuoteCoverageAsync(ApplicationDbContext context, CancellationToken cancellationToken)
        {
            var activeSymbolCount = await context.BistStocks
                .AsNoTracking()
                .CountAsync(s => s.IsActive, cancellationToken);
            if (activeSymbolCount == 0)
            {
                activeSymbolCount = BistStockSeedService.Symbols.Count;
            }

            var liveSymbolCount = await context.MarketMovers
                .AsNoTracking()
                .Select(m => m.Sembol)
                .Distinct()
                .CountAsync(cancellationToken);

            var minimumCoverageRatio = ConfigDecimal(
                "MarketData:MinimumQuoteCoverageRatio",
                DefaultMinimumQuoteCoverageRatio,
                0.10m,
                1m);
            var requiredLiveCount = Math.Max(6, (int)Math.Ceiling(activeSymbolCount * minimumCoverageRatio));

            if (liveSymbolCount < requiredLiveCount)
            {
                _logger.LogInformation(
                    "[PiyasaVeriGuncelleyici] Hisse fiyat kapsami dusuk: {Live}/{Total}. Zorunlu yenileme planlandi.",
                    liveSymbolCount,
                    activeSymbolCount);
                return true;
            }

            return false;
        }

        private async Task<IReadOnlyList<string>> GetActiveBistSymbolsAsync(ApplicationDbContext context, CancellationToken cancellationToken)
        {
            var symbols = await context.BistStocks
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Symbol)
                .Select(s => s.Symbol)
                .ToListAsync(cancellationToken);

            return symbols.Count > 0
                ? symbols
                : BistStockSeedService.Symbols.OrderBy(s => s).ToList();
        }

        private static async Task<Dictionary<string, string>> GetActiveCompanyNamesAsync(ApplicationDbContext context, CancellationToken cancellationToken)
        {
            return await context.BistStocks
                .AsNoTracking()
                .Where(s => s.IsActive)
                .ToDictionaryAsync(s => s.Symbol, s => s.CompanyName, StringComparer.OrdinalIgnoreCase, cancellationToken);
        }

        private static async Task<MarketMover?> YahooHisseOkuAsync(
            HttpClient httpClient,
            string symbol,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var yahooSymbol = Uri.EscapeDataString($"{symbol}.IS");
            return await YahooChartOkuAsync(httpClient, yahooSymbol, symbol, now, "1d", "1m", cancellationToken)
                   ?? await YahooChartOkuAsync(httpClient, yahooSymbol, symbol, now, "5d", "1d", cancellationToken)
                   ?? await TryYahooQuoteOkuAsync(httpClient, yahooSymbol, symbol, now, cancellationToken);
        }

        private static async Task<List<MarketMover>> YahooBatchQuotesOkuAsync(
            HttpClient httpClient,
            IReadOnlyList<string> symbols,
            IReadOnlyDictionary<string, string> companyNames,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var quotes = new List<MarketMover>();
            foreach (var chunk in symbols.Chunk(40))
            {
                var yahooSymbols = string.Join(",", chunk.Select(symbol => $"{symbol}.IS"));
                var response = await httpClient.GetAsync(
                    $"https://query1.finance.yahoo.com/v7/finance/quote?symbols={Uri.EscapeDataString(yahooSymbols)}",
                    cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    continue;
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("quoteResponse", out var quoteResponse) ||
                    !quoteResponse.TryGetProperty("result", out var results) ||
                    results.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var quote in results.EnumerateArray())
                {
                    var symbol = NormalizeSymbol(
                        TryGetString(quote, "symbol") ??
                        TryGetString(quote, "regularMarketSymbol"));
                    if (string.IsNullOrWhiteSpace(symbol))
                    {
                        continue;
                    }

                    var price = TryGetDecimal(quote, "regularMarketPrice");
                    var changePercent = TryGetDecimal(quote, "regularMarketChangePercent");
                    var change = TryGetDecimal(quote, "regularMarketChange");
                    var previousClose = TryGetDecimal(quote, "regularMarketPreviousClose");

                    if (price == null || price <= 0)
                    {
                        continue;
                    }

                    if (changePercent == null && previousClose is > 0)
                    {
                        change = price.Value - previousClose.Value;
                        changePercent = change.Value / previousClose.Value * 100m;
                    }

                    if (change == null && previousClose is > 0)
                    {
                        change = price.Value - previousClose.Value;
                    }

                    if (changePercent == null || change == null || !IsPlausibleBistDailyChange(changePercent.Value))
                    {
                        continue;
                    }

                    var marketDate = GetExpectedMarketDate(ToTurkeyTime(now));
                    if (TryGetLong(quote, "regularMarketTime", out var marketEpoch))
                    {
                        marketDate = ToTurkeyTime(DateTimeOffset.FromUnixTimeSeconds(marketEpoch).UtcDateTime).Date;
                    }

                    var title = companyNames.TryGetValue(symbol, out var companyName)
                        ? companyName
                        : TryGetString(quote, "shortName") ?? TryGetString(quote, "longName") ?? symbol;

                    quotes.Add(new MarketMover
                    {
                        Tarih = marketDate,
                        SonGuncelleme = now,
                        Sembol = symbol,
                        Baslik = TrimTo(title, 100),
                        Fiyat = price.Value,
                        YuzdelikDegisim = Math.Round(changePercent.Value, 2),
                        MiktarDegisim = change.Value
                    });
                }
            }

            return quotes
                .GroupBy(q => q.Sembol, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.OrderByDescending(q => q.SonGuncelleme).First())
                .ToList();
        }

        private static async Task<MarketMover?> YahooChartOkuAsync(
            HttpClient httpClient,
            string yahooSymbol,
            string symbol,
            DateTime now,
            string range,
            string interval,
            CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"https://query1.finance.yahoo.com/v8/finance/chart/{yahooSymbol}?range={range}&interval={interval}", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var result = doc.RootElement
                .GetProperty("chart")
                .GetProperty("result")
                .EnumerateArray()
                .FirstOrDefault();

            if (result.ValueKind == JsonValueKind.Undefined ||
                !result.TryGetProperty("meta", out var meta))
            {
                return null;
            }

            var closes = ReadCloseSeries(result);
            decimal? price = TryGetDecimal(meta, "regularMarketPrice") ?? (closes.Count > 0 ? closes[^1] : null);
            var previousClose = TryGetDecimal(meta, "chartPreviousClose")
                ?? TryGetDecimal(meta, "previousClose")
                ?? (closes.Count >= 2 ? closes[^2] : null);

            if (price == null || previousClose == null || previousClose <= 0)
            {
                return null;
            }

            var change = price.Value - previousClose.Value;
            var changePercent = (change / previousClose.Value) * 100m;
            if (!IsPlausibleBistDailyChange(changePercent))
            {
                return null;
            }

            var marketDate = now.Date;
            if (TryGetLong(meta, "regularMarketTime", out var marketEpoch))
            {
                marketDate = ToTurkeyTime(DateTimeOffset.FromUnixTimeSeconds(marketEpoch).UtcDateTime).Date;
            }
            else if (TryGetLastTimestamp(result, out var lastEpoch))
            {
                marketDate = ToTurkeyTime(DateTimeOffset.FromUnixTimeSeconds(lastEpoch).UtcDateTime).Date;
            }

            var title = TryGetString(meta, "shortName")
                ?? TryGetString(meta, "longName")
                ?? symbol;

            return new MarketMover
            {
                Tarih = marketDate,
                SonGuncelleme = now,
                Sembol = symbol,
                Baslik = TrimTo(title, 100),
                Fiyat = price.Value,
                YuzdelikDegisim = Math.Round(changePercent, 2),
                MiktarDegisim = change
            };
        }

        private static async Task<MarketMover?> TryYahooQuoteOkuAsync(
            HttpClient httpClient,
            string yahooSymbol,
            string symbol,
            DateTime now,
            CancellationToken cancellationToken)
        {
            try
            {
                var response = await httpClient.GetAsync($"https://query1.finance.yahoo.com/v7/finance/quote?symbols={yahooSymbol}", cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("quoteResponse", out var quoteResponse) ||
                    !quoteResponse.TryGetProperty("result", out var results) ||
                    results.ValueKind != JsonValueKind.Array ||
                    results.GetArrayLength() == 0)
                {
                    return null;
                }

                var quote = results[0];
                var price = TryGetDecimal(quote, "regularMarketPrice");
                var changePercent = TryGetDecimal(quote, "regularMarketChangePercent");
                var change = TryGetDecimal(quote, "regularMarketChange");

                if (price == null ||
                    change == null ||
                    changePercent == null ||
                    !IsPlausibleBistDailyChange(changePercent.Value))
                {
                    return null;
                }

                var title = TryGetString(quote, "shortName")
                    ?? TryGetString(quote, "longName")
                    ?? symbol;

                return new MarketMover
                {
                    Tarih = GetExpectedMarketDate(ToTurkeyTime(now)),
                    SonGuncelleme = now,
                    Sembol = symbol,
                    Baslik = TrimTo(title, 100),
                    Fiyat = price.Value,
                    YuzdelikDegisim = Math.Round(changePercent.Value, 2),
                    MiktarDegisim = change.Value
                };
            }
            catch
            {
                return null;
            }
        }

        private static List<decimal> ReadCloseSeries(JsonElement result)
        {
            var closes = new List<decimal>();
            if (!result.TryGetProperty("indicators", out var indicators) ||
                !indicators.TryGetProperty("quote", out var quoteArray) ||
                quoteArray.ValueKind != JsonValueKind.Array ||
                quoteArray.GetArrayLength() == 0)
            {
                return closes;
            }

            var quote = quoteArray[0];
            if (!quote.TryGetProperty("close", out var closeArray) || closeArray.ValueKind != JsonValueKind.Array)
            {
                return closes;
            }

            foreach (var item in closeArray.EnumerateArray())
            {
                if (TryGetDecimal(item, out var close) && close > 0)
                {
                    closes.Add(close);
                }
            }

            return closes;
        }

        private static bool TryGetLastTimestamp(JsonElement result, out long value)
        {
            value = 0L;
            if (!result.TryGetProperty("timestamp", out var timestamps) || timestamps.ValueKind != JsonValueKind.Array)
            {
                return false;
            }

            foreach (var item in timestamps.EnumerateArray().Reverse())
            {
                if (item.ValueKind == JsonValueKind.Number && item.TryGetInt64(out value))
                {
                    return true;
                }
            }

            return false;
        }

        private static void UpdateCurrencySummary(
            ApplicationDbContext context,
            Dictionary<string, PiyasaOzeti> piyasaVeriMap,
            JsonElement root,
            string sourceProperty,
            string symbol,
            string title,
            DateTime now,
            CultureInfo trCulture)
        {
            if (!root.TryGetProperty(sourceProperty, out var source))
            {
                return;
            }

            if (!decimal.TryParse(source.GetProperty("Buying").GetString(), NumberStyles.Any, trCulture, out var fiyat))
            {
                return;
            }

            var degisimStr = source.GetProperty("Change").GetString()?.Replace("%", "");
            decimal.TryParse(degisimStr, NumberStyles.Any, trCulture, out var yuzde);
            var oncekiFiyat = yuzde != -100m ? fiyat / (1 + (yuzde / 100m)) : fiyat;
            var miktar = fiyat - oncekiFiyat;
            var model = UpsertSummary(context, piyasaVeriMap, symbol, title);

            model.Fiyat = fiyat;
            model.YuzdelikDegisim = yuzde;
            model.MiktarDegisim = miktar;
            model.Trend = yuzde >= 0 ? 1 : -1;
            model.SonGuncelleme = now;
        }

        private static PiyasaOzeti UpsertSummary(
            ApplicationDbContext context,
            Dictionary<string, PiyasaOzeti> piyasaVeriMap,
            string symbol,
            string title)
        {
            if (piyasaVeriMap.TryGetValue(symbol, out var model))
            {
                return model;
            }

            model = new PiyasaOzeti
            {
                Sembol = symbol,
                Baslik = title,
                SonGuncelleme = DateTime.UtcNow
            };
            context.PiyasaOzetleri.Add(model);
            piyasaVeriMap[symbol] = model;
            return model;
        }

        private int ConfigInt(string key, int defaultValue, int min, int max)
        {
            var value = _configuration.GetValue<int?>(key) ?? defaultValue;
            return Math.Clamp(value, min, max);
        }

        private decimal ConfigDecimal(string key, decimal defaultValue, decimal min, decimal max)
        {
            var value = _configuration.GetValue<decimal?>(key) ?? defaultValue;
            return Math.Clamp(value, min, max);
        }

        private TimeSpan GetWorkerDelay()
        {
            return TimeSpan.FromMinutes(ConfigInt("MarketData:WorkerWakeupMinutes", DefaultWorkerWakeupMinutes, 1, 60));
        }

        private static bool IsPlausibleBistDailyChange(decimal changePercent)
        {
            return Math.Abs(changePercent) <= MaxPlausibleBistDailyChangePercent;
        }

        private static string NormalizeSymbol(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }

        private static decimal? TryGetDecimal(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var property))
            {
                return null;
            }

            return TryGetDecimal(property, out var value) ? value : null;
        }

        private static bool TryGetDecimal(JsonElement element, out decimal value)
        {
            value = 0m;
            if (element.ValueKind == JsonValueKind.Number)
            {
                return element.TryGetDecimal(out value);
            }

            return element.ValueKind == JsonValueKind.String &&
                   decimal.TryParse(element.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private static string? TryGetString(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var property) ||
                property.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            var value = property.GetString();
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static bool TryGetLong(JsonElement element, string propertyName, out long value)
        {
            value = 0L;
            if (!element.TryGetProperty(propertyName, out var property) ||
                property.ValueKind != JsonValueKind.Number)
            {
                return false;
            }

            return property.TryGetInt64(out value);
        }

        private static bool TryReadDecimal(
            JsonElement element,
            string propertyName,
            CultureInfo culture,
            out decimal value)
        {
            value = 0m;
            if (!element.TryGetProperty(propertyName, out var property))
            {
                return false;
            }

            if (property.ValueKind == JsonValueKind.Number)
            {
                return property.TryGetDecimal(out value);
            }

            if (property.ValueKind != JsonValueKind.String)
            {
                return false;
            }

            var raw = property.GetString();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            raw = raw.Replace("%", string.Empty).Trim();
            return decimal.TryParse(raw, NumberStyles.Any, culture, out value) ||
                   decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private static DateTime ToTurkeyTime(DateTime utcDateTime)
        {
            return utcDateTime.Kind == DateTimeKind.Local
                ? TimeZoneInfo.ConvertTimeToUtc(utcDateTime).AddHours(3)
                : utcDateTime.ToUniversalTime().AddHours(3);
        }

        private static DateTime GetExpectedMarketDate(DateTime trTime)
        {
            var date = trTime.Date;
            return trTime.DayOfWeek switch
            {
                DayOfWeek.Saturday => date.AddDays(-1),
                DayOfWeek.Sunday => date.AddDays(-2),
                DayOfWeek.Monday when trTime.Hour < DefaultMarketOpenHour => date.AddDays(-3),
                _ when trTime.Hour < DefaultMarketOpenHour => PreviousBusinessDay(date),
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

        private static string TrimTo(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
}
