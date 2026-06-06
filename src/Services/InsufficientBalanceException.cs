using System.Globalization;

namespace YTDAkademi.Services
{
    public sealed class InsufficientBalanceException : InvalidOperationException
    {
        private static readonly CultureInfo TrCulture = new("tr-TR");

        public InsufficientBalanceException(decimal requiredAmount, decimal cashBalance)
            : base(BuildMessage(requiredAmount, cashBalance))
        {
            RequiredAmount = requiredAmount;
            CashBalance = cashBalance;
            MissingAmount = Math.Round(requiredAmount - cashBalance, 2, MidpointRounding.AwayFromZero);
        }

        public decimal RequiredAmount { get; }
        public decimal CashBalance { get; }
        public decimal MissingAmount { get; }

        private static string BuildMessage(decimal requiredAmount, decimal cashBalance)
        {
            var missingAmount = Math.Round(requiredAmount - cashBalance, 2, MidpointRounding.AwayFromZero);
            return $"Yetersiz Bakiye! Bu işlem için hesabınızda {missingAmount.ToString("N2", TrCulture)} TL daha olmalıdır.";
        }
    }
}
