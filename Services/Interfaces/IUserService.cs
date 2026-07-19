using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse> RegisterAsync(UserRequest request);
        Task<UserResponse> GetByIdAsync(Guid id);
        Task<UserResponse> GetByEmailAsync(string email);
        Task<List<UserResponse>> GetAllAsync();
        Task<UserResponse> UpdateAsync(Guid id, UserRequest request);
        Task<UserResponse> UpdateProfileAsync(Guid id, UpdateProfileRequest request);
        Task<UserResponse> UpdateAvatarAsync(Guid id, string avtUrl);
        Task DeleteAsync(Guid id);
        Task UpdateStatusAsync(string email, int status);
        Task UpdateStatusUserAfterVerifyOtpAsync(string email);
        Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
    }
}
