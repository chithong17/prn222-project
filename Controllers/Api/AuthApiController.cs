using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly IOtpTokenService _otpTokenService;
        private readonly IUserService _userService;

        public AuthApiController(
            IAuthenticationService authService,
            IOtpTokenService otpTokenService,
            IUserService userService)
        {
            _authService = authService;
            _otpTokenService = otpTokenService;
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRequest request)
        {
            try
            {
                request.Roles ??= new List<string> { "STUDENT" };
                var user = await _userService.RegisterAsync(request);

                // Gửi OTP xác nhận email
                await _otpTokenService.GenerateAndSendOtpAsync(request.Email, "REGISTRATION");

                return Ok(ApiResponse<object>.Success(new
                {
                    Message = "Đăng ký thành công. Vui lòng kiểm tra email để xác thực tài khoản.",
                    Email   = request.Email
                }));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Error(400, ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Error(500, "Lỗi đăng ký: " + ex.Message));
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthenticationRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                return Ok(ApiResponse<AuthenticationResponse>.Success(result));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<object>.Error(401, ex.Message));
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(request);
                return Ok(ApiResponse<AuthenticationResponse>.Success(result));
            }
            catch (Exception ex)
            {
                return Unauthorized(ApiResponse<object>.Error(401, ex.Message));
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            await _authService.LogoutAsync(request);
            return Ok(ApiResponse<object>.Success(null));
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] OtpRequest request)
        {
            var result = await _otpTokenService.GenerateAndSendOtpAsync(request.Email, "VERIFY");
            return Ok(ApiResponse<EmailResponse>.Success(result));
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyRequest request)
        {
            var result = await _otpTokenService.VerifyOtpAsync(request.Email, request.Otp);
            if (result.IsSuccess)
                await _userService.UpdateStatusUserAfterVerifyOtpAsync(request.Email);
            return Ok(ApiResponse<VerifyOtpResponse>.Success(result));
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var result = await _otpTokenService.GenerateAndSendOtpAsync(request.Email, "FORGOT_PASSWORD");
            return Ok(ApiResponse<EmailResponse>.Success(result));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var verifyResult = await _otpTokenService.VerifyOtpAsync(request.Email, request.Otp);
            if (!verifyResult.IsSuccess)
                return BadRequest(ApiResponse<VerifyOtpResponse>.Success(verifyResult));

            await _authService.UpdatePasswordAsync(request.Email, request.NewPassword);

            return Ok(ApiResponse<VerifyOtpResponse>.Success(new VerifyOtpResponse
            {
                IsSuccess = true,
                Email = request.Email,
                Message = "Mật khẩu đã được đặt lại thành công!"
            }));
        }
    }
}
