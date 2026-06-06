using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IPiyasaServisi
    {
        Task<BistStockPriceDto> FiyatGetirVeGuncelleAsync(
            string sembol,
            CancellationToken cancellationToken = default);
    }
}
