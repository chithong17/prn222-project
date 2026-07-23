using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/lessons")]
    public class LessonApiController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        public LessonApiController(ILessonService lessonService) => _lessonService = lessonService;

        [HttpGet("course/{courseId:long}")]
        public async Task<IActionResult> GetByCourse(long courseId)
        {
            var result = await _lessonService.GetByCourseIdAsync(courseId);
            return Ok(ApiResponse<List<LessonResponse>>.Success(result));
        }

        [HttpGet("course/code/{code}")]
        public async Task<IActionResult> GetByCourseCode(string code)
        {
            var result = await _lessonService.GetByCourseCodeAsync(code);
            return Ok(ApiResponse<List<LessonResponse>>.Success(result));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _lessonService.GetByIdAsync(id);
            return result == null
                ? NotFound(ApiResponse<object>.Error(404, "Lesson không tìm thấy"))
                : Ok(ApiResponse<LessonResponse>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Create([FromBody] LessonRequest request)
        {
            var result = await _lessonService.CreateAsync(request);
            return Ok(ApiResponse<LessonResponse>.Success(result));
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Update(long id, [FromBody] LessonRequest request)
        {
            var result = await _lessonService.UpdateAsync(id, request);
            return Ok(ApiResponse<LessonResponse>.Success(result));
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            await _lessonService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Success(null));
        }
    }
}
