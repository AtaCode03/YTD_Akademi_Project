using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IBistStockPriceService
    {
        Task<IReadOnlyList<BistStockPriceDto>> GetBist100PricesAsync(
            bool forceRefresh = false,
            CancellationToken cancellationToken = default);

        Task<BistStockPriceDto> GetPriceAsync(
            string symbol,
            bool forceRefresh = false,
            CancellationToken cancellationToken = default);
    }
}
