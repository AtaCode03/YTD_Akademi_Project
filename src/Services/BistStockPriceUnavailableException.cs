namespace YTDAkademi.Services
{
    public sealed class BistStockPriceUnavailableException : Exception
    {
        public BistStockPriceUnavailableException(string message)
            : base(message)
        {
        }
    }
}
