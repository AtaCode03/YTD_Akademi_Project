using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            KullaniciBilgileri? profile = null;

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                // YENİ SİSTEM: Cookie'den UserId (Hızlı)
                profile = await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.UserId == parsedUserId);
            }
            else
            {
                // ESKİ SİSTEM: Cookie'den Email (Geriye Uyumluluk - F5 atanları log out yapmaz)
                var email = User.Identity?.Name;
                if (!string.IsNullOrEmpty(email))
                {
                    profile = await _context.Profiller
                        .Include(p => p.Giriş)
                        .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());
                }
            }

            if (profile?.Giriş == null) 
            {
                await HttpContext.SignOutAsync("Cookies");
                return RedirectToAction("Index", "Home");
            }

            var userId = profile.Giriş.Id;

            // Piyasa Özeti Verilerini Çek
            var semboller = new[] { "BIST100", "USDTRY", "EURTRY", "ALTIN" };
            var piyasaVerileri = await _context.PiyasaOzetleri
                .Where(p => semboller.Contains(p.Sembol))
                .OrderBy(p => p.Id)
                .ToListAsync();
            ViewBag.PiyasaVerileri = piyasaVerileri;

            // Haberleri Çek
            var haberler = await _context.PiyasaHaberleri
                .OrderByDescending(h => h.YayinTarihi)
                .Take(4)
                .ToListAsync();
            ViewBag.Haberler = haberler;

            // En Çok Kazandıran / Kaybettirenleri Çek
            var movers = await _context.MarketMovers.ToListAsync();
            ViewBag.MarketMovers = movers;

            // AI Analizini Çek
            var aiData = await _context.AIDuyarlilikler.OrderByDescending(a => a.Tarih).FirstOrDefaultAsync();
            ViewBag.AIDuyarlilik = aiData;

            return View(profile);
        }
    }
}
