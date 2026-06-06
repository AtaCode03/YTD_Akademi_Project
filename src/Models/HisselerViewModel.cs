namespace YTDAkademi.Models
{
    public class HisselerViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public decimal SimulationBalance { get; set; }
        public decimal PortfolioMarketValue { get; set; }
        public decimal PortfolioCost { get; set; }
        public int TotalTradesCount { get; set; }
        public bool IsMarketOpen { get; set; }
        public string MarketStatusText { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
        public int LiveQuoteCount { get; set; }
        public int TotalQuoteCount { get; set; }
        public List<HisseCategoryViewModel> Categories { get; set; } = new();
        public List<HisseCardViewModel> Stocks { get; set; } = new();
        public List<HissePositionViewModel> Positions { get; set; } = new();
        public List<HisseTradeHistoryViewModel> RecentTrades { get; set; } = new();

        public bool HasLowLiveQuoteCoverage => TotalQuoteCount > 0 && LiveQuoteCount < Math.Ceiling(TotalQuoteCount * 0.7m);
        public decimal TotalEquity => SimulationBalance + PortfolioMarketValue;
        public decimal PortfolioProfitLoss => PortfolioMarketValue - PortfolioCost;
        public decimal PortfolioProfitLossPercent => PortfolioCost > 0
            ? PortfolioProfitLoss / PortfolioCost * 100
            : 0;
    }

    public class HisseCategoryViewModel
    {
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class HisseCardViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CategoryKey { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal ChangePercent { get; set; }
        public decimal ChangeAmount { get; set; }
        public string SparklinePoints { get; set; } = string.Empty;
        public int PositionQuantity { get; set; }
        public decimal AverageCost { get; set; }
        public bool IsBist30 { get; set; }
        public bool IsWatched { get; set; }
        public bool HasAlert { get; set; }
        public decimal? AlertPrice { get; set; }
        public bool HasLivePrice { get; set; }
        public DateTime? PriceUpdatedAt { get; set; }

        public bool IsUp => ChangePercent >= 0;
        public decimal PositionMarketValue => Math.Round(Price * PositionQuantity, 2);
        public decimal PositionProfitLoss => Math.Round((Price - AverageCost) * PositionQuantity, 2);
        public decimal PositionProfitLossPercent => AverageCost > 0
            ? Math.Round((Price - AverageCost) / AverageCost * 100, 2)
            : 0;
    }

    public class HissePositionViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal AverageCost { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal MarketValue { get; set; }
        public decimal Cost { get; set; }
        public decimal ProfitLoss { get; set; }
        public decimal ProfitLossPercent { get; set; }

        public bool IsProfit => ProfitLoss >= 0;
    }

    public class HisseTradeHistoryViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public string Side { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }

        public bool IsBuy => PortfoyIslemTipleri.IsBuy(Side);
    }

    public class HisseTradeRequest
    {
        public string Symbol { get; set; } = string.Empty;
        public string Side { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class HissePreferenceRequest
    {
        public string Symbol { get; set; } = string.Empty;
        public bool? IsWatched { get; set; }
        public decimal? AlertPrice { get; set; }
        public bool ClearAlert { get; set; }
    }
}
