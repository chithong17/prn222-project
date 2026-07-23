using Fapanese.Models.DTOs.Request;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<UserController> _logger;

        public UserController(
            IUserService userService,
            IFileUploadService fileUploadService,
            ILogger<UserController> logger)
        {
            _userService = userService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        //[HttpGet("profile")]
        //public async Task<IActionResult> Profile()
        //{
        //    try
        //    {
        //        var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        if (string.IsNullOrEmpty(email))
        //            return Unauthorized();

        //        var user = await _userService.GetByEmailAsync(email);
        //        return Ok(new { Code = 1000, Result = user });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error loading user profile: {ex.Message}");
        //        return RedirectToAction("Index", "Home");
        //    }
        //}

        [HttpGet("profile")] // Trình duyệt gõ: localhost:5000/profile sẽ vào đây
        public IActionResult ProfilePage()
        {
            // Trả về bộ khung HTML trống, không chặn Authorize ở đây 
            // vì JavaScript Frontend sẽ tự check đăng nhập và lấy dữ liệu điền vào sau
            return View("Profile");
        }

        // ==========================================
        // ROUTE 2: API TRAO ĐỔI DỮ LIỆU (JSON)
        // ==========================================
        [Authorize] // Chỉ riêng API lấy dữ liệu này mới cần kiểm tra mã JWT Token
        [HttpGet("api/user-profile-data")]
        public async Task<IActionResult> GetProfileData()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn" });

                var user = await _userService.GetByEmailAsync(email);

                // TRẢ VỀ ĐỐI TƯỢNG JSON CHUẨN CODE 1000
                return Ok(new { Code = 1000, Result = user });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user profile JSON data: {ex.Message}");
                return BadRequest(new { Message = "Lỗi xử lý hệ thống dữ liệu" });
            }
        }

        [HttpPost("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromForm] UserRequest request)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized();

                var user = await _userService.GetByEmailAsync(email);
                var updated = await _userService.UpdateAsync(user.Id, request);

                TempData["Success"] = "Cập nhật hồ sơ thành công!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating profile: {ex.Message}");
                TempData["Error"] = "Lỗi cập nhật hồ sơ.";
                return RedirectToAction("Profile");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordRequest request)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized();

                var user = await _userService.GetByEmailAsync(email);
                await _userService.ChangePasswordAsync(user.Id, request);

                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Profile");
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error changing password: {ex.Message}");
                TempData["Error"] = "Lỗi đổi mật khẩu.";
                return RedirectToAction("Profile");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadAvatar([FromForm] IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    TempData["Error"] = "Vui lòng chọn một file ảnh.";
                    return RedirectToAction("Profile");
                }

                var url = await _fileUploadService.UploadImageAsync(file, "avatars");
                var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _userService.GetByEmailAsync(email ?? "");
                await _userService.UpdateAvatarAsync(user.Id, url);

                TempData["Success"] = "Cập nhật ảnh đại diện thành công!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error uploading avatar: {ex.Message}");
                TempData["Error"] = "Lỗi tải lên ảnh đại diện.";
                return RedirectToAction("Profile");
            }
        }

        public IActionResult Favorites()
        {
            try
            {
                // TODO: Implement favorites loading
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading favorites: {ex.Message}");
                return View();
            }
        }

        public IActionResult Progress()
        {
            try
            {
                // TODO: Implement progress loading
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading progress: {ex.Message}");
                return View();
            }
        }
    }
}
