using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace YTDAkademi.Models
{
    public class ProfileSettingsViewModel
    {
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [MaxLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [MaxLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        [Display(Name = "Telefon Numarası")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        [Display(Name = "Eğitim Durumu")]
        public string? EducationLevel { get; set; }

        [MaxLength(100, ErrorMessage = "Meslek en fazla 100 karakter olabilir.")]
        [Display(Name = "Meslek")]
        public string? Occupation { get; set; }

        [MaxLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir.")]
        [Display(Name = "Şehir")]
        public string? City { get; set; }

        [MaxLength(500, ErrorMessage = "Hakkımda en fazla 500 karakter olabilir.")]
        [Display(Name = "Hakkımda")]
        public string? AboutMe { get; set; }

        // Mevcut profil fotoğrafı URL'si (gösterim için)
        public string? ProfileImageUrl { get; set; }

        // Yeni profil fotoğrafı upload (form binding)
        [Display(Name = "Profil Fotoğrafı")]
        public IFormFile? ProfileImage { get; set; }

        // E-posta sadece gösterim için (readonly, form dışı)
        public string? Email { get; set; }
    }
}
