using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Controllers
{
    [Authorize]
    public class PortfoyumController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PortfoyumController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var profile = await ResolveProfileAsync();
            if (profile?.Giriş == null)
            {
                await HttpContext.SignOutAsync("Cookies");
                return RedirectToAction("Index", "Home");
            }

            var positions = await LoadPortfolioRowsAsync(profile.UserId);
            var cashBalance = await GetCashBalanceAsync(profile.UserId, profile.SimulationBalance);
            ViewBag.Profile = profile;
            ViewBag.PortfolioRows = positions;
            ViewBag.PortfolioSummary = BuildPortfolioSummary(cashBalance, positions);

            ViewBag.PendingOrders = await _context.BekleyenEmirler
                .AsNoTracking()
                .Where(e => e.UserId == profile.UserId && e.Durum == BekleyenEmirDurumlari.Bekliyor)
                .OrderByDescending(e => e.EmirTarihi)
                .Select(e => new PendingOrderViewModel
                {
                    Symbol = e.Sembol,
                    Side = e.IslemTipi,
                    Quantity = e.Miktar,
                    EstimatedPrice = e.TahminiFiyat,
                    BlockedAmount = e.IslemTipi == "AL" ? e.BlokeTutar : e.Miktar,
                    Status = e.Durum,
                    CreatedAt = e.EmirTarihi
                })
                .ToListAsync();

            ViewBag.RecentTrades = await _context.IslemGecmisleri
                .AsNoTracking()
                .Where(i => i.UserId == profile.UserId)
                .OrderByDescending(i => i.Tarih)
                .Take(12)
                .ToListAsync();

            return View();
        }

        private async Task<decimal> GetCashBalanceAsync(Guid userId, decimal fallbackBalance)
        {
            return await _context.KullaniciCuzdanlar
                .AsNoTracking()
                .Where(c => c.KullaniciId == userId)
                .Select(c => (decimal?)c.CashBalance)
                .FirstOrDefaultAsync() ?? fallbackBalance;
        }

        private async Task<KullaniciBilgileri?> ResolveProfileAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userIdClaim) &&
                Guid.TryParse(userIdClaim, out var userId))
            {
                return await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.UserId == userId);
            }

            var email = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return await _context.Profiller
                .Include(p => p.Giriş)
                .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());
        }

        private async Task<List<PortfolioRowViewModel>> LoadPortfolioRowsAsync(Guid userId)
        {
            var positions = await _context.Portfoyler
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();

            if (positions.Count == 0)
            {
                return new List<PortfolioRowViewModel>();
            }

            var symbols = positions.Select(p => p.Sembol).Distinct().ToArray();
            var priceRows = await _context.MarketMovers
                .AsNoTracking()
                .Where(m => symbols.Contains(m.Sembol))
                .ToListAsync();
            var prices = priceRows
                .GroupBy(m => m.Sembol, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(m => m.SonGuncelleme).First(), StringComparer.OrdinalIgnoreCase);

            var stockNames = await _context.BistStocks
                .AsNoTracking()
                .Where(s => symbols.Contains(s.Symbol))
                .ToDictionaryAsync(s => s.Symbol, s => s.CompanyName);

            return positions
                .Select(position =>
                {
                    prices.TryGetValue(position.Sembol, out var price);
                    stockNames.TryGetValue(position.Sembol, out var name);

                    return new PortfolioRowViewModel
                    {
                        Symbol = position.Sembol,
                        Name = name ?? position.Sembol,
                        Quantity = position.Miktar,
                        AverageCost = position.OrtalamaMaliyet,
                        CurrentPrice = price?.Fiyat > 0 ? price.Fiyat : position.OrtalamaMaliyet,
                        PreviousClose = ResolvePreviousClose(price, position.OrtalamaMaliyet),
                        ChangePercent = price?.YuzdelikDegisim ?? 0m
                    };
                })
                .OrderByDescending(row => row.MarketValue)
                .ToList();
        }

        private static decimal ResolvePreviousClose(MarketMover? price, decimal fallbackPrice)
        {
            if (price?.Fiyat > 0 && price.MiktarDegisim != 0m)
            {
                var previousClose = price.Fiyat - price.MiktarDegisim;
                if (previousClose > 0)
                {
                    return previousClose;
                }
            }

            return price?.Fiyat > 0 ? price.Fiyat : fallbackPrice;
        }

        private static PortfolioSummaryViewModel BuildPortfolioSummary(
            decimal cashBalance,
            IReadOnlyCollection<PortfolioRowViewModel> rows)
        {
            var portfolioValue = rows.Sum(row => row.MarketValue);
            var portfolioCost = rows.Sum(row => row.Cost);
            var previousCloseValue = rows.Sum(row => row.PreviousCloseValue);
            var dailyChange = rows.Sum(row => row.DailyChange);

            return new PortfolioSummaryViewModel
            {
                CashBalance = cashBalance,
                PortfolioValue = portfolioValue,
                PortfolioCost = portfolioCost,
                PreviousCloseValue = previousCloseValue,
                DailyChange = dailyChange,
                DailyChangePercent = previousCloseValue > 0 ? dailyChange / previousCloseValue * 100m : 0m
            };
        }
    }
}
