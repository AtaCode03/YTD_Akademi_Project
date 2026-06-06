using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YTDAkademi.Models
{
    [Table("KullaniciGiris")]
    public class KullaniciGiris
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(128)]
        public string PasswordSalt { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
        
        [Required, MaxLength(50)]
        public string AuthProvider { get; set; } = "Local"; // Local, Google, Github
        
        [MaxLength(255)]
        public string? ExternalId { get; set; } // Provider-specific unique ID
        
        public bool IsEmailVerified { get; set; } = false;
        public string? EmailVerificationCode { get; set; }
        public DateTime? EmailVerificationExpiry { get; set; }

        [Required, MaxLength(10)]
        public string KvkkAcceptedVersion { get; set; } = "1.1V";
        public DateTime KvkkAcceptedAt { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(10)]
        public string DisclaimerAcceptedVersion { get; set; } = "1.1V";
        public DateTime DisclaimerAcceptedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property - Relational link to Info
        public virtual KullaniciBilgileri? Bilgileri { get; set; }
        public virtual KullaniciCuzdan? Cuzdan { get; set; }
        public virtual ICollection<UserRefreshToken> RefreshTokens { get; set; } = new List<UserRefreshToken>();
    }
}
