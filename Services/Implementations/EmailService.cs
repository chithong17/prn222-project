using Fapanese.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace Fapanese.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_config["Mail:Username"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _config["Mail:Host"] ?? "smtp.gmail.com",
                int.Parse(_config["Mail:Port"] ?? "587"),
                SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(
                _config["Mail:Username"],
                _config["Mail:Password"]);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }

        public async Task SendOtpEmailAsync(string toEmail, string otp, string baseUrl = "http://localhost:5000")
        {
            var verifyLink = $"{baseUrl}/auth/verify-otp?otp={otp}&email={Uri.EscapeDataString(toEmail)}";
            var html = $"""
                <div style='font-family:Arial,sans-serif;max-width:500px;margin:auto;padding:30px;border:1px solid #e0e0e0;border-radius:10px'>
                  <h2 style='color:#4f46e5'>Xác thực tài khoản Fapanese</h2>
                  <p>Mã OTP của bạn là:</p>
                  <div style='font-size:36px;font-weight:bold;color:#4f46e5;letter-spacing:8px;text-align:center;padding:20px'>{otp}</div>
                  <p style='color:#6b7280'>Hoặc nhấn vào link dưới đây để xác thực:</p>
                  <a href='{verifyLink}' style='display:inline-block;background:#4f46e5;color:white;padding:10px 20px;border-radius:8px;text-decoration:none;margin-top:12px'>Xác thực tài khoản</a>
                  <p style='color:#6b7280;margin-top:16px;font-size:12px'>Mã có hiệu lực trong 5 phút. Vui lòng không chia sẻ mã này với bất kỳ ai.</p>
                </div>
                """;
            await SendEmailAsync(toEmail, "[Fapanese] Mã xác thực OTP", html);
        }

        public async Task SendForgotPasswordEmailAsync(string toEmail, string otp, string baseUrl = "http://localhost:5000")
        {
            var verifyLink = $"{baseUrl}/auth/reset-password?otp={otp}&email={Uri.EscapeDataString(toEmail)}";
            var html = $"""
                <div style='font-family:Arial,sans-serif;max-width:500px;margin:auto;padding:30px;border:1px solid #e0e0e0;border-radius:10px'>
                  <h2 style='color:#ef4444'>Đặt lại mật khẩu Fapanese</h2>
                  <p>Mã OTP đặt lại mật khẩu của bạn:</p>
                  <div style='font-size:36px;font-weight:bold;color:#ef4444;letter-spacing:8px;text-align:center;padding:20px'>{otp}</div>
                  <p style='color:#6b7280'>Hoặc nhấn vào link dưới đây để đặt lại mật khẩu:</p>
                  <a href='{verifyLink}' style='display:inline-block;background:#ef4444;color:white;padding:10px 20px;border-radius:8px;text-decoration:none;margin-top:12px'>Đặt lại mật khẩu</a>
                  <p style='color:#6b7280;margin-top:16px;font-size:12px'>Mã có hiệu lực trong 5 phút.</p>
                </div>
                """;
            await SendEmailAsync(toEmail, "[Fapanese] Đặt lại mật khẩu", html);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var html = $"""
                <div style='font-family:Arial,sans-serif;max-width:500px;margin:auto;padding:30px;'>
                  <h2 style='color:#4f46e5'>Chào mừng đến với Fapanese! 🎌</h2>
                  <p>Xin chào <strong>{userName}</strong>,</p>
                  <p>Tài khoản của bạn đã được kích hoạt thành công. Hãy bắt đầu học tiếng Nhật ngay hôm nay!</p>
                </div>
                """;
            await SendEmailAsync(toEmail, "[Fapanese] Chào mừng!", html);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName, string tempPassword)
        {
            var html = $"""
                <div style='font-family:Arial,sans-serif;max-width:500px;margin:auto;padding:30px;border:1px solid #e0e0e0;border-radius:10px'>
                  <h2 style='color:#4f46e5'>Chào mừng đến với Fapanese! 🎌</h2>
                  <p>Xin chào <strong>{userName}</strong>,</p>
                  <p>Tài khoản của bạn đã được tạo thành công bởi quản trị viên.</p>
                  <div style='background:#f3f4f6;border-radius:8px;padding:16px;margin:16px 0'>
                    <p style='margin:0;color:#374151'><strong>Email:</strong> {toEmail}</p>
                    <p style='margin:8px 0 0;color:#374151'><strong>Mật khẩu tạm thời:</strong> <code style='background:#e5e7eb;padding:2px 6px;border-radius:4px'>{tempPassword}</code></p>
                  </div>
                  <p style='color:#6b7280'>Vui lòng đăng nhập và đổi mật khẩu ngay sau khi nhận được email này.</p>
                  <a href='/auth/login' style='display:inline-block;background:#4f46e5;color:white;padding:10px 20px;border-radius:8px;text-decoration:none;margin-top:12px'>Đăng nhập ngay</a>
                </div>
                """;
            await SendEmailAsync(toEmail, "[Fapanese] Tài khoản của bạn đã được tạo", html);
        }
    }
}
