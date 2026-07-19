using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResponse> LoginAsync(AuthenticationRequest request);
        Task<AuthenticationResponse> RefreshTokenAsync(RefreshRequest request);
        Task LogoutAsync(LogoutRequest request);
        Task UpdatePasswordAsync(string email, string newPassword);
        string GenerateToken(Models.Entities.User user);
    }
}
