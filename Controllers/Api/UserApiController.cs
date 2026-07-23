using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/users")]
    public class UserApiController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserApiController(IUserService userService) => _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRequest request)
        {
            try
            {
                request.Roles ??= new List<string> { "STUDENT" };
                var result = await _userService.RegisterAsync(request);
                return Ok(ApiResponse<UserResponse>.Success(result));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Error(400, ex.Message));
            }
        }

        [HttpGet]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllAsync();
            return Ok(ApiResponse<List<UserResponse>>.Success(result));
        }

        /// <summary>GET /api/users/lecturers — danh sách giảng viên (dùng cho dropdown)</summary>
        [HttpGet("lecturers")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetLecturers([FromQuery] string? keyword = null)
        {
            var all = await _userService.GetAllAsync();
            var lecturers = all
                .Where(u => u.Roles.Contains("ROLE_LECTURER") || u.Roles.Contains("LECTURER"))
                .ToList();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                lecturers = lecturers.Where(u =>
                    (u.FirstName ?? "").ToLower().Contains(kw) ||
                    (u.LastName ?? "").ToLower().Contains(kw) ||
                    u.Email.ToLower().Contains(kw)).ToList();
            }
            return Ok(ApiResponse<List<UserResponse>>.Success(lecturers));
        }

        /// <summary>GET /api/users/students — danh sách sinh viên (dùng cho autocomplete thêm SV vào lớp)</summary>
        [HttpGet("students")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetStudents([FromQuery] string? keyword = null)
        {
            var all = await _userService.GetAllAsync();
            var students = all
                .Where(u => u.Roles.Contains("ROLE_STUDENT") || u.Roles.Contains("STUDENT"))
                .ToList();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                students = students.Where(u =>
                    (u.FirstName ?? "").ToLower().Contains(kw) ||
                    (u.LastName ?? "").ToLower().Contains(kw) ||
                    u.Email.ToLower().Contains(kw)).ToList();
            }
            return Ok(ApiResponse<List<UserResponse>>.Success(students));
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _userService.GetByIdAsync(id);
                return Ok(ApiResponse<UserResponse>.Success(result));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "User không tìm thấy"));
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(email))
                return Unauthorized();
            var result = await _userService.GetByEmailAsync(email);
            return Ok(ApiResponse<UserResponse>.Success(result));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserRequest request)
        {
            try
            {
                var result = await _userService.UpdateAsync(id, request);
                return Ok(ApiResponse<UserResponse>.Success(result));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "User không tìm thấy"));
            }
        }

        /// <summary>Update profile info without requiring password field</summary>
        [HttpPut("{id:guid}/profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateProfileRequest request)
        {
            try
            {
                var result = await _userService.UpdateProfileAsync(id, request);
                return Ok(ApiResponse<UserResponse>.Success(result));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "User không tìm thấy"));
            }
        }

        /// <summary>Update avatar URL only</summary>
        [HttpPut("{id:guid}/avatar")]
        [Authorize]
        public async Task<IActionResult> UpdateAvatar(Guid id, [FromBody] UpdateAvatarRequest request)
        {
            try
            {
                var result = await _userService.UpdateAvatarAsync(id, request.AvtUrl ?? "");
                return Ok(ApiResponse<UserResponse>.Success(result));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "User không tìm thấy"));
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _userService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Success(null));
        }

        [HttpPost("{id:guid}/change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(Guid id, [FromBody] ChangePasswordRequest request)
        {
            try
            {
                await _userService.ChangePasswordAsync(id, request);
                return Ok(ApiResponse<object>.Success(null, "Đổi mật khẩu thành công"));
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(ApiResponse<object>.Error(400, ex.Message));
            }
        }

        [HttpPut("{id:guid}/status")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] int status)
        {
            var user = await _userService.GetByIdAsync(id);
            await _userService.UpdateStatusAsync(user.Email, status);
            return Ok(ApiResponse<object>.Success(null));
        }
    }
}
