namespace YTDAkademi.Models
{
    public sealed class PortfolioSummaryViewModel
    {
        public decimal CashBalance { get; set; }
        public decimal PortfolioValue { get; set; }
        public decimal PortfolioCost { get; set; }
        public decimal PreviousCloseValue { get; set; }
        public decimal ProfitLoss => PortfolioValue - PortfolioCost;
        public decimal ProfitLossPercent => PortfolioCost > 0 ? ProfitLoss / PortfolioCost * 100 : 0;
        public decimal TotalEquity => CashBalance + PortfolioValue;
        public decimal DailyChange { get; set; }
        public decimal DailyChangePercent { get; set; }
    }

    public sealed class PortfolioRowViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal AverageCost { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal PreviousClose { get; set; }
        public decimal ChangePercent { get; set; }
        public decimal MarketValue => Math.Round(CurrentPrice * Quantity, 2);
        public decimal Cost => Math.Round(AverageCost * Quantity, 2);
        public decimal ProfitLoss => MarketValue - Cost;
        public decimal ProfitLossPercent => Cost > 0 ? ProfitLoss / Cost * 100 : 0;
        public decimal PreviousCloseValue => Math.Round(PreviousClose * Quantity, 2);
        public decimal DailyChange => Math.Round((CurrentPrice - PreviousClose) * Quantity, 2);
    }

    public sealed class PendingOrderViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public string Side { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal EstimatedPrice { get; set; }
        public decimal BlockedAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
