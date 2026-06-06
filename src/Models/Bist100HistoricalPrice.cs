using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("Bist100HistoricalPrices")]
    public class Bist100HistoricalPrice
    {
        [Key]
        public long Id { get; set; }

        public DateTime Date { get; set; }

        [Column(TypeName = "decimal(18, 4)")]
        public decimal Open { get; set; }

        [Column(TypeName = "decimal(18, 4)")]
        public decimal Close { get; set; }

        [Column(TypeName = "decimal(18, 4)")]
        public decimal High { get; set; }

        [Column(TypeName = "decimal(18, 4)")]
        public decimal Low { get; set; }

        public long Volume { get; set; }

        [Column(TypeName = "decimal(9, 4)")]
        public decimal DailyReturnPercent { get; set; }

        [Column(TypeName = "decimal(9, 4)")]
        public decimal VolatilityPercent { get; set; }

        [MaxLength(50)]
        public string Source { get; set; } = "Yahoo Finance";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
