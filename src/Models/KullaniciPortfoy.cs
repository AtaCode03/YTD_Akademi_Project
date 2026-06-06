using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("KullaniciPortfoy")]
    public class KullaniciPortfoy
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

        [Required]
        public int Miktar { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18, 6)")]
        public decimal OrtalamaMaliyet { get; set; } = 0.00m;

        [ForeignKey("UserId")]
        public virtual KullaniciGiris? User { get; set; }
    }
}
