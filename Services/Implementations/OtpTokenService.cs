using Fapanese.Data;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class OtpTokenService : IOtpTokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<OtpTokenService> _logger;

        public OtpTokenService(ApplicationDbContext context, IEmailService emailService, ILogger<OtpTokenService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<EmailResponse> GenerateAndSendOtpAsync(string email, string emailType)
        {
            // Vô hiệu hóa OTP cũ
            var oldTokens = await _context.OtpTokens
                .Where(t => t.Email == email && !t.Used)
                .ToListAsync();
            oldTokens.ForEach(t => t.Used = true);

            // Tạo OTP 6 chữ số
            var otp = new Random().Next(100000, 999999).ToString();

            var token = new OtpToken
            {
                Email = email,
                OtpCode = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5),
                Used = false
            };

            _context.OtpTokens.Add(token);
            await _context.SaveChangesAsync();

            // Gửi email
            if (emailType == "FORGOT_PASSWORD")
                await _emailService.SendForgotPasswordEmailAsync(email, otp);
            else
                await _emailService.SendOtpEmailAsync(email, otp);

            return new EmailResponse { Email = email, Message = "OTP đã được gửi đến email của bạn" };
        }

        public async Task<VerifyOtpResponse> VerifyOtpAsync(string email, string otp)
        {
            var token = await _context.OtpTokens
                .Where(t => t.Email == email && t.OtpCode == otp && !t.Used)
                .OrderByDescending(t => t.ExpiryTime)
                .FirstOrDefaultAsync();

            if (token == null)
                return new VerifyOtpResponse { IsSuccess = false, Email = email, Message = "OTP không hợp lệ" };

            if (token.ExpiryTime < DateTime.UtcNow)
                return new VerifyOtpResponse { IsSuccess = false, Email = email, Message = "OTP đã hết hạn" };

            token.Used = true;
            await _context.SaveChangesAsync();

            return new VerifyOtpResponse { IsSuccess = true, Email = email, Message = "Xác thực OTP thành công" };
        }
    }
}
