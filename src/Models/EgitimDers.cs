using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("EgitimDersleri")]
    public class EgitimDers
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        [MaxLength(255)]
        public string? KapakGorseliUrl { get; set; }

        [MaxLength(255)]
        public string? VideoUrl { get; set; }
    }
}
