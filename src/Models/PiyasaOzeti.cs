using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("PiyasaOzetleri")]
    public class PiyasaOzeti
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Sembol { get; set; } = string.Empty; // "BIST100", "USDTRY", "EURTRY", "ALTIN"

        [Required, MaxLength(100)]
        public string Baslik { get; set; } = string.Empty; // "BIST 100", "USD / TRY", "EUR / TRY", "ALTIN (Gram)"

        [Column(TypeName = "decimal(18, 4)")]
        public decimal Fiyat { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        public decimal YuzdelikDegisim { get; set; } // +1.24, -0.32 vb.

        [Column(TypeName = "decimal(18, 4)")]
        public decimal MiktarDegisim { get; set; } // +120.63, -0.1230 vb.

        public int Trend { get; set; } // 1 = Yükseliş, -1 = Düşüş

        public DateTime SonGuncelleme { get; set; } = DateTime.UtcNow;
    }
}
