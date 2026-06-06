using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/trading")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class TradingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ITradingService _tradingService;

        public TradingController(
            ApplicationDbContext context,
            ITradingService tradingService)
        {
            _context = context;
            _tradingService = tradingService;
        }

        [HttpPost("trade")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Trade(
            [FromBody] HisseTradeRequest request,
            CancellationToken cancellationToken)
        {
            var userId = await ResolveUserIdAsync(cancellationToken);
            if (userId == null)
            {
                return Unauthorized(new { message = "Oturum bulunamadı." });
            }

            var result = await _tradingService.ExecuteAsync(
                userId.Value,
                request,
                cancellationToken);

            return result.Success
                ? Ok(result.Payload)
                : StatusCode(result.StatusCode, result.Payload);
        }

        private async Task<Guid?> ResolveUserIdAsync(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userIdClaim) &&
                Guid.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }

            var email = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return await _context.Profiller
                .AsNoTracking()
                .Where(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower())
                .Select(p => (Guid?)p.UserId)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
