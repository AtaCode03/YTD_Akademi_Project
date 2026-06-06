namespace YTDAkademi.Models
{
    public sealed record BistStockPriceDto
    {
        public string Symbol { get; init; } = string.Empty;
        public string YahooSymbol { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public decimal PreviousClose { get; init; }
        public decimal Change { get; init; }
        public decimal ChangePercent { get; init; }
        public string Currency { get; init; } = "TRY";
        public DateTimeOffset RegularMarketTime { get; init; }
        public DateTimeOffset FetchedAt { get; init; }
        public bool Delayed { get; init; } = true;
        public string Source { get; init; } = "Yahoo Finance";
        public bool Stale { get; init; }
    }
}
