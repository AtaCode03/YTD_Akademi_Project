using System.ComponentModel.DataAnnotations;

namespace YTDAkademi.Models
{
    public class PiyasaHaberi
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(300)]
        public string Baslik { get; set; } = null!;
        
        public string? Ozet { get; set; }
        public string? Url { get; set; }
        
        [MaxLength(100)]
        public string? Kaynak { get; set; }
        
        public DateTime YayinTarihi { get; set; }
        
        [MaxLength(50)]
        public string? Kategori { get; set; }
        
        public DateTime SonGuncelleme { get; set; } = DateTime.UtcNow;

        public virtual HaberAnalizi? Analiz { get; set; }
    }
}
