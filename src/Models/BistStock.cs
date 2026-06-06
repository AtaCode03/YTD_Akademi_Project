using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    public class BistStock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string SectorKey { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string SectorName { get; set; } = string.Empty;

        public bool IsBist30 { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime? UpdatedAt { get; set; }
    }
}
