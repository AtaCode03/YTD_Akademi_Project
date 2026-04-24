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

        [Required, MaxLength(10)]
        public string IslemTipi { get; set; } = string.Empty; // "AL" veya "SAT"

        [Required]
        public int Miktar { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Fiyat { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ToplamTutar { get; set; }

        public DateTime Tarih { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual KullaniciGiris? User { get; set; }
    }
}
