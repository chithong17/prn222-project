using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/mail-test")]
    [Authorize(Roles = "ROLE_ADMIN")]
    public class MailTestApiController : ControllerBase
    {
        private readonly IEmailService _email;
        private readonly IOtpTokenService _otp;
        public MailTestApiController(IEmailService email, IOtpTokenService otp) { _email = email; _otp = otp; }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] TestMailRequest req)
        {
            await _email.SendEmailAsync(req.ToEmail, req.Subject ?? "Test Email", req.Body ?? "<p>Test</p>");
            return Ok(ApiResponse<object>.Success(null, $"Email đã gửi tới {req.ToEmail}"));
        }

        [HttpPost("otp")]
        public async Task<IActionResult> SendOtp([FromBody] TestOtpRequest req)
        {
            var result = await _otp.GenerateAndSendOtpAsync(req.ToEmail, "TEST");
            return Ok(result);
        }
    }

    public class TestMailRequest { public string ToEmail { get; set; } = ""; public string? Subject { get; set; } public string? Body { get; set; } }
    public class TestOtpRequest { public string ToEmail { get; set; } = ""; }
}
