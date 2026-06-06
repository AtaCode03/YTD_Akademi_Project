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
        private const decimal MaxDailyMoverPercent = 10m;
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
                // YENÄ° SÄ°STEM: Cookie'den UserId (HÄ±zlÄ±)
                profile = await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.UserId == parsedUserId);
            }
            else
            {
                // ESKÄ° SÄ°STEM: Cookie'den Email (Geriye Uyumluluk - F5 atanlarÄ± log out yapmaz)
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
            var portfolioRows = await LoadPortfolioRowsAsync(userId);
            var cashBalance = await GetCashBalanceAsync(userId, profile.SimulationBalance);
            var summary = BuildPortfolioSummary(cashBalance, portfolioRows);
            ViewBag.PortfolioSummary = summary;
            ViewBag.PortfolioRows = portfolioRows;
            ViewBag.PerformancePoints = BuildPerformancePoints(summary);

            var pendingOrders = await _context.BekleyenEmirler
                .AsNoTracking()
                .Where(e => e.UserId == userId && e.Durum == BekleyenEmirDurumlari.Bekliyor)
                .OrderByDescending(e => e.EmirTarihi)
                .Take(5)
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
            ViewBag.PendingOrders = pendingOrders;

            // Piyasa Ã–zeti Verilerini Ã‡ek
            var semboller = new[] { "BIST100", "USDTRY", "EURTRY", "ALTIN" };
            var piyasaVerileri = await _context.PiyasaOzetleri
                .Where(p => semboller.Contains(p.Sembol))
                .OrderBy(p => p.Id)
                .ToListAsync();
            ViewBag.PiyasaVerileri = piyasaVerileri;
            ViewBag.PiyasaOzetEtiketi = BuildMarketDataLabel(DateTime.UtcNow.AddHours(3));

            // Haberleri Ã‡ek
            var haberler = await _context.PiyasaHaberleri
                .OrderByDescending(h => h.YayinTarihi)
                .Take(4)
                .ToListAsync();
            ViewBag.Haberler = haberler;

            // En Ã‡ok KazandÄ±ran / Kaybettirenleri Ã‡ek
            var movers = await LoadMarketMoversForDashboardAsync();
            ViewBag.MarketMovers = movers;

            // AI Analizini Ã‡ek
            var aiData = await _context.AIDuyarlilikler
                .OrderByDescending(a => a.Tarih)
                .ThenByDescending(a => a.Id)
                .FirstOrDefaultAsync();
            ViewBag.AIDuyarlilik = aiData;

            return View(profile);
        }

        private async Task<decimal> GetCashBalanceAsync(Guid userId, decimal fallbackBalance)
        {
            return await _context.KullaniciCuzdanlar
                .AsNoTracking()
                .Where(c => c.KullaniciId == userId)
                .Select(c => (decimal?)c.CashBalance)
                .FirstOrDefaultAsync() ?? fallbackBalance;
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

        private static decimal[] BuildPerformancePoints(PortfolioSummaryViewModel summary)
        {
            var baseValue = Math.Max(1000m, summary.TotalEquity);
            var trend = summary.DailyChangePercent >= 0 ? 1m : -1m;
            var weights = new[] { -0.028m, -0.018m, -0.01m, 0.004m, -0.002m, 0.014m, 0.009m, 0.022m, 0.017m, 0.03m };

            return weights
                .Select((weight, index) => Math.Round(baseValue * (1 + weight * trend + index * 0.001m), 2))
                .ToArray();
        }

        private async Task<List<MarketMover>> LoadMarketMoversForDashboardAsync()
        {
            var expectedMarketDate = GetExpectedMarketDate(DateTime.UtcNow.AddHours(3));
            var validMovers = await _context.MarketMovers
                .AsNoTracking()
                .Where(m => m.YuzdelikDegisim >= -MaxDailyMoverPercent && m.YuzdelikDegisim <= MaxDailyMoverPercent)
                .ToListAsync();

            var gainers = PickThreeMovers(validMovers, expectedMarketDate, true);
            var losers = PickThreeMovers(validMovers, expectedMarketDate, false);

            for (var i = 0; i < gainers.Count; i++)
            {
                gainers[i].Sira = i + 1;
                gainers[i].IsGainer = true;
            }

            for (var i = 0; i < losers.Count; i++)
            {
                losers[i].Sira = i + 1;
                losers[i].IsGainer = false;
            }

            return gainers.Concat(losers).ToList();
        }

        private static List<MarketMover> PickThreeMovers(
            List<MarketMover> movers,
            DateTime expectedMarketDate,
            bool isGainer)
        {
            var candidates = movers
                .Where(m => m.IsGainer == isGainer)
                .OrderByDescending(m => m.Tarih == expectedMarketDate)
                .ThenByDescending(m => m.SonGuncelleme)
                .ThenBy(m => isGainer ? -m.YuzdelikDegisim : m.YuzdelikDegisim)
                .GroupBy(m => m.Sembol)
                .Select(g => g.First())
                .ToList();

            return (isGainer
                    ? candidates.OrderByDescending(m => m.YuzdelikDegisim)
                    : candidates.OrderBy(m => m.YuzdelikDegisim))
                .Take(3)
                .Select(CloneMover)
                .ToList();
        }

        private static MarketMover CloneMover(MarketMover mover)
        {
            return new MarketMover
            {
                Id = mover.Id,
                Tarih = mover.Tarih,
                SonGuncelleme = mover.SonGuncelleme,
                Sembol = mover.Sembol,
                Baslik = mover.Baslik,
                Fiyat = mover.Fiyat,
                YuzdelikDegisim = mover.YuzdelikDegisim,
                MiktarDegisim = mover.MiktarDegisim,
                IsGainer = mover.IsGainer,
                Sira = mover.Sira
            };
        }

        private static string BuildMarketDataLabel(DateTime trTime)
        {
            var expectedMarketDate = GetExpectedMarketDate(trTime);
            if (expectedMarketDate.DayOfWeek == DayOfWeek.Friday &&
                (trTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
                 trTime.DayOfWeek == DayOfWeek.Monday && trTime.Hour < 10))
            {
                return "Cuma kapanis";
            }

            return trTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || trTime.Hour < 10 || trTime.Hour > 18
                ? "Son kapanis"
                : "Anlik";
        }

        private static DateTime GetExpectedMarketDate(DateTime trTime)
        {
            var date = trTime.Date;

            return trTime.DayOfWeek switch
            {
                DayOfWeek.Saturday => date.AddDays(-1),
                DayOfWeek.Sunday => date.AddDays(-2),
                DayOfWeek.Monday when trTime.Hour < 10 => date.AddDays(-3),
                _ when trTime.Hour < 10 => PreviousBusinessDay(date),
                _ => date
            };
        }

        private static DateTime PreviousBusinessDay(DateTime date)
        {
            var previous = date.AddDays(-1);
            while (previous.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                previous = previous.AddDays(-1);
            }

            return previous;
        }
    }
}
