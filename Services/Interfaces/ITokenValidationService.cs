using System.IdentityModel.Tokens.Jwt;

namespace Fapanese.Services.Interfaces
{
    public interface ITokenValidationService
    {
        Task<JwtSecurityToken> VerifyTokenAsync(string token, bool isRefresh = false);
        Task<bool> IsTokenBlacklistedAsync(string jti);
    }
}
