using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("KullaniciHisseTercihleri")]
    public class KullaniciHisseTercihi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(20)]
        public string Sembol { get; set; } = string.Empty;

        public bool IsWatched { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AlertPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual KullaniciGiris? User { get; set; }
    }
}
