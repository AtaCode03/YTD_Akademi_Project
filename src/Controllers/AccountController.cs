using System.Security.Cryptography;
using System.Text;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;

namespace YTDAkademi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;

        public AccountController(ApplicationDbContext context, IMemoryCache cache, IEmailService emailService, IJwtService jwtService)
        {
            _context = context;
            _cache = cache;
            _emailService = emailService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // 1. Is email already in PERMANENT DB?
            if (await _context.Kullanicilar.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Bu e-posta adresi zaten kullanımda." });
            }

            if (request.Password != request.PasswordConfirm)
            {
                return BadRequest(new { message = "Şifreler birbiriyle uyuşmuyor." });
            }

            if (!IsPasswordValid(request.Password))
            {
                return BadRequest(new { message = "Şifre kriterleri karşılanmıyor: En az 8 karakter, büyük harf, küçük harf ve 1 sembol içermelidir." });
            }

            string salt = Guid.NewGuid().ToString();
            string hash = ComputeHash(request.Password, salt);
            string otp = new Random().Next(100000, 999999).ToString();

            // 2. DO NOT SAVE TO DB YET. Save to Memory Cache for 30 minutes.
            var tempUser = new PendingUser
            {
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Otp = otp,
                Expiry = DateTime.UtcNow.AddMinutes(30)
            };

            _cache.Set($"pending_{request.Email}", tempUser, TimeSpan.FromMinutes(30));

            // 3. Send email asynchronously
            try
            {
                await _emailService.SendOtpEmailAsync(request.Email, otp);
            }
            catch (Exception ex)
            {
                // In production, log the exception
                return StatusCode(500, new { message = "E-posta gönderilirken bir hata oluştu: " + ex.Message });
            }

            return Ok(new { message = "Kayıt başarılı. Lütfen e-postanıza gelen kodu girin.", email = request.Email });
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyRequest request)
        {
            // 1. Get from Cache
            if (!_cache.TryGetValue($"pending_{request.Email}", out PendingUser? tempUser) || tempUser == null)
            {
                return BadRequest(new { message = "Doğrulama süresi dolmuş veya kayıt bulunamadı. Lütfen tekrar kayıt olun." });
            }

            if (tempUser.Otp != request.Code)
                return BadRequest(new { message = "Girdiğiniz kod hatalı." });

            // 2. NOW SAVE TO DB PERMANENTLY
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
            await _context.SaveChangesAsync();

            // 3. Clear cache
            _cache.Remove($"pending_{request.Email}");

            return Ok(new { message = "E-posta başarıyla doğrulandı! Hoş geldiniz." });
        }

        [HttpPost("resend-code")]
        public async Task<IActionResult> ResendCode([FromBody] ResendRequest request)
        {
            if (!_cache.TryGetValue($"pending_{request.Email}", out PendingUser? tempUser) || tempUser == null)
            {
                return BadRequest(new { message = "Kayıt bulunamadı. Lütfen tekrar kayıt olun." });
            }

            string otp = new Random().Next(100000, 999999).ToString();
            tempUser.Otp = otp;
            tempUser.Expiry = DateTime.UtcNow.AddMinutes(30);
            _cache.Set($"pending_{request.Email}", tempUser, TimeSpan.FromMinutes(30));

            try
            {
                await _emailService.SendOtpEmailAsync(request.Email, otp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "E-posta gönderilirken bir hata oluştu: " + ex.Message });
            }

            return Ok(new { message = "Yeni kod gönderildi.", email = request.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (user == null)
            {
                return Unauthorized(new { message = "Hatalı e-posta veya şifre." });
            }

            string hash = ComputeHash(request.Password, user.PasswordSalt);
            if (hash != user.PasswordHash)
            {
                return Unauthorized(new { message = "Hatalı e-posta veya şifre." });
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Create Cookie Session
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email), // MUST STAY AS EMAIL
                new Claim("FullName", user.Bilgileri?.FullName ?? user.Email),
                new Claim(ClaimTypes.Role, "User")
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var authProperties = new AuthenticationProperties 
            { 
                IsPersistent = request.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity), authProperties);

            return Ok(new { 
                message = "Giriş başarılı.", 
                email = user.Email, 
                redirectUrl = Url.Action("Index", "Dashboard") 
            });
        }

        // Refresh Token SİLİNDİ

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            // Cookie session'ı temizle
            await HttpContext.SignOutAsync("Cookies");
            return Ok(new { message = "Çıkış başarılı." });
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync("Cookies");
            if (!result.Succeeded) return RedirectToAction("Login", "Home");

            var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value?.ToLower();
            var externalId = result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(externalId)) return RedirectToAction("Login", "Home");

            var fullName = result.Principal.FindFirst(ClaimTypes.Name)?.Value ?? "Google Kullanıcısı";

            // Identify user by ExternalId (best practice) or fallback to Email
            var user = await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.ExternalId == externalId || u.Email.ToLower() == email);

            if (user == null)
            {
                // NEW USER REGISTRATION (Google Only)
                user = new KullaniciGiris
                {
                    Email = email,
                    PasswordHash = "GOOGLE_AUTH",
                    PasswordSalt = "GOOGLE_AUTH",
                    AuthProvider = "Google",
                    ExternalId = externalId,
                    IsEmailVerified = true,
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
            }
            else if (string.IsNullOrEmpty(user.ExternalId))
            {
                // ACCOUNT LINKING: Existing user found by email, link their Google ID
                user.ExternalId = externalId;
                user.AuthProvider = "Google"; // Keep track they can login with Google
            }

            await _context.SaveChangesAsync();
            // 4. Create Local Cookie Session (Ensures Dashboard recognizes user)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email), // MUST STAY AS EMAIL
                new Claim("FullName", user.Bilgileri?.FullName ?? fullName),
                new Claim(ClaimTypes.Role, "User")
            };

            var localIdentity = new ClaimsIdentity(claims, "Cookies");
            var authProps = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(localIdentity), authProps);

            // Redirect to the new Dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        // Get Token SİLİNDİ

        [HttpGet("profile")]
        [Authorize(AuthenticationSchemes = "Bearer")]
        public async Task<IActionResult> GetProfile()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var profile = await _context.Profiller
                .Include(p => p.Giriş)
                .FirstOrDefaultAsync(p => p.Giriş != null && p.Giriş.Email.ToLower() == email.ToLower());

            if (profile == null) return NotFound();

            return Ok(new 
            { 
                fullName = profile.FullName, 
                simulationBalance = profile.SimulationBalance,
                email = profile.Giriş?.Email ?? email
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var email = request.Email.ToLower();
            var user = await _context.Kullanicilar.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            if (user == null)
            {
                return Ok(new { message = "Eğer e-posta adresi kayıtlıysa, bir sıfırlama kodu gönderilecektir." });
            }

            string otp = new Random().Next(100000, 999999).ToString();
            
            // Store reset info in cache
            _cache.Set($"reset_{email}", otp, TimeSpan.FromMinutes(10));

            try
            {
                await _emailService.SendOtpEmailAsync(email, otp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "E-posta gönderilirken hata oluştu: " + ex.Message });
            }

            return Ok(new { message = "Sıfırlama kodu gönderildi." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var email = request.Email.ToLower();
            if (!_cache.TryGetValue($"reset_{email}", out string? cachedOtp) || cachedOtp != request.Code)
            {
                return BadRequest(new { message = "Geçersiz veya süresi dolmuş kod." });
            }

            if (request.NewPassword != request.PasswordConfirm)
            {
                return BadRequest(new { message = "Şifreler birbiriyle uyuşmuyor." });
            }

            if (!IsPasswordValid(request.NewPassword))
            {
                return BadRequest(new { message = "Şifre kriterleri karşılanmıyor: En az 8 karakter, büyük harf, küçük harf ve bir sembol içermelidir." });
            }

            var user = await _context.Kullanicilar.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            if (user == null) return BadRequest(new { message = "Kullanıcı bulunamadı." });

            string salt = Guid.NewGuid().ToString();
            string hash = ComputeHash(request.NewPassword, salt);

            user.PasswordHash = hash;
            user.PasswordSalt = salt;

            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"reset_{email}");

            return Ok(new { message = "Şifreniz başarıyla güncellendi." });
        }

        // Log SİLİNDİ

        private string ComputeHash(string password, string salt)
        {
            using var sha256 = SHA256.Create();
            var saltedPassword = password + salt;
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
            return Convert.ToBase64String(bytes);
        }

        private bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));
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

    public class VerifyRequest { public string Email { get; set; } = ""; public string Code { get; set; } = ""; }
    public class ResendRequest { public string Email { get; set; } = ""; }
    
    public class RegisterRequest { public string FullName { get; set; } = ""; public string Email { get; set; } = ""; public string Password { get; set; } = ""; public string PasswordConfirm { get; set; } = ""; }
    public class LoginRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; public bool RememberMe { get; set; } }
    public class RefreshTokenRequest { public string RefreshToken { get; set; } = ""; }
    public class ForgotPasswordRequest { public string Email { get; set; } = ""; }
    public class ResetPasswordRequest { public string Email { get; set; } = ""; public string Code { get; set; } = ""; public string NewPassword { get; set; } = ""; public string PasswordConfirm { get; set; } = ""; }
}
