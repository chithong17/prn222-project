using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/overviews")]
    public class OverviewApiController : ControllerBase
    {
        private readonly IOverviewService _svc;
        private readonly IOverviewPartService _partSvc;
        public OverviewApiController(IOverviewService svc, IOverviewPartService partSvc) { _svc = svc; _partSvc = partSvc; }

        [HttpGet("course/{courseId:long}")] public async Task<IActionResult> GetByCourse(long courseId) { var r = await _svc.GetByCourseIdAsync(courseId); return Ok(ApiResponse<List<OverviewResponse>>.Success(r)); }
        [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id) { var r = await _svc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<OverviewResponse>.Success(r)); }
        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Create([FromBody] OverviewRequest req) { var r = await _svc.CreateAsync(req); return Ok(ApiResponse<OverviewResponse>.Success(r)); }
        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Update(long id, [FromBody] OverviewRequest req) { var r = await _svc.UpdateAsync(id, req); return Ok(ApiResponse<OverviewResponse>.Success(r)); }
        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Delete(long id) { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }

        // Overview Parts
        [HttpGet("{overviewId:long}/parts")] public async Task<IActionResult> GetParts(long overviewId) { var r = await _partSvc.GetByOverviewIdAsync(overviewId); return Ok(ApiResponse<List<OverviewPartResponse>>.Success(r)); }
        [HttpPost("parts"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> CreatePart([FromBody] OverviewPartRequest req) { var r = await _partSvc.CreateAsync(req); return Ok(ApiResponse<OverviewPartResponse>.Success(r)); }
        [HttpPut("parts/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> UpdatePart(long id, [FromBody] OverviewPartRequest req) { var r = await _partSvc.UpdateAsync(id, req); return Ok(ApiResponse<OverviewPartResponse>.Success(r)); }
        [HttpDelete("parts/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> DeletePart(long id) { await _partSvc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
    }
}
