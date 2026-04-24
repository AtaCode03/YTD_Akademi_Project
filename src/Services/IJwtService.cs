using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(KullaniciGiris user);
        string GenerateRefreshToken();
    }
}
