using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IHistoricalMarketDataService
    {
        Task<int> EnsureBist100HistoryAsync(CancellationToken cancellationToken = default);
    }

    public class HistoricalMarketDataService : IHistoricalMarketDataService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HistoricalMarketDataService> _logger;

        public HistoricalMarketDataService(ApplicationDbContext context, ILogger<HistoricalMarketDataService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> EnsureBist100HistoryAsync(CancellationToken cancellationToken = default)
        {
            var oldestRequiredDate = DateTime.UtcNow.Date.AddYears(-10);
            var currentCount = await _context.Bist100HistoricalPrices
                .CountAsync(p => p.Date >= oldestRequiredDate, cancellationToken);

            if (currentCount >= 2400)
            {
                return 0;
            }

            var fetchedPrices = await FetchFromYahooAsync(cancellationToken);
            if (fetchedPrices.Count == 0)
            {
                _logger.LogWarning("[BIST100 History] Yahoo Finance veri kaynagi bos sonuc dondurdu.");
                return 0;
            }

            var existingByDate = await _context.Bist100HistoricalPrices
                .ToDictionaryAsync(p => p.Date, cancellationToken);

            var changed = 0;
            foreach (var price in fetchedPrices)
            {
                if (existingByDate.TryGetValue(price.Date, out var existing))
                {
                    existing.Open = price.Open;
                    existing.Close = price.Close;
                    existing.High = price.High;
                    existing.Low = price.Low;
                    existing.Volume = price.Volume;
                    existing.DailyReturnPercent = price.DailyReturnPercent;
                    existing.VolatilityPercent = price.VolatilityPercent;
                    existing.Source = price.Source;
                    existing.UpdatedAt = DateTime.UtcNow;
                    changed++;
                }
                else
                {
                    _context.Bist100HistoricalPrices.Add(price);
                    changed++;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("[BIST100 History] {Count} gunluk veri guncellendi.", changed);
            return changed;
        }

        private static async Task<List<Bist100HistoricalPrice>> FetchFromYahooAsync(CancellationToken cancellationToken)
        {
            var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var tenYearsAgoEpoch = DateTimeOffset.UtcNow.AddYears(-10).AddDays(-10).ToUnixTimeSeconds();
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/XU100.IS?period1={tenYearsAgoEpoch}&period2={nowEpoch}&interval=1d&events=history";

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

            var json = await httpClient.GetStringAsync(url, cancellationToken);
            using var document = JsonDocument.Parse(json);

            var result = document.RootElement
                .GetProperty("chart")
                .GetProperty("result")[0];

            var timestamps = result.GetProperty("timestamp").EnumerateArray().ToList();
            var quote = result.GetProperty("indicators").GetProperty("quote")[0];
            var opens = quote.GetProperty("open").EnumerateArray().ToList();
            var highs = quote.GetProperty("high").EnumerateArray().ToList();
            var lows = quote.GetProperty("low").EnumerateArray().ToList();
            var closes = quote.GetProperty("close").EnumerateArray().ToList();
            var volumes = quote.GetProperty("volume").EnumerateArray().ToList();

            var prices = new List<Bist100HistoricalPrice>();
            for (var i = 0; i < timestamps.Count; i++)
            {
                if (!TryGetDecimal(opens[i], out var open) ||
                    !TryGetDecimal(highs[i], out var high) ||
                    !TryGetDecimal(lows[i], out var low) ||
                    !TryGetDecimal(closes[i], out var close))
                {
                    continue;
                }

                var volume = TryGetLong(volumes[i], out var parsedVolume) ? parsedVolume : 0L;
                var date = DateTimeOffset.FromUnixTimeSeconds(timestamps[i].GetInt64()).UtcDateTime.Date;
                var dailyReturn = open > 0 ? ((close - open) / open) * 100m : 0m;
                var volatility = open > 0 ? ((high - low) / open) * 100m : 0m;

                prices.Add(new Bist100HistoricalPrice
                {
                    Date = date,
                    Open = open,
                    Close = close,
                    High = high,
                    Low = low,
                    Volume = volume,
                    DailyReturnPercent = decimal.Round(dailyReturn, 4),
                    VolatilityPercent = decimal.Round(volatility, 4),
                    Source = "Yahoo Finance",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            return prices;
        }

        private static bool TryGetDecimal(JsonElement element, out decimal value)
        {
            value = 0m;
            return element.ValueKind != JsonValueKind.Null &&
                   decimal.TryParse(element.GetRawText(), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryGetLong(JsonElement element, out long value)
        {
            value = 0L;
            return element.ValueKind != JsonValueKind.Null &&
                   long.TryParse(element.GetRawText(), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }
    }
}
