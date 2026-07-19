namespace Fapanese.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlBody);
        Task SendOtpEmailAsync(string toEmail, string otp, string baseUrl = "http://localhost:5000");
        Task SendForgotPasswordEmailAsync(string toEmail, string otp, string baseUrl = "http://localhost:5000");
        Task SendWelcomeEmailAsync(string toEmail, string userName);
        Task SendWelcomeEmailAsync(string toEmail, string userName, string tempPassword);
    }
}
