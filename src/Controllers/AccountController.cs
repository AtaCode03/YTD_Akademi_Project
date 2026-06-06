using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers
{
    [Authorize(AuthenticationSchemes = "Cookies,Bearer")]
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IPasswordHasher<KullaniciGiris> _passwordHasher;
        private readonly GoogleOAuthSettings _googleOAuthSettings;
        private readonly ILogger<AccountController> _logger;

        private const string IdentityPasswordSaltMarker = "IDENTITY_V3";
        private const string GooglePasswordMarker = "GOOGLE_AUTH";

        public AccountController(
            ApplicationDbContext context,
            IMemoryCache cache,
            IEmailService emailService,
            IRefreshTokenService refreshTokenService,
            IPasswordHasher<KullaniciGiris> passwordHasher,
            GoogleOAuthSettings googleOAuthSettings,
            ILogger<AccountController> logger)
        {
            _context = context;
            _cache = cache;
            _emailService = emailService;
            _refreshTokenService = refreshTokenService;
            _passwordHasher = passwordHasher;
            _googleOAuthSettings = googleOAuthSettings;
            _logger = logger;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);

            if (await _context.Kullanicilar.AnyAsync(u => u.Email == normalizedEmail))
            {
                return BadRequest(new { message = "Bu e-posta adresi zaten kullanimda." });
            }

            if (request.Password != request.PasswordConfirm)
            {
                return BadRequest(new { message = "Sifreler birbiriyle uyusmuyor." });
            }

            if (!IsPasswordValid(request.Password))
            {
                return BadRequest(new { message = "Sifre kriterleri karsilanmiyor: En az 8 karakter, buyuk harf, kucuk harf, rakam ve 1 sembol icermelidir." });
            }

            var pendingAuthUser = new KullaniciGiris
            {
                Email = normalizedEmail,
                AuthProvider = "Local"
            };

            var tempUser = new PendingUser
            {
                Email = normalizedEmail,
                FullName = request.FullName,
                PasswordHash = _passwordHasher.HashPassword(pendingAuthUser, request.Password),
                PasswordSalt = IdentityPasswordSaltMarker,
                Otp = GenerateOtp(),
                Expiry = DateTime.UtcNow.AddMinutes(30)
            };

            _cache.Set(GetPendingUserCacheKey(normalizedEmail), tempUser, TimeSpan.FromMinutes(30));

            try
            {
                await _emailService.SendOtpEmailAsync(normalizedEmail, tempUser.Otp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "E-posta gonderilirken bir hata olustu: " + ex.Message });
            }

            return Ok(new
            {
                message = "Kayit basarili. Lutfen e-postaniza gelen kodu girin.",
                email = normalizedEmail
            });
        }

        [HttpPost("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);

            if (!_cache.TryGetValue(GetPendingUserCacheKey(normalizedEmail), out PendingUser? tempUser) || tempUser == null)
            {
                return BadRequest(new { message = "Dogrulama suresi dolmus veya kayit bulunamadi. Lutfen tekrar kayit olun." });
            }

            if (tempUser.Otp != request.Code)
            {
                return BadRequest(new { message = "Girdiginiz kod hatali." });
            }

            if (await _context.Kullanicilar.AnyAsync(u => u.Email == normalizedEmail))
            {
                _cache.Remove(GetPendingUserCacheKey(normalizedEmail));
                return BadRequest(new { message = "Bu e-posta adresi zaten kullanimda." });
            }

            var user = new KullaniciGiris
            {
                Email = tempUser.Email,
                PasswordHash = tempUser.PasswordHash,
                PasswordSalt = tempUser.PasswordSalt,
                IsEmailVerified = true,
                AuthProvider = "Local",
                CreatedAt = DateTime.UtcNow,
                KvkkAcceptedVersion = "1.1V",
                DisclaimerAcceptedVersion = "1.1V"
            };

            var profile = new KullaniciBilgileri
            {
                FullName = tempUser.FullName,
                SimulationBalance = 100000,
                Giriş = user
            };

            _context.Kullanicilar.Add(user);
            _context.Profiller.Add(profile);
            _context.KullaniciCuzdanlar.Add(new KullaniciCuzdan
            {
                KullaniciId = user.Id,
                CashBalance = profile.SimulationBalance
            });
            await _context.SaveChangesAsync();

            _cache.Remove(GetPendingUserCacheKey(normalizedEmail));

            return Ok(new { message = "E-posta basariyla dogrulandi! Hos geldiniz." });
        }

        [HttpPost("resend-code")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendCode([FromBody] ResendRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);

            if (!_cache.TryGetValue(GetPendingUserCacheKey(normalizedEmail), out PendingUser? tempUser) || tempUser == null)
            {
                return BadRequest(new { message = "Kayit bulunamadi. Lutfen tekrar kayit olun." });
            }

            tempUser.Otp = GenerateOtp();
            tempUser.Expiry = DateTime.UtcNow.AddMinutes(30);
            _cache.Set(GetPendingUserCacheKey(normalizedEmail), tempUser, TimeSpan.FromMinutes(30));

            try
            {
                await _emailService.SendOtpEmailAsync(normalizedEmail, tempUser.Otp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "E-posta gonderilirken bir hata olustu: " + ex.Message });
            }

            return Ok(new { message = "Yeni kod gonderildi.", email = normalizedEmail });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);

            var user = await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user == null)
            {
                return Unauthorized(new { message = "Hatali e-posta veya sifre." });
            }

            if (string.Equals(user.PasswordHash, GooglePasswordMarker, StringComparison.Ordinal))
            {
                return Unauthorized(new { message = "Bu hesap icin Google ile giris yapmaniz gerekiyor." });
            }

            if (!VerifyPassword(user, request.Password, out var shouldUpgradeHash))
            {
                return Unauthorized(new { message = "Hatali e-posta veya sifre." });
            }

            if (shouldUpgradeHash)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                user.PasswordSalt = IdentityPasswordSaltMarker;
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim("FullName", user.Bilgileri?.FullName ?? user.Email),
                new Claim(ClaimTypes.Role, "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = request.RememberMe
            };

            if (request.RememberMe)
            {
                authProperties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                authProperties);

            var tokens = await _refreshTokenService.IssueAsync(user, GetClientIpAddress());

            return Ok(new
            {
                message = "Giris basarili.",
                email = user.Email,
                redirectUrl = Url.Action("Index", "Dashboard"),
                accessToken = tokens.AccessToken,
                refreshToken = tokens.RefreshToken
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                await _refreshTokenService.RevokeAllActiveAsync(user.Id, GetClientIpAddress());
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Cikis basarili." });
        }

        [HttpGet("get-token-from-session")]
        [Authorize]
        public async Task<IActionResult> GetTokenFromSession()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            var tokens = await _refreshTokenService.IssueAsync(user, GetClientIpAddress());
            return Ok(new { accessToken = tokens.AccessToken, refreshToken = tokens.RefreshToken });
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Unauthorized(new { message = "Gecersiz refresh token." });
            }

            var result = await _refreshTokenService.RotateAsync(request.RefreshToken, GetClientIpAddress());
            if (result.ReuseDetected)
            {
                return Unauthorized(new { message = "Refresh token tekrar kullanimi tespit edildi. Tum oturumlar guvenlik nedeniyle kapatildi." });
            }

            if (result.Expired)
            {
                return Unauthorized(new { message = "Refresh token suresi dolmus." });
            }

            if (!result.Succeeded || result.Tokens == null)
            {
                return Unauthorized(new { message = "Gecersiz refresh token." });
            }

            return Ok(new { accessToken = result.Tokens.AccessToken, refreshToken = result.Tokens.RefreshToken });
        }

        [HttpGet("google-login")]
        [AllowAnonymous]
        public IActionResult GoogleLogin([FromQuery] string? returnUrl = null, [FromQuery] string? responseMode = null)
        {
            if (!_googleOAuthSettings.IsConfigured)
            {
                _logger.LogWarning(
                    "Google login requested but OAuth credentials are not configured. ClientIdSource: {ClientIdSource}, ClientSecretSource: {ClientSecretSource}",
                    _googleOAuthSettings.ClientIdSource,
                    _googleOAuthSettings.ClientSecretSource);

                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    message = "Google girisi henuz yapilandirilmadi.",
                    detail = "Google OAuth ClientId ve ClientSecret degerleri appsettings, user-secrets veya environment variable uzerinden okunamiyor.",
                    acceptedKeys = new[]
                    {
                        "Google:ClientId / Google:ClientSecret",
                        "Authentication:Google:ClientId / Authentication:Google:ClientSecret",
                        "GOOGLE_CLIENT_ID / GOOGLE_CLIENT_SECRET",
                        "GOOGLE_OAUTH_CLIENT_ID / GOOGLE_OAUTH_CLIENT_SECRET"
                    },
                    googleAuthorizedRedirectUri = $"{Request.Scheme}://{Request.Host}{_googleOAuthSettings.RemoteCallbackPath}"
                });
            }

            var safeReturnUrl = GetSafeReturnUrl(returnUrl);
            var callbackUrl = Url.Action(
                nameof(GoogleCallback),
                "Account",
                new
                {
                    returnUrl = safeReturnUrl,
                    responseMode = IsJsonResponseMode(responseMode) ? "json" : null
                });

            if (string.IsNullOrWhiteSpace(callbackUrl))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Google callback URL olusturulamadi." });
            }

            var properties = new AuthenticationProperties
            {
                RedirectUri = callbackUrl
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-callback")]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleCallback([FromQuery] string? returnUrl = null, [FromQuery] string? responseMode = null)
        {
            var result = await HttpContext.AuthenticateAsync(AuthSchemes.GoogleExternal);
            if (!result.Succeeded || result.Principal == null)
            {
                await HttpContext.SignOutAsync(AuthSchemes.GoogleExternal);
                return Unauthorized(new { message = "Google girisi dogrulanamadi." });
            }

            var email = result.Principal.FindFirstValue(ClaimTypes.Email);
            var externalId = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(externalId))
            {
                await HttpContext.SignOutAsync(AuthSchemes.GoogleExternal);
                return Unauthorized(new { message = "Google hesabi gerekli e-posta veya kullanici kimligi bilgisini dondurmedi." });
            }

            var normalizedEmail = NormalizeEmail(email);
            var profileImageUrl = result.Principal.FindFirstValue("urn:google:picture");
            var safeReturnUrl = GetSafeReturnUrl(returnUrl);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var fullName = result.Principal.FindFirst(ClaimTypes.Name)?.Value ?? "Google Kullanıcısı";

            var user = await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.ExternalId == externalId || u.Email == normalizedEmail);

            if (user != null &&
                !string.IsNullOrWhiteSpace(user.ExternalId) &&
                !string.Equals(user.ExternalId, externalId, StringComparison.Ordinal))
            {
                await HttpContext.SignOutAsync(AuthSchemes.GoogleExternal);
                return Conflict(new { message = "Bu e-posta adresi farkli bir Google hesabi ile eslesmis gorunuyor." });
            }

            if (user == null)
            {
                user = new KullaniciGiris
                {
                    Email = normalizedEmail,
                    PasswordHash = GooglePasswordMarker,
                    PasswordSalt = GooglePasswordMarker,
                    AuthProvider = "Google",
                    ExternalId = externalId,
                    IsEmailVerified = true
                };

                var profile = new KullaniciBilgileri
                {
                    UserId = user.Id,
                    FullName = fullName,
                    SimulationBalance = 100000,
                    Giriş = user
                };

                _context.Kullanicilar.Add(user);
                _context.Profiller.Add(profile);
                _context.KullaniciCuzdanlar.Add(new KullaniciCuzdan
                {
                    KullaniciId = user.Id,
                    CashBalance = profile.SimulationBalance
                });
                user.Bilgileri = profile;
            }
            else if (string.IsNullOrEmpty(user.ExternalId))
            {
                user.ExternalId = externalId;
                user.AuthProvider = "Google";
            }

            if (user.Bilgileri == null)
            {
                var profile = new KullaniciBilgileri
                {
                    UserId = user.Id,
                    FullName = fullName,
                    SimulationBalance = 100000,
                    ProfileImageUrl = profileImageUrl
                };

                _context.Profiller.Add(profile);
                user.Bilgileri = profile;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(user.Bilgileri.FullName))
                {
                    user.Bilgileri.FullName = fullName;
                }

                if (!string.IsNullOrWhiteSpace(profileImageUrl))
                {
                    user.Bilgileri.ProfileImageUrl = profileImageUrl;
                }
            }

            user.IsEmailVerified = true;
            user.LastLoginAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim("FullName", user.Bilgileri?.FullName ?? fullName),
                new Claim(ClaimTypes.Role, "User")
            };

            var localIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProps = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(localIdentity),
                authProps);

            await HttpContext.SignOutAsync(AuthSchemes.GoogleExternal);

            var tokens = await _refreshTokenService.IssueAsync(user, GetClientIpAddress());
            await transaction.CommitAsync();

            var response = new
            {
                message = "Google girisi basarili.",
                email = user.Email,
                fullName = user.Bilgileri?.FullName ?? fullName,
                redirectUrl = safeReturnUrl,
                accessToken = tokens.AccessToken,
                refreshToken = tokens.RefreshToken
            };

            if (WantsJsonResponse(responseMode))
            {
                return Ok(response);
            }

            return Redirect(safeReturnUrl);
        }

        [HttpGet("profile")]
        [Authorize(AuthenticationSchemes = "Cookies,Bearer")]
        public async Task<IActionResult> GetProfile()
        {
            KullaniciBilgileri? profile = null;
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrWhiteSpace(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
            {
                profile = await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.UserId == userId);
            }

            if (profile == null)
            {
                var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Unauthorized();
                }

                profile = await _context.Profiller
                    .Include(p => p.Giriş)
                    .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email == NormalizeEmail(email));
            }

            if (profile == null)
            {
                return NotFound();
            }

            var cashBalance = await _context.KullaniciCuzdanlar
                .AsNoTracking()
                .Where(c => c.KullaniciId == profile.UserId)
                .Select(c => (decimal?)c.CashBalance)
                .FirstOrDefaultAsync() ?? profile.SimulationBalance;

            return Ok(new
            {
                fullName = profile.FullName,
                simulationBalance = cashBalance,
                cashBalance,
                email = profile.Giriş?.Email
            });
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);
            var user = await _context.Kullanicilar.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user == null)
            {
                return Ok(new { message = "Eger e-posta adresi kayitliysa, bir sifirlama kodu gonderilecektir." });
            }

            var otp = GenerateOtp();
            _cache.Set(GetResetOtpCacheKey(normalizedEmail), otp, TimeSpan.FromMinutes(10));

            try
            {
                await _emailService.SendOtpEmailAsync(normalizedEmail, otp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "E-posta gonderilirken hata olustu: " + ex.Message });
            }

            return Ok(new { message = "Sifirlama kodu gonderildi." });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var normalizedEmail = NormalizeEmail(request.Email);

            if (!_cache.TryGetValue(GetResetOtpCacheKey(normalizedEmail), out string? cachedOtp) || cachedOtp != request.Code)
            {
                return BadRequest(new { message = "Gecersiz veya suresi dolmus kod." });
            }

            if (request.NewPassword != request.PasswordConfirm)
            {
                return BadRequest(new { message = "Sifreler birbiriyle uyusmuyor." });
            }

            if (!IsPasswordValid(request.NewPassword))
            {
                return BadRequest(new { message = "Sifre kriterleri karsilanmiyor: En az 8 karakter, buyuk harf, kucuk harf, rakam ve bir sembol icermelidir." });
            }

            var user = await _context.Kullanicilar.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
            if (user == null)
            {
                return BadRequest(new { message = "Kullanici bulunamadi." });
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
            user.PasswordSalt = IdentityPasswordSaltMarker;

            await _context.SaveChangesAsync();
            _cache.Remove(GetResetOtpCacheKey(normalizedEmail));

            return Ok(new { message = "Sifreniz basariyla guncellendi." });
        }

        private bool VerifyPassword(KullaniciGiris user, string password, out bool shouldUpgradeHash)
        {
            shouldUpgradeHash = false;

            if (string.Equals(user.PasswordSalt, IdentityPasswordSaltMarker, StringComparison.Ordinal))
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
                shouldUpgradeHash = result == PasswordVerificationResult.SuccessRehashNeeded;
                return result != PasswordVerificationResult.Failed;
            }

            if (!VerifyLegacyPassword(password, user.PasswordSalt, user.PasswordHash))
            {
                return false;
            }

            shouldUpgradeHash = true;
            return true;
        }

        private static bool VerifyLegacyPassword(string password, string salt, string storedHash)
        {
            try
            {
                var computedHash = SHA256.HashData(Encoding.UTF8.GetBytes(password + salt));
                var storedHashBytes = Convert.FromBase64String(storedHash);
                return CryptographicOperations.FixedTimeEquals(computedHash, storedHashBytes);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString(CultureInfo.InvariantCulture);
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static string GetPendingUserCacheKey(string email)
        {
            return $"pending_{email}";
        }

        private static string GetResetOtpCacheKey(string email)
        {
            return $"reset_{email}";
        }

        private async Task<KullaniciGiris?> GetCurrentUserAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
            {
                return await _context.Kullanicilar
                    .Include(u => u.Bilgileri)
                    .FirstOrDefaultAsync(u => u.Id == userId);
            }

            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.Email == NormalizeEmail(email));
        }

        private static string BuildGoogleFullName(ClaimsPrincipal principal)
        {
            var name = principal.FindFirstValue(ClaimTypes.Name);
            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            var givenName = principal.FindFirstValue(ClaimTypes.GivenName);
            var surname = principal.FindFirstValue(ClaimTypes.Surname);
            var combinedName = $"{givenName} {surname}".Trim();

            return string.IsNullOrWhiteSpace(combinedName)
                ? "Google Kullanicisi"
                : combinedName;
        }

        private static bool IsJsonResponseMode(string? responseMode)
        {
            return string.Equals(responseMode, "json", StringComparison.OrdinalIgnoreCase);
        }

        private bool WantsJsonResponse(string? responseMode)
        {
            if (IsJsonResponseMode(responseMode))
            {
                return true;
            }

            return Request.Headers.Accept.Any(value =>
                value?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true);
        }

        private string GetSafeReturnUrl(string? returnUrl)
        {
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : Url.Action("Index", "Dashboard") ?? "/Dashboard";
        }

        private string? GetClientIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        private bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                return false;
            }

            var hasUpper = password.Any(char.IsUpper);
            var hasLower = password.Any(char.IsLower);
            var hasDigit = password.Any(char.IsDigit);
            var hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));
            return hasUpper && hasLower && hasDigit && hasSymbol;
        }
    }

    public class PendingUser
    {
        public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
        public string Otp { get; set; } = "";
        public DateTime Expiry { get; set; }
    }

    public class VerifyRequest
    {
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
    }

    public class ResendRequest
    {
        public string Email { get; set; } = "";
    }

    public class RegisterRequest
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string PasswordConfirm { get; set; } = "";
    }

    public class LoginRequest
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = "";
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = "";
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
        public string NewPassword { get; set; } = "";
        public string PasswordConfirm { get; set; } = "";
    }

}
