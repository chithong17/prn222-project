using Fapanese.Models.DTOs.Request;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fapanese.Controllers.Mvc
{
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly IAuthenticationService _authService;
        private readonly IUserService _userService;
        private readonly IOtpTokenService _otpService;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthenticationService authService,
            IUserService userService,
            IOtpTokenService otpService,
            IEmailService emailService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _userService = userService;
            _otpService = otpService;
            _emailService = emailService;
            _logger = logger;
        }

        [HttpGet("login")]
        public IActionResult Login() => View();

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] AuthenticationRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                HttpContext.Session.SetString("authToken", result.Token);
                return RedirectToAction("Index", "Home");
            }
            catch (UnauthorizedAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Lỗi đăng nhập. Vui lòng thử lại.");
                return View(request);
            }
        }

        [HttpGet("register")]
        public IActionResult Register() => View();

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] UserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(request);

                request.Roles ??= new List<string> { "STUDENT" };
                var user = await _userService.RegisterAsync(request);

                // Generate and send OTP
                await _otpService.GenerateAndSendOtpAsync(request.Email, "REGISTRATION");

                TempData["Email"] = request.Email;
                return Redirect("/auth/verify-otp");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Registration error: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Lỗi đăng ký. Vui lòng thử lại.");
                return View(request);
            }
        }

        [HttpGet("verify-otp")]
        public IActionResult VerifyOtp(string? email, string? otp)
        {
            // If OTP and email are provided as query parameters from email link, verify directly
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(otp))
            {
                ViewData["Email"] = email;
                ViewData["Otp"] = otp;
                ViewData["FromEmailLink"] = true;
            }
            else
            {
                // Otherwise get from TempData (post-registration flow)
                email = TempData.Peek("Email") as string;
                if (string.IsNullOrEmpty(email))
                    return RedirectToAction("Register");
                ViewData["Email"] = email;
            }
            return View();
        }

        [HttpGet("forgot-password")]
        public IActionResult ForgotPassword() => View();

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromForm] string email)
        {
            try
            {
                var user = await _userService.GetByEmailAsync(email);
                await _otpService.GenerateAndSendOtpAsync(email, "FORGOT_PASSWORD");

                TempData["Success"] = "Liên kết đặt lại mật khẩu đã được gửi đến email của bạn";
                TempData["Email"] = email;
                return RedirectToAction("ResetPassword");
            }
            catch (KeyNotFoundException)
            {
                TempData["Error"] = "Email không tồn tại trong hệ thống";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Forgot password error: {ex.Message}");
                TempData["Error"] = "Lỗi xử lý. Vui lòng thử lại.";
                return View();
            }
        }

        [HttpGet("reset-password")]
        public IActionResult ResetPassword(string? email, string? otp)
        {
            // If OTP and email are provided as query parameters from email link, pre-fill the form
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(otp))
            {
                ViewData["Email"] = email;
                ViewData["Otp"] = otp;
                ViewData["FromEmailLink"] = true;
            }
            else
            {
                // Otherwise get from TempData (post-forgot password flow)
                email = TempData.Peek("Email") as string;
                if (string.IsNullOrEmpty(email))
                    return RedirectToAction("ForgotPassword");
                ViewData["Email"] = email;
            }
            return View();
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete(".AspNetCore.Authentication.Cookies");
            return RedirectToAction("Index", "Home");
        }
    }
}

