using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IPortfoyServisi
    {
        Task<PortfoyIslemSonucu> HisseAl(
            Guid kullaniciId,
            string sembol,
            int miktar,
            CancellationToken cancellationToken = default);

        Task<PortfoyIslemSonucu> HisseSat(
            Guid kullaniciId,
            string sembol,
            int miktar,
            CancellationToken cancellationToken = default);
    }

    public sealed record PortfoyIslemSonucu
    {
        public Guid KullaniciId { get; init; }
        public string HisseSembol { get; init; } = string.Empty;
        public string IslemTipi { get; init; } = string.Empty;
        public int Miktar { get; init; }
        public decimal Fiyat { get; init; }
        public decimal ToplamTutar { get; init; }
        public decimal CashBalance { get; init; }
        public int KalanMiktar { get; init; }
        public decimal OrtalamaMaliyet { get; init; }
        public decimal GerceklesenKarZarar { get; init; }
        public DateTime IslemTarihi { get; init; }
        public DateTimeOffset FiyatZamani { get; init; }
        public string FiyatKaynagi { get; init; } = string.Empty;

        public bool IsBuy => PortfoyIslemTipleri.IsBuy(IslemTipi);
        public bool IsSell => PortfoyIslemTipleri.IsSell(IslemTipi);
    }
}
