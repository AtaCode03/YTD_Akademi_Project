using System.Text.Json;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public sealed class YahooFinanceBistStockDataProvider : IBistStockDataProvider
    {
        private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);
        private readonly HttpClient _httpClient;
        private readonly ILogger<YahooFinanceBistStockDataProvider> _logger;

        public YahooFinanceBistStockDataProvider(
            HttpClient httpClient,
            ILogger<YahooFinanceBistStockDataProvider> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IReadOnlyList<BistStockPriceDto>> GetPricesAsync(
            IReadOnlyCollection<string> symbols,
            CancellationToken cancellationToken = default)
        {
            if (symbols.Count == 0)
            {
                return Array.Empty<BistStockPriceDto>();
            }

            // Yahoo Finance is an unofficial/free source here. Data can be delayed,
            // unavailable, rate-limited, or changed without notice. This code only
            // displays prices and must not be treated as investment advice.
            var requestedSymbols = symbols
                .Select(symbol => symbol.Trim().ToUpperInvariant().Replace(".IS", string.Empty))
                .Where(symbol => !string.IsNullOrWhiteSpace(symbol))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (requestedSymbols.Length == 0)
            {
                return Array.Empty<BistStockPriceDto>();
            }

            try
            {
                var quotePrices = await GetQuotePricesAsync(requestedSymbols, cancellationToken);
                if (quotePrices.Count == requestedSymbols.Length)
                {
                    return SortByBistOrder(quotePrices);
                }

                var returnedSymbols = quotePrices
                    .Select(quote => quote.Symbol)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missingSymbols = requestedSymbols
                    .Where(symbol => !returnedSymbols.Contains(symbol))
                    .ToArray();
                var chartPrices = await GetChartPricesAsync(missingSymbols, cancellationToken);

                return SortByBistOrder(quotePrices.Concat(chartPrices).ToList());
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(
                    ex,
                    "Yahoo Finance quote endpoint failed. Falling back to chart endpoint for {SymbolCount} BIST symbols.",
                    requestedSymbols.Length);

                return SortByBistOrder(await GetChartPricesAsync(requestedSymbols, cancellationToken));
            }
        }

        private async Task<IReadOnlyList<BistStockPriceDto>> GetQuotePricesAsync(
            IReadOnlyCollection<string> requestedSymbols,
            CancellationToken cancellationToken)
        {
            var yahooSymbols = requestedSymbols
                .Select(symbol => $"{symbol}.IS")
                .ToArray();
            var requestPath = $"v7/finance/quote?symbols={string.Join(",", yahooSymbols.Select(Uri.EscapeDataString))}";

            _logger.LogInformation("Yahoo Finance request symbols: {YahooSymbols}", string.Join(", ", yahooSymbols));

            using var response = await _httpClient.GetAsync(requestPath, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("quoteResponse", out var quoteResponse) ||
                !quoteResponse.TryGetProperty("result", out var results) ||
                results.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidOperationException("Yahoo Finance response format is not valid.");
            }

            var prices = new List<BistStockPriceDto>();
            var fetchedAt = DateTimeOffset.UtcNow.ToOffset(TurkeyOffset);
            foreach (var item in results.EnumerateArray())
            {
                var yahooSymbol = GetString(item, "symbol");
                if (string.IsNullOrWhiteSpace(yahooSymbol) ||
                    !yahooSymbol.EndsWith(".IS", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Skipping unexpected Yahoo symbol: {YahooSymbol}", yahooSymbol);
                    continue;
                }

                var normalizedYahooSymbol = yahooSymbol!.ToUpperInvariant();
                var symbol = normalizedYahooSymbol.Replace(".IS", string.Empty, StringComparison.OrdinalIgnoreCase);
                var price = GetDecimal(item, "regularMarketPrice");

                if (string.IsNullOrWhiteSpace(symbol) || price is null or <= 0)
                {
                    continue;
                }

                var normalizedSymbol = symbol!.ToUpperInvariant();
                var change = GetDecimal(item, "regularMarketChange") ?? 0m;
                var changePercent = GetDecimal(item, "regularMarketChangePercent") ?? 0m;
                var previousClose = GetDecimal(item, "regularMarketPreviousClose") ??
                    (change != 0m ? price.Value - change : price.Value);
                var currency = GetString(item, "currency") ?? "TRY";
                var unixTime = GetInt64(item, "regularMarketTime");
                var regularMarketTime = unixTime.HasValue
                    ? DateTimeOffset.FromUnixTimeSeconds(unixTime.Value).ToOffset(TurkeyOffset)
                    : fetchedAt;

                _logger.LogInformation(
                    "Yahoo quote {YahooSymbol}: raw regularMarketPrice={Price}, change={Change}, changePercent={ChangePercent}, regularMarketTime={RegularMarketTime}",
                    normalizedYahooSymbol,
                    price.Value,
                    change,
                    changePercent,
                    regularMarketTime);

                prices.Add(new BistStockPriceDto
                {
                    Symbol = normalizedSymbol,
                    YahooSymbol = normalizedYahooSymbol,
                    Price = Math.Round(price.Value, 4),
                    PreviousClose = Math.Round(previousClose, 4),
                    Change = Math.Round(change, 4),
                    ChangePercent = Math.Round(changePercent, 2),
                    Currency = currency,
                    RegularMarketTime = regularMarketTime,
                    FetchedAt = fetchedAt,
                    Delayed = true,
                    Source = "Yahoo Finance",
                    Stale = false
                });
            }

            if (prices.Count == 0)
            {
                throw new InvalidOperationException("Yahoo Finance did not return usable BIST quote data.");
            }

            var missingCount = requestedSymbols.Count - prices.Count;
            if (missingCount > 0)
            {
                _logger.LogWarning(
                    "Yahoo Finance returned {ReturnedCount}/{RequestedCount} BIST quotes.",
                    prices.Count,
                    requestedSymbols.Count);
            }

            return prices;
        }

        private async Task<IReadOnlyList<BistStockPriceDto>> GetChartPricesAsync(
            IReadOnlyCollection<string> requestedSymbols,
            CancellationToken cancellationToken)
        {
            if (requestedSymbols.Count == 0)
            {
                return Array.Empty<BistStockPriceDto>();
            }

            var throttler = new SemaphoreSlim(8);
            var fetchedAt = DateTimeOffset.UtcNow.ToOffset(TurkeyOffset);
            var tasks = requestedSymbols.Select(async symbol =>
            {
                await throttler.WaitAsync(cancellationToken);
                try
                {
                    return await GetChartPriceAsync(symbol, fetchedAt, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Yahoo Finance chart quote failed for {YahooSymbol}.", $"{symbol}.IS");
                    return null;
                }
                finally
                {
                    throttler.Release();
                }
            });

            var prices = (await Task.WhenAll(tasks))
                .Where(price => price != null)
                .Select(price => price!)
                .ToList();

            if (prices.Count == 0)
            {
                throw new InvalidOperationException("Yahoo Finance chart endpoint did not return usable BIST quote data.");
            }

            return prices;
        }

        private async Task<BistStockPriceDto> GetChartPriceAsync(
            string symbol,
            DateTimeOffset fetchedAt,
            CancellationToken cancellationToken)
        {
            var yahooSymbol = $"{symbol}.IS";
            var requestPath = $"v8/finance/chart/{Uri.EscapeDataString(yahooSymbol)}?range=1d&interval=1m";
            _logger.LogInformation("Yahoo Finance chart request symbol: {YahooSymbol}", yahooSymbol);

            using var response = await _httpClient.GetAsync(requestPath, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("chart", out var chart) ||
                !chart.TryGetProperty("result", out var results) ||
                results.ValueKind != JsonValueKind.Array ||
                results.GetArrayLength() == 0 ||
                !results[0].TryGetProperty("meta", out var meta))
            {
                throw new InvalidOperationException($"Yahoo Finance chart response format is not valid for {yahooSymbol}.");
            }

            var returnedYahooSymbol = (GetString(meta, "symbol") ?? yahooSymbol).ToUpperInvariant();
            if (!returnedYahooSymbol.Equals(yahooSymbol, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Yahoo Finance returned unexpected chart symbol {returnedYahooSymbol} for {yahooSymbol}.");
            }

            var price = GetDecimal(meta, "regularMarketPrice");
            if (price is null or <= 0)
            {
                throw new InvalidOperationException($"Yahoo Finance chart response does not include a usable price for {yahooSymbol}.");
            }

            var previousClose = GetDecimal(meta, "previousClose") ?? GetDecimal(meta, "chartPreviousClose");
            var change = previousClose is > 0
                ? price.Value - previousClose.Value
                : 0m;
            var changePercent = previousClose is > 0
                ? change / previousClose.Value * 100m
                : 0m;
            var currency = GetString(meta, "currency") ?? "TRY";
            var unixTime = GetInt64(meta, "regularMarketTime");
            var regularMarketTime = unixTime.HasValue
                ? DateTimeOffset.FromUnixTimeSeconds(unixTime.Value).ToOffset(TurkeyOffset)
                : fetchedAt;

            _logger.LogInformation(
                "Yahoo chart quote {YahooSymbol}: raw regularMarketPrice={Price}, change={Change}, changePercent={ChangePercent}, regularMarketTime={RegularMarketTime}",
                returnedYahooSymbol,
                price.Value,
                change,
                changePercent,
                regularMarketTime);

            return new BistStockPriceDto
            {
                Symbol = symbol.ToUpperInvariant(),
                YahooSymbol = returnedYahooSymbol,
                Price = Math.Round(price.Value, 4),
                PreviousClose = Math.Round(previousClose ?? price.Value, 4),
                Change = Math.Round(change, 4),
                ChangePercent = Math.Round(changePercent, 2),
                Currency = currency,
                RegularMarketTime = regularMarketTime,
                FetchedAt = fetchedAt,
                Delayed = true,
                Source = "Yahoo Finance",
                Stale = false
            };
        }

        private static IReadOnlyList<BistStockPriceDto> SortByBistOrder(IEnumerable<BistStockPriceDto> prices)
        {
            return prices
                .OrderBy(price => Array.IndexOf(Bist100Symbols.Symbols, price.Symbol))
                .ToList();
        }

        private static string? GetString(JsonElement item, string propertyName)
        {
            return item.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
        }

        private static decimal? GetDecimal(JsonElement item, string propertyName)
        {
            if (!item.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.Number)
            {
                return null;
            }

            return property.TryGetDecimal(out var value) ? value : null;
        }

        private static long? GetInt64(JsonElement item, string propertyName)
        {
            if (!item.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.Number)
            {
                return null;
            }

            return property.TryGetInt64(out var value) ? value : null;
        }
    }
}
