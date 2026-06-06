using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    /// <summary>
    /// Piyasa kapaliyken alinan emirleri acilis seansinda islenmek uzere saklar.
    /// </summary>
    [Table("BekleyenEmir")]
    public class BekleyenEmir
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(20)]
        public string Sembol { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string IslemTipi { get; set; } = string.Empty;

        [Required]
        public int Miktar { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TahminiFiyat { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal BlokeTutar { get; set; }

        [Required, MaxLength(30)]
        public string Durum { get; set; } = BekleyenEmirDurumlari.Bekliyor;

        public DateTime EmirTarihi { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual KullaniciGiris? User { get; set; }
    }

    /// <summary>
    /// Bekleyen emir durumlarini tek yerde tutarak string yazim hatalarini engeller.
    /// </summary>
    public static class BekleyenEmirDurumlari
    {
        public const string Bekliyor = "Bekliyor";
        public const string Gerceklesti = "Gerceklesti";
        public const string IptalBakiyeYetersiz = "Iptal_BakiyeYetersiz";
    }
}
