using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;
using Microsoft.AspNetCore.Authorization;

namespace YTDAkademi.Controllers
{
    // [Authorize]
    public class TrainingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Training/Index (Eğitim Paneli Ana Sayfası)
        public async Task<IActionResult> Index()
        {
            // Sadece veritabanındaki dersleri alıp sayfaya gönderiyoruz
            var dersler = await _context.EgitimDersleri.ToListAsync();
            return View(dersler);
        }
    }
}
