using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/courses")]
    public class CourseApiController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseApiController(ICourseService courseService) => _courseService = courseService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _courseService.GetAllAsync();
            return Ok(ApiResponse<List<CourseResponse>>.Success(result));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _courseService.GetByIdAsync(id);
            return result == null
                ? NotFound(ApiResponse<object>.Error(404, "Course không tìm thấy"))
                : Ok(ApiResponse<CourseResponse>.Success(result));
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var result = await _courseService.GetByCodeAsync(code);
            return result == null
                ? NotFound(ApiResponse<object>.Error(404, "Course không tìm thấy"))
                : Ok(ApiResponse<CourseResponse>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Create([FromBody] CourseRequest request)
        {
            var result = await _courseService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<CourseResponse>.Success(result));
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Update(long id, [FromBody] CourseRequest request)
        {
            try
            {
                var result = await _courseService.UpdateAsync(id, request);
                return Ok(ApiResponse<CourseResponse>.Success(result));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<object>.Error(404, "Course không tìm thấy"));
            }
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            await _courseService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Success(null));
        }
    }
}
