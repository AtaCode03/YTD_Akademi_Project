using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers
{
    [Authorize]
    public class HisselerController : Controller
    {
        private static readonly CultureInfo TrCulture = new("tr-TR");
        private static readonly TimeSpan MarketOpenTime = TimeSpan.FromHours(10);
        private static readonly TimeSpan MarketCloseTime = TimeSpan.FromHours(18);
        private readonly ApplicationDbContext _context;
        private readonly IBistStockPriceService _stockPriceService;
        private readonly ITradingService _tradingService;

        public HisselerController(
            ApplicationDbContext context,
            IBistStockPriceService stockPriceService,
            ITradingService tradingService)
        {
            _context = context;
            _stockPriceService = stockPriceService;
            _tradingService = tradingService;
        }

        public async Task<IActionResult> Index()
        {
            var profile = await ResolveProfileAsync();
            if (profile?.Giriş == null)
            {
                await HttpContext.SignOutAsync("Cookies");
                return RedirectToAction("Index", "Home");
            }

            var model = await BuildViewModelAsync(profile);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetLiveQuotes()
        {
            var profile = await ResolveProfileAsync();
            if (profile?.Giriş == null)
            {
                return Unauthorized(new { message = "Oturum bulunamadı." });
            }

            return Ok(await _stockPriceService.GetBist100PricesAsync(false));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Trade([FromBody] HisseTradeRequest request)
        {
            var profile = await ResolveProfileAsync();
            if (profile?.Giriş == null)
            {
                return Unauthorized(new { message = "Oturum bulunamadı." });
            }

            var result = await _tradingService.ExecuteAsync(
                profile.UserId,
                request,
                HttpContext.RequestAborted);

            return result.Success
                ? Ok(result.Payload)
                : StatusCode(result.StatusCode, result.Payload);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Preference([FromBody] HissePreferenceRequest request)
        {
            var profile = await ResolveProfileAsync();
            if (profile?.Giriş == null)
            {
                return Unauthorized(new { message = "Oturum bulunamadı." });
            }

            var symbol = NormalizeSymbol(request.Symbol ?? string.Empty);
            if (string.IsNullOrWhiteSpace(symbol) ||
                !Bist100Symbols.Symbols.Contains(symbol, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Hisse bulunamadı." });
            }

            if (!request.IsWatched.HasValue && !request.AlertPrice.HasValue && !request.ClearAlert)
            {
                return BadRequest(new { message = "Güncellenecek tercih bulunamadı." });
            }

            var preference = await _context.HisseTercihleri
                .FirstOrDefaultAsync(t => t.UserId == profile.UserId && t.Sembol == symbol);

            if (preference == null)
            {
                preference = new KullaniciHisseTercihi
                {
                    UserId = profile.UserId,
                    Sembol = symbol,
                    CreatedAt = DateTime.UtcNow
                };
                _context.HisseTercihleri.Add(preference);
            }

            if (request.IsWatched.HasValue)
            {
                preference.IsWatched = request.IsWatched.Value;
            }

            if (request.ClearAlert)
            {
                preference.AlertPrice = null;
            }
            else if (request.AlertPrice.HasValue)
            {
                if (request.AlertPrice.Value <= 0)
                {
                    return BadRequest(new { message = "Alarm fiyatı sıfırdan büyük olmalı." });
                }

                preference.AlertPrice = Math.Round(request.AlertPrice.Value, 2);
            }

            preference.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Hisse tercihi kaydedildi.",
                symbol,
                isWatched = preference.IsWatched,
                hasAlert = preference.AlertPrice.HasValue,
                alertPrice = preference.AlertPrice,
                alertText = preference.AlertPrice.HasValue ? FormatCurrency(preference.AlertPrice.Value, 2) : "Alarm yok"
            });
        }



        private async Task<HisselerViewModel> BuildViewModelAsync(KullaniciBilgileri profile)
        {
            var cashBalance = await GetCashBalanceAsync(profile.UserId, profile.SimulationBalance);
            var stocks = await BuildStockCardsAsync(profile.UserId);
            var positions = stocks
                .Where(s => s.PositionQuantity > 0)
                .Select(s => new HissePositionViewModel
                {
                    Symbol = s.Symbol,
                    Name = s.Name,
                    Quantity = s.PositionQuantity,
                    AverageCost = s.AverageCost,
                    CurrentPrice = s.Price,
                    MarketValue = s.PositionMarketValue,
                    Cost = Math.Round(s.AverageCost * s.PositionQuantity, 2),
                    ProfitLoss = s.PositionProfitLoss,
                    ProfitLossPercent = s.PositionProfitLossPercent
                })
                .OrderByDescending(p => p.MarketValue)
                .ToList();

            var categories = stocks
                .GroupBy(s => new { s.CategoryKey, s.CategoryName })
                .OrderBy(g => CategoryOrder(g.Key.CategoryKey))
                .Select(g => new HisseCategoryViewModel
                {
                    Key = g.Key.CategoryKey,
                    Name = g.Key.CategoryName,
                    Count = g.Count()
                })
                .ToList();

            var recentTrades = await _context.IslemGecmisleri
                .AsNoTracking()
                .Where(i => i.UserId == profile.UserId)
                .OrderByDescending(i => i.Tarih)
                .Take(8)
                .Select(i => new HisseTradeHistoryViewModel
                {
                    Symbol = i.Sembol,
                    Side = i.IslemTipi,
                    Quantity = i.Miktar,
                    Price = i.Fiyat,
                    Total = i.ToplamTutar,
                    Date = i.Tarih
                })
                .ToListAsync();

            var tradeCount = await _context.IslemGecmisleri
                .AsNoTracking()
                .CountAsync(i => i.UserId == profile.UserId);

            var lastUpdated = DateTime.UtcNow;
            var marketStatus = GetMarketStatus(DateTime.UtcNow);

            return new HisselerViewModel
            {
                FullName = profile.FullName,
                ProfileImageUrl = profile.ProfileImageUrl,
                SimulationBalance = cashBalance,
                PortfolioMarketValue = positions.Sum(p => p.MarketValue),
                PortfolioCost = positions.Sum(p => p.Cost),
                TotalTradesCount = tradeCount,
                IsMarketOpen = marketStatus.IsOpen,
                MarketStatusText = marketStatus.DisplayText,
                LastUpdated = lastUpdated,
                LiveQuoteCount = stocks.Count(s => s.HasLivePrice),
                TotalQuoteCount = stocks.Count,
                Categories = categories,
                Stocks = stocks,
                Positions = positions,
                RecentTrades = recentTrades
            };
        }

        private async Task<decimal> GetCashBalanceAsync(Guid userId, decimal fallbackBalance)
        {
            return await _context.KullaniciCuzdanlar
                .AsNoTracking()
                .Where(c => c.KullaniciId == userId)
                .Select(c => (decimal?)c.CashBalance)
                .FirstOrDefaultAsync() ?? fallbackBalance;
        }

        private async Task<List<HisseCardViewModel>> BuildStockCardsAsync(Guid userId)
        {
            var activeStocks = await _context.BistStocks
                .AsNoTracking()
                .Where(stock => stock.IsActive)
                .ToListAsync();

            if (activeStocks.Count == 0)
            {
                activeStocks = Bist100Symbols.Symbols
                    .Select(symbol => new BistStock
                    {
                        Symbol = symbol,
                        CompanyName = symbol,
                        SectorKey = "diger",
                        SectorName = "BIST100",
                        IsBist30 = false,
                        IsActive = true
                    })
                    .ToList();
            }

            var positionRows = await _context.Portfoyler
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();

            var positions = positionRows
                .GroupBy(p => NormalizeSymbol(p.Sembol))
                .ToDictionary(g => g.Key, g => g.First());

            var preferenceRows = await _context.HisseTercihleri
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .ToListAsync();

            var preferences = preferenceRows
                .GroupBy(t => NormalizeSymbol(t.Sembol))
                .ToDictionary(g => g.Key, g => g.First());

            return activeStocks
                .Select(stock =>
                {
                    var symbol = NormalizeSymbol(stock.Symbol);
                    positions.TryGetValue(symbol, out var position);
                    preferences.TryGetValue(symbol, out var preference);

                    return new HisseCardViewModel
                    {
                        Symbol = symbol,
                        Name = stock.CompanyName,
                        CategoryKey = stock.SectorKey,
                        CategoryName = stock.SectorName,
                        Price = 0m,
                        ChangePercent = 0m,
                        ChangeAmount = 0m,
                        SparklinePoints = string.Empty,
                        PositionQuantity = position?.Miktar ?? 0,
                        AverageCost = position?.OrtalamaMaliyet ?? 0,
                        IsBist30 = stock.IsBist30,
                        IsWatched = preference?.IsWatched ?? false,
                        HasAlert = preference?.AlertPrice.HasValue ?? false,
                        AlertPrice = preference?.AlertPrice,
                        HasLivePrice = false,
                        PriceUpdatedAt = null
                    };
                })
                .OrderBy(s => CategoryOrder(s.CategoryKey))
                .ThenBy(s => s.Symbol)
                .ToList();
        }

        private async Task<KullaniciBilgileri?> ResolveProfileAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                return await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.UserId == parsedUserId);
            }

            var email = User.Identity?.Name;
            if (!string.IsNullOrEmpty(email))
            {
                return await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());
            }

            return null;
        }

        private static string NormalizeSymbol(string value)
        {
            return value.Trim().ToUpperInvariant().Replace(".IS", string.Empty);
        }

        private static string FormatCurrency(decimal value, int decimalDigits)
        {
            return value.ToString($"N{decimalDigits}", TrCulture) + " TL";
        }

        private static MarketStatus GetMarketStatus(DateTime utcNow)
        {
            var trTime = utcNow.AddHours(3);
            var isWeekend = trTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            if (isWeekend)
            {
                return new MarketStatus(
                    false,
                    "Piyasa kapalı - hafta sonu emirleri geçersiz",
                    "Hafta sonu alınan emirler geçersizdir. Emirler hafta içi 10:00-18:00 arasında simülasyona işlenir.");
            }

            if (trTime.TimeOfDay < MarketOpenTime)
            {
                return new MarketStatus(
                    false,
                    "Piyasa açılışı bekleniyor - 10:00",
                    "Piyasa henüz açılmadı. Emirler hafta içi 10:00-18:00 arasında simülasyona işlenir.");
            }

            if (trTime.TimeOfDay >= MarketCloseTime)
            {
                return new MarketStatus(
                    false,
                    "Piyasa kapalı - kapanış 18:00",
                    "Piyasa kapandı. Emirler hafta içi 10:00-18:00 arasında simülasyona işlenir.");
            }

            return new MarketStatus(
                true,
                "Piyasa açık - emirler geçerli",
                string.Empty);
        }

        private static int CategoryOrder(string key)
        {
            return key switch
            {
                "bankacilik" => 0,
                "holding" => 1,
                "sanayi" => 2,
                "otomotiv" => 3,
                "havacilik" => 4,
                "perakende" => 5,
                "teknoloji" => 6,
                "enerji" => 7,
                "gayrimenkul" => 8,
                "gida" => 9,
                "saglik" => 10,
                "cimento" => 11,
                "spor" => 12,
                _ => 99
            };
        }

        private sealed record MarketStatus(bool IsOpen, string DisplayText, string RejectMessage);
    }
}
