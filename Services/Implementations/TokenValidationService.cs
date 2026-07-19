using Fapanese.Data;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Fapanese.Services.Implementations
{
    public class TokenValidationService : ITokenValidationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public TokenValidationService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<JwtSecurityToken> VerifyTokenAsync(string token, bool isRefresh = false)
        {
            var signerKey = _config["Jwt:SignerKey"]
                ?? throw new InvalidOperationException("JWT signer key not configured");
            var refreshDuration = int.Parse(_config["Jwt:RefreshableDuration"] ?? "36000");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signerKey));
            var handler = new JwtSecurityTokenHandler();
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "ktnl.com",
                ValidateAudience = false,
                ValidateLifetime = !isRefresh,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.Zero
            };

            handler.ValidateToken(token, validationParams, out var validatedToken);
            var jwt = (JwtSecurityToken)validatedToken;

            if (isRefresh)
            {
                var tokenUse = jwt.Claims.FirstOrDefault(c => c.Type == "token_use")?.Value;
                if (string.Equals(tokenUse, "refresh", StringComparison.OrdinalIgnoreCase))
                {
                    if (jwt.ValidTo < DateTime.UtcNow)
                        throw new SecurityTokenExpiredException("Refresh token da het han");
                }
                else if (jwt.ValidTo.AddSeconds(refreshDuration) < DateTime.UtcNow)
                {
                    throw new SecurityTokenExpiredException("Token da het han refresh");
                }
            }

            if (await IsTokenBlacklistedAsync(jwt.Id))
                throw new SecurityTokenException("Token da bi vo hieu hoa");

            return jwt;
        }

        public async Task<bool> IsTokenBlacklistedAsync(string jti)
        {
            return await _context.InvalidatedTokens.AnyAsync(t => t.Id == jti);
        }
    }
}
