using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("KullaniciCuzdan")]
    public class KullaniciCuzdan
    {
        [Key]
        public Guid KullaniciId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal CashBalance { get; set; } = 0.00m;

        [ForeignKey(nameof(KullaniciId))]
        public virtual KullaniciGiris? Kullanici { get; set; }
    }
}
