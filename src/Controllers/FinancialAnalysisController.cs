using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;

namespace YTDAkademi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/financial-analysis")]
    public class FinancialAnalysisController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FinancialAnalysisController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("latest")]
        public async Task<IActionResult> Latest()
        {
            var analysis = await _context.AIDuyarlilikler
                .OrderByDescending(a => a.Tarih)
                .ThenByDescending(a => a.Id)
                .FirstOrDefaultAsync();

            if (analysis == null)
            {
                return NotFound(new
                {
                    message = "Henuz finansal analiz uretilmedi.",
                    decision = "Yeterli Veri Yok"
                });
            }

            return Ok(new
            {
                question = "Bugun yatirim yapilir mi?",
                decision = analysis.YatirimKarari,
                reason = analysis.AIOzet,
                technicalSummary = analysis.TeknikAnalizOzeti,
                newsImpact = analysis.HaberEtkisi,
                riskFactors = analysis.RiskFaktorleri,
                confidenceScore = analysis.GuvenSkoru,
                hasEnoughData = analysis.HasEnoughData,
                generatedAt = analysis.Tarih,
                disclaimer = "Bu cikti kesin yatirim tavsiyesi degildir; yalnizca veriye dayali analiz sunar."
            });
        }
    }
}
