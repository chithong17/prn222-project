using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Fapanese.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenValidationService _tokenValidationService;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IUserService _userService;

        public AuthenticationService(
            ApplicationDbContext context,
            IConfiguration config,
            ITokenValidationService tokenValidationService,
            ILogger<AuthenticationService> logger,
            IUserService userService)
        {
            _context = context;
            _config = config;
            _tokenValidationService = tokenValidationService;
            _logger = logger;
            _userService = userService;
        }

        public async Task<AuthenticationResponse> LoginAsync(AuthenticationRequest request)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(u => u.Email == request.Email)
                ?? throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng");

            if (user.Status == 0)
                throw new UnauthorizedAccessException("Tài khoản chưa xác thực email");
            //if (user.Status == 1)
            //    throw new UnauthorizedAccessException("Tài khoản chưa được kích hoạt");
            if (user.Status == 2)
                throw new UnauthorizedAccessException("Tài khoản đang chờ admin duyệt");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng");

            var validDuration = int.Parse(_config["Jwt:ValidDuration"] ?? "3600");
            var token = GenerateToken(user);
            var refreshToken = GenerateRefreshToken(user);
            var userResponse = await _userService.GetByEmailAsync(user.Email);

            return new AuthenticationResponse
            {
                Token = token,
                AccessToken = token,
                RefreshToken = refreshToken,
                ExpiresIn = validDuration,
                Authenticated = true,
                User = userResponse
            };
        }

        public async Task<AuthenticationResponse> RefreshTokenAsync(RefreshRequest request)
        {
            var incomingRefreshToken = !string.IsNullOrWhiteSpace(request.RefreshToken)
                ? request.RefreshToken
                : request.Token;
            var jwtToken = await _tokenValidationService.VerifyTokenAsync(incomingRefreshToken, isRefresh: true);
            var jti = jwtToken.Id;
            var expiry = jwtToken.ValidTo;

            // Vô hiệu hóa token cũ
            _context.InvalidatedTokens.Add(new InvalidatedToken
            {
                Id = jti,
                ExpiryTime = expiry
            });

            var email = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value
                ?? throw new UnauthorizedAccessException("Token không hợp lệ");

            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(u => u.Email == email)
                ?? throw new UnauthorizedAccessException("Người dùng không tồn tại");

            await _context.SaveChangesAsync();

            var userResponse = await _userService.GetByEmailAsync(user.Email);
            var accessToken = GenerateToken(user);
            var refreshToken = GenerateRefreshToken(user);
            var validDuration = int.Parse(_config["Jwt:ValidDuration"] ?? "3600");
            return new AuthenticationResponse
            {
                Token = accessToken,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresIn = validDuration,
                Authenticated = true,
                User = userResponse
            };
        }

        public async Task LogoutAsync(LogoutRequest request)
        {
            try
            {
                foreach (var token in new[] { request.Token, request.RefreshToken }.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct())
                {
                    var jwtToken = await _tokenValidationService.VerifyTokenAsync(token!, isRefresh: true);
                    _context.InvalidatedTokens.Add(new InvalidatedToken
                    {
                        Id = jwtToken.Id,
                        ExpiryTime = jwtToken.ValidTo
                    });
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogInformation("Logout: token already expired - {msg}", ex.Message);
            }
        }

        public async Task UpdatePasswordAsync(string email, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email)
                ?? throw new KeyNotFoundException("User not found");
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 10);
            await _context.SaveChangesAsync();
        }

        public string GenerateToken(Models.Entities.User user)
        {
            var signerKey = _config["Jwt:SignerKey"]
                ?? throw new InvalidOperationException("JWT signer key not configured");
            var validDuration = int.Parse(_config["Jwt:ValidDuration"] ?? "3600");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signerKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            // Build scope từ roles + permissions (tương tự buildScope() Java)
            var scopeParts = new List<string>();
            foreach (var ur in user.UserRoles)
            {
                var normalizedRole = ur.RoleName?.Trim().ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(normalizedRole))
                    scopeParts.Add($"ROLE_{normalizedRole}");
                foreach (var perm in ur.Role?.Permissions ?? new HashSet<Permission>())
                    scopeParts.Add(perm.PermName);
            }
            var scope = string.Join(" ", scopeParts);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Email),
                new("userId", user.Id.ToString()),          // Guid — dùng cho API controllers
                new(JwtRegisteredClaimNames.Iss, "ktnl.com"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("token_use", "access"),
                new("scope", scope)
            };

            var token = new JwtSecurityToken(
                issuer: "ktnl.com",
                audience: null,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddSeconds(validDuration),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken(Models.Entities.User user)
        {
            var signerKey = _config["Jwt:SignerKey"]
                ?? throw new InvalidOperationException("JWT signer key not configured");
            var refreshDuration = int.Parse(_config["Jwt:RefreshableDuration"] ?? "36000");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signerKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Email),
                new("userId", user.Id.ToString()),
                new(JwtRegisteredClaimNames.Iss, "ktnl.com"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("token_use", "refresh")
            };

            var token = new JwtSecurityToken(
                issuer: "ktnl.com",
                audience: null,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddSeconds(refreshDuration),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
