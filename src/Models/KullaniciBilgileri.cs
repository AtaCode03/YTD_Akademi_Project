using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("KullaniciBilgileri")]
    public class KullaniciBilgileri
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal SimulationBalance { get; set; } = 0.00m;

        public int TotalTradesCount { get; set; } = 0;
        public int? RiskProfileScore { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string? EducationLevel { get; set; }

        [MaxLength(100)]
        public string? Occupation { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(500)]
        public string? AboutMe { get; set; }

        public string? ProfileImageUrl { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation Property - Back to Giriş
        [ForeignKey("UserId")]
        public virtual KullaniciGiris? Giriş { get; set; }
    }
}
