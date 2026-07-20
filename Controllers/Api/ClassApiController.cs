using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/classes")]
    public class ClassApiController : ControllerBase
    {
        private readonly IClassCourseService _svc;
        public ClassApiController(IClassCourseService svc) => _svc = svc;

        [HttpGet, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var roles = User.FindAll(ClaimTypes.Role)
                .Select(c => c.Value?.Trim().ToUpperInvariant())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .ToList();

            if (roles.Contains("ROLE_ADMIN"))
            {
                var r = await _svc.GetAllAsync(search);
                return Ok(ApiResponse<List<ClassCourseResponse>>.Success(r));
            }
            else
            {
                // Lấy userId từ claim "userId" (Guid), không phải "sub" (email)
                var userIdStr = User.FindFirst("userId")?.Value;
                if (!Guid.TryParse(userIdStr, out var lecturerId))
                    return BadRequest(ApiResponse<object>.Error(400, "Không xác định được giảng viên"));
                var r = await _svc.GetByLecturerIdAsync(lecturerId, search);
                return Ok(ApiResponse<List<ClassCourseResponse>>.Success(r));
            }
        }

        [HttpGet("my"), Authorize(Roles = "ROLE_LECTURER")]
        public async Task<IActionResult> GetMyClasses([FromQuery] string? search)
        {
            var userIdStr = User.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userIdStr, out var lecturerId))
                return BadRequest(ApiResponse<object>.Error(400, "Không xác định được giảng viên"));
            var r = await _svc.GetByLecturerIdAsync(lecturerId, search);
            return Ok(ApiResponse<List<ClassCourseResponse>>.Success(r));
        }

        [HttpGet("lecturer/{lecturerId:guid}"), Authorize]
        public async Task<IActionResult> GetByLecturer(Guid lecturerId)
        { var r = await _svc.GetByLecturerIdAsync(lecturerId, null); return Ok(ApiResponse<List<ClassCourseResponse>>.Success(r)); }

        [HttpGet("{id:long}"), Authorize]
        public async Task<IActionResult> GetById(long id)
        { var r = await _svc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404, "Not found")) : Ok(ApiResponse<ClassCourseResponse>.Success(r)); }

        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Create([FromBody] ClassCourseRequest req)
        { var r = await _svc.CreateAsync(req); return Ok(ApiResponse<ClassCourseResponse>.Success(r)); }

        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Update(long id, [FromBody] ClassCourseRequest req)
        { var r = await _svc.UpdateAsync(id, req); return Ok(ApiResponse<ClassCourseResponse>.Success(r)); }

        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Delete(long id)
        { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }

        [HttpGet("{id:long}/students"), Authorize]
        public async Task<IActionResult> GetStudents(long id)
        { var r = await _svc.GetStudentsAsync(id); return Ok(ApiResponse<List<StudentClassResponse>>.Success(r)); }

        [HttpPost("{id:long}/students/{studentId:guid}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> AddStudent(long id, Guid studentId)
        { await _svc.AddStudentAsync(id, studentId); return Ok(ApiResponse<object>.Success(null)); }

        [HttpPost("{id:long}/students/import"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)] // 10 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 10 * 1024 * 1024)]
        public async Task<IActionResult> ImportStudents(long id, IFormFile file)
        {
            try
            {
                var result = await _svc.ImportStudentsAsync(id, file);
                return Ok(ApiResponse<ClassStudentImportResponse>.Success(result));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Error(400, ex.Message));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "Khong tim thay lop."));
            }
            catch
            {
                return StatusCode(500, ApiResponse<object>.Error(500, "Khong the doc file Excel. Vui long kiem tra dinh dang .xlsx va cac cot email/studentId."));
            }
        }

        [HttpDelete("{id:long}/students/{studentId:guid}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> RemoveStudent(long id, Guid studentId)
        { await _svc.RemoveStudentAsync(id, studentId); return Ok(ApiResponse<object>.Success(null)); }
    }
}
