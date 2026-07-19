using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IOtpTokenService
    {
        Task<EmailResponse> GenerateAndSendOtpAsync(string email, string emailType);
        Task<VerifyOtpResponse> VerifyOtpAsync(string email, string otp);
    }
}
