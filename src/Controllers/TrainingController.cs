using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Extensions;
using YTDAkademi.ModelBinding;
using YTDAkademi.Models;
using Microsoft.AspNetCore.Authorization;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers
{
    [Authorize]
    public class TrainingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHashidService _hashidService;

        public TrainingController(
            ApplicationDbContext context,
            IHashidService hashidService)
        {
            _context = context;
            _hashidService = hashidService;
        }

        // GET: /Training/Index (Eğitim Paneli Ana Sayfası)
        public async Task<IActionResult> Index()
        {
            // Sadece veritabanındaki dersleri alıp sayfaya gönderiyoruz
            var dersler = await _context.EgitimDersleri.ToListAsync();
            return View(dersler);
        }

        [HttpGet("/egitim/detay/{hashid}/{slug?}", Name = "TrainingDetail")]
        public async Task<IActionResult> Detay(
            [FromHashid("hashid")] int id,
            string? slug,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }

            var ders = await _context.EgitimDersleri
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

            if (ders == null)
            {
                return NotFound();
            }

            var canonicalSlug = ders.Baslik.ToUrlSlug();
            if (!string.Equals(slug, canonicalSlug, StringComparison.Ordinal))
            {
                return RedirectToRoutePermanent(
                    "TrainingDetail",
                    new
                    {
                        hashid = _hashidService.Encode(ders.Id),
                        slug = canonicalSlug
                    });
            }

            return View(ders);
        }
    }
}
