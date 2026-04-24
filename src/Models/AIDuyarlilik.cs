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
        public string Vakit { get; set; } = "Sabah"; // "Sabah" veya "Kapanış"
        
        public float HaberPuani { get; set; }
        
        public float EndeksDegisimi { get; set; }
        
        [MaxLength(50)]
        public string TahminEdilenDurum { get; set; } = "Nötr"; // "Panik", "Temkinli", "Nötr", "İyimser", "Coşku"
        
        public string AIOzet { get; set; } = string.Empty;
    }
}
