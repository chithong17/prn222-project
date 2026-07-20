using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/materials")]
    public class MaterialApiController : ControllerBase
    {
        private readonly IMaterialService _svc;
        public MaterialApiController(IMaterialService svc) => _svc = svc;

        [HttpGet("lecturer/{lecturerId:guid}"), Authorize] public async Task<IActionResult> GetByLecturer(Guid lecturerId) { var r = await _svc.GetByLecturerIdAsync(lecturerId); return Ok(ApiResponse<List<MaterialResponse>>.Success(r)); }
        [HttpGet("{id:long}"), Authorize] public async Task<IActionResult> GetById(long id) { var r = await _svc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<MaterialResponse>.Success(r)); }
        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Create([FromBody] MaterialRequest req) { var r = await _svc.CreateAsync(req); return Ok(ApiResponse<MaterialResponse>.Success(r)); }
        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Update(long id, [FromBody] MaterialRequest req) { var r = await _svc.UpdateAsync(id, req); return Ok(ApiResponse<MaterialResponse>.Success(r)); }
        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Delete(long id) { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
        [HttpGet("class/{classCourseId:long}"), Authorize] public async Task<IActionResult> GetByClass(long classCourseId, [FromQuery] Guid? studentId) { var r = await _svc.GetByClassCourseIdAsync(classCourseId, studentId); return Ok(ApiResponse<List<ClassMaterialResponse>>.Success(r)); }
        [HttpGet("class/{classCourseId:long}/available"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> GetAvailableForClass(long classCourseId) { var r = await _svc.GetAvailableForClassAsync(classCourseId); return Ok(ApiResponse<List<MaterialResponse>>.Success(r)); }
        [HttpPost("class/{classCourseId:long}/assign/{materialId:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Assign(long classCourseId, long materialId, [FromQuery] DateTime? deadline) { await _svc.AssignToClassAsync(classCourseId, materialId, deadline); return Ok(ApiResponse<object>.Success(null)); }
        [HttpDelete("class/{classCourseId:long}/unassign/{materialId:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Unassign(long classCourseId, long materialId)
        {
            await _svc.UnassignFromClassAsync(classCourseId, materialId);
            return Ok(ApiResponse<object>.Success(null));
        }
    }
}
