using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IBistStockDataProvider
    {
        Task<IReadOnlyList<BistStockPriceDto>> GetPricesAsync(
            IReadOnlyCollection<string> symbols,
            CancellationToken cancellationToken = default);
    }
}
