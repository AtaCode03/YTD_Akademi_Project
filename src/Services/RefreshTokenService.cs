using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IRefreshTokenService
    {
        Task<AuthTokenPair> IssueAsync(KullaniciGiris user, string? ipAddress);
        Task<RefreshTokenRotationResult> RotateAsync(string refreshToken, string? ipAddress);
        Task RevokeAllActiveAsync(Guid userId, string? ipAddress);
    }

    public class RefreshTokenService : IRefreshTokenService
    {
        private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(30);

        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public RefreshTokenService(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<AuthTokenPair> IssueAsync(KullaniciGiris user, string? ipAddress)
        {
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();
            var refreshTokenHash = HashToken(refreshToken);

            _context.UserRefreshTokens.Add(new UserRefreshToken
            {
                UserId = user.Id,
                TokenHash = refreshTokenHash,
                ExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime),
                CreatedByIp = ipAddress
            });

            await _context.SaveChangesAsync();

            return new AuthTokenPair
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<RefreshTokenRotationResult> RotateAsync(string refreshToken, string? ipAddress)
        {
            var refreshTokenHash = HashToken(refreshToken);

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var existingToken = await _context.UserRefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == refreshTokenHash);

            if (existingToken == null)
            {
                return RefreshTokenRotationResult.Invalid();
            }

            if (existingToken.RevokedAt != null)
            {
                existingToken.ReuseDetectedAt ??= DateTime.UtcNow;
                await RevokeActiveTokensForUserAsync(existingToken.UserId, ipAddress);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RefreshTokenRotationResult.ReuseDetectedResult();
            }

            if (existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                existingToken.RevokedAt = DateTime.UtcNow;
                existingToken.RevokedByIp = ipAddress;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RefreshTokenRotationResult.ExpiredResult();
            }

            var user = existingToken.User ?? await _context.Kullanicilar
                .Include(u => u.Bilgileri)
                .FirstOrDefaultAsync(u => u.Id == existingToken.UserId);

            if (user == null)
            {
                existingToken.RevokedAt = DateTime.UtcNow;
                existingToken.RevokedByIp = ipAddress;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RefreshTokenRotationResult.Invalid();
            }

            var newRefreshToken = _jwtService.GenerateRefreshToken();
            var newRefreshTokenHash = HashToken(newRefreshToken);

            existingToken.RevokedAt = DateTime.UtcNow;
            existingToken.RevokedByIp = ipAddress;
            existingToken.ReplacedByTokenHash = newRefreshTokenHash;

            _context.UserRefreshTokens.Add(new UserRefreshToken
            {
                UserId = user.Id,
                TokenHash = newRefreshTokenHash,
                ExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime),
                CreatedByIp = ipAddress
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RefreshTokenRotationResult.Success(new AuthTokenPair
            {
                AccessToken = _jwtService.GenerateAccessToken(user),
                RefreshToken = newRefreshToken
            });
        }

        public async Task RevokeAllActiveAsync(Guid userId, string? ipAddress)
        {
            await RevokeActiveTokensForUserAsync(userId, ipAddress);
            await _context.SaveChangesAsync();
        }

        private async Task RevokeActiveTokensForUserAsync(Guid userId, string? ipAddress)
        {
            var activeTokens = await _context.UserRefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = ipAddress;
            }
        }

        private static string HashToken(string token)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash);
        }
    }

    public class AuthTokenPair
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class RefreshTokenRotationResult
    {
        public bool Succeeded { get; private init; }
        public bool ReuseDetected { get; private init; }
        public bool Expired { get; private init; }
        public AuthTokenPair? Tokens { get; private init; }

        public static RefreshTokenRotationResult Success(AuthTokenPair tokens)
        {
            return new RefreshTokenRotationResult { Succeeded = true, Tokens = tokens };
        }

        public static RefreshTokenRotationResult Invalid()
        {
            return new RefreshTokenRotationResult();
        }

        public static RefreshTokenRotationResult ExpiredResult()
        {
            return new RefreshTokenRotationResult { Expired = true };
        }

        public static RefreshTokenRotationResult ReuseDetectedResult()
        {
            return new RefreshTokenRotationResult { ReuseDetected = true };
        }
    }
}
