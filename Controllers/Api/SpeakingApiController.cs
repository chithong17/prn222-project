using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/speaking")]
    public class SpeakingApiController : ControllerBase
    {
        private readonly ISpeakingService _svc;
        private readonly ISpeakingExamService _examSvc;
        public SpeakingApiController(ISpeakingService svc, ISpeakingExamService examSvc) { _svc = svc; _examSvc = examSvc; }

        [HttpGet("exams/{overviewPartId:long}")] public async Task<IActionResult> GetExams(long overviewPartId) { var r = await _examSvc.GetByOverviewPartIdAsync(overviewPartId); return Ok(ApiResponse<List<SpeakingExamResponse>>.Success(r)); }
        [HttpGet("exams/id/{id:long}")] public async Task<IActionResult> GetExamById(long id) { var r = await _examSvc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<SpeakingExamResponse>.Success(r)); }
        [HttpPost("exams"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> CreateExam([FromBody] SpeakingExamRequest req) { var r = await _examSvc.CreateAsync(req); return Ok(ApiResponse<SpeakingExamResponse>.Success(r)); }
        [HttpPut("exams/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> UpdateExam(long id, [FromBody] SpeakingExamRequest req) { var r = await _examSvc.UpdateAsync(id, req); return Ok(ApiResponse<SpeakingExamResponse>.Success(r)); }
        [HttpDelete("exams/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> DeleteExam(long id) { await _examSvc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }

        [HttpGet("overview/{overviewPartId:long}/type/{type}")] public async Task<IActionResult> GetByOverviewPartAndType(long overviewPartId, string type) { var r = await _svc.GetByOverviewPartIdAndTypeAsync(overviewPartId, type); return Ok(ApiResponse<List<SpeakingResponse>>.Success(r)); }
        [HttpGet("{speakingExamId:long}/type/{type}")] public async Task<IActionResult> GetBySpeakingExamAndType(long speakingExamId, string type) { var r = await _svc.GetByExamIdAndTypeAsync(speakingExamId, type); return Ok(ApiResponse<List<SpeakingResponse>>.Success(r)); }
        [HttpGet("{speakingExamId:long}")] public async Task<IActionResult> GetBySpeakingExam(long speakingExamId) { var r = await _svc.GetByExamIdAsync(speakingExamId); return Ok(ApiResponse<List<SpeakingResponse>>.Success(r)); }
        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Create([FromBody] SpeakingRequest req) { var r = await _svc.CreateAsync(req); return Ok(ApiResponse<SpeakingResponse>.Success(r)); }
        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Update(long id, [FromBody] SpeakingRequest req) { var r = await _svc.UpdateAsync(id, req); return Ok(ApiResponse<SpeakingResponse>.Success(r)); }
        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Delete(long id) { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
    }
}
