using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("IslemGecmisi")]
    public class IslemGecmisi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(20)]
        public string Sembol { get; set; } = string.Empty;

        [NotMapped]
        public Guid KullaniciId
        {
            get => UserId;
            set => UserId = value;
        }

        [NotMapped]
        public string HisseSembol
        {
            get => Sembol;
            set => Sembol = value;
        }

        [Required, MaxLength(10)]
        public string IslemTipi { get; set; } = string.Empty; // "Buy" veya "Sell"

        [Required]
        public int Miktar { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal Fiyat { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ToplamTutar { get; set; }

        public DateTime Tarih { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public DateTime IslemTarihi
        {
            get => Tarih;
            set => Tarih = value;
        }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal GerceklesenKarZarar { get; set; } = 0.00m;

        [ForeignKey("UserId")]
        public virtual KullaniciGiris? User { get; set; }
    }

    public static class PortfoyIslemTipleri
    {
        public const string Buy = "Buy";
        public const string Sell = "Sell";

        public static bool IsBuy(string value)
        {
            return string.Equals(value, Buy, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "AL", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSell(string value)
        {
            return string.Equals(value, Sell, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "SAT", StringComparison.OrdinalIgnoreCase);
        }
    }
}
