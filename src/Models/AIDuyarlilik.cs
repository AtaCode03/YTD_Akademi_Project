using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("AIDuyarlilik")]
    public class AIDuyarlilik
    {
        [Key]
        public int Id { get; set; }

        public DateTime Tarih { get; set; }

        [MaxLength(20)]
        public string Vakit { get; set; } = "Sabah";

        public float HaberPuani { get; set; }

        public float EndeksDegisimi { get; set; }

        [MaxLength(50)]
        public string TahminEdilenDurum { get; set; } = "Yeterli Veri Yok";

        public string AIOzet { get; set; } = string.Empty;

        [MaxLength(20)]
        public string YatirimKarari { get; set; } = "Yeterli Veri Yok";

        public string TeknikAnalizOzeti { get; set; } = string.Empty;

        public string HaberEtkisi { get; set; } = string.Empty;

        public string RiskFaktorleri { get; set; } = string.Empty;

        public int GuvenSkoru { get; set; }

        public bool HasEnoughData { get; set; }
    }
}
