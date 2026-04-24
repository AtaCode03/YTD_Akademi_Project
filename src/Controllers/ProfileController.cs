using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProfileController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ─── GET: /Profile/Settings ───────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Index", "Home");

            var profile = await _context.Profiller
                .Include(p => p.Giriş)
                .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());

            if (profile?.Giriş == null)
            {
                await HttpContext.SignOutAsync("Cookies");
                return RedirectToAction("Index", "Home");
            }

            // Entity → ViewModel Mapping
            var viewModel = new ProfileSettingsViewModel
            {
                UserId = profile.UserId,
                FullName = profile.FullName,
                PhoneNumber = profile.PhoneNumber,
                DateOfBirth = profile.DateOfBirth,
                EducationLevel = profile.EducationLevel,
                Occupation = profile.Occupation,
                City = profile.City,
                AboutMe = profile.AboutMe,
                ProfileImageUrl = profile.ProfileImageUrl,
                Email = profile.Giriş.Email
            };

            return View(viewModel);
        }

        // ─── POST: /Profile/Settings ──────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(ProfileSettingsViewModel model)
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Index", "Home");

            var profile = await _context.Profiller
                .Include(p => p.Giriş)
                .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());

            if (profile?.Giriş == null)
            {
                await HttpContext.SignOutAsync("Cookies");
                return RedirectToAction("Index", "Home");
            }

            // Validation hatası varsa email'i tekrar set et
            model.Email = profile.Giriş.Email;
            model.ProfileImageUrl = profile.ProfileImageUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // ── Profil Fotoğrafı Upload ──────────────────────────────────
            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                // Dosya boyutu kontrolü (Max 5MB)
                if (model.ProfileImage.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProfileImage", "Dosya boyutu en fazla 5 MB olabilir.");
                    return View(model);
                }

                // Dosya formatı kontrolü
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ProfileImage", "Sadece JPG, PNG veya WEBP formatları desteklenir.");
                    return View(model);
                }

                // Dosyayı kaydet
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{profile.UserId}_{DateTime.UtcNow.Ticks}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Eski dosyayı sil
                if (!string.IsNullOrEmpty(profile.ProfileImageUrl))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, profile.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                profile.ProfileImageUrl = $"/images/profiles/{uniqueFileName}";
            }

            // ── Veritabanı Güncelleme ────────────────────────────────────
            profile.FullName = model.FullName;
            profile.PhoneNumber = model.PhoneNumber;
            profile.DateOfBirth = model.DateOfBirth;
            profile.EducationLevel = model.EducationLevel;
            profile.Occupation = model.Occupation;
            profile.City = model.City;
            profile.AboutMe = model.AboutMe;
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi!";
            return RedirectToAction("Settings");
        }
    }
}
