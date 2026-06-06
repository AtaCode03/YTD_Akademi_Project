using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("MarketMovers")]
    public class MarketMover
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Tarih { get; set; } = DateTime.UtcNow.Date;

        public DateTime SonGuncelleme { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(50)]
        public string Sembol { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Baslik { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 4)")]
        public decimal Fiyat { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        public decimal YuzdelikDegisim { get; set; }

        [Column(TypeName = "decimal(18, 4)")]
        public decimal MiktarDegisim { get; set; }

        public bool IsGainer { get; set; }

        public int Sira { get; set; }
    }
}
