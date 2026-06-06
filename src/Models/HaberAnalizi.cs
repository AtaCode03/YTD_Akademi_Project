using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("HaberAnalizleri")]
    public class HaberAnalizi
    {
        [Key]
        public long Id { get; set; }

        public int PiyasaHaberiId { get; set; }

        [Required, MaxLength(20)]
        public string Sentiment { get; set; } = "Notr";

        [Column(TypeName = "decimal(5, 4)")]
        public decimal SentimentScore { get; set; }

        public int OnemDerecesi { get; set; }

        public bool IsManipulative { get; set; }

        public bool IsLowQuality { get; set; }

        [MaxLength(300)]
        public string? FilterReason { get; set; }

        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(PiyasaHaberiId))]
        public virtual PiyasaHaberi? Haber { get; set; }
    }
}
