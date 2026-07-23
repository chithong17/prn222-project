using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/exams")]
    public class ExamApiController : ControllerBase
    {
        private readonly IFinalExamService _finalSvc;
        private readonly IMiddleExamService _midSvc;
        public ExamApiController(IFinalExamService finalSvc, IMiddleExamService midSvc) { _finalSvc = finalSvc; _midSvc = midSvc; }

        // Final Exams
        [HttpGet("final")] public async Task<IActionResult> GetAllFinalExams() { var r = await _finalSvc.GetAllAsync(); return Ok(ApiResponse<List<FinalExamResponse>>.Success(r)); }
        [HttpGet("final/{overviewPartId:long}")] public async Task<IActionResult> GetFinalExams(long overviewPartId) { var r = await _finalSvc.GetByOverviewPartIdAsync(overviewPartId); return Ok(ApiResponse<List<FinalExamResponse>>.Success(r)); }
        [HttpGet("final/id/{id:long}")] public async Task<IActionResult> GetFinalById(long id) { var r = await _finalSvc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<FinalExamResponse>.Success(r)); }
        [HttpPost("final"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> CreateFinal([FromBody] FinalExamRequest req) { var r = await _finalSvc.CreateAsync(req); return Ok(ApiResponse<FinalExamResponse>.Success(r)); }
        [HttpPut("final/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> UpdateFinal(long id, [FromBody] FinalExamRequest req) { var r = await _finalSvc.UpdateAsync(id, req); return Ok(ApiResponse<FinalExamResponse>.Success(r)); }
        [HttpDelete("final/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> DeleteFinal(long id) { await _finalSvc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
        [HttpPost("final/{id:long}/submit")] public async Task<IActionResult> SubmitFinal(long id, [FromBody] List<UserAnswerRequest> answers) { var r = await _finalSvc.SubmitExamAsync(id, answers); return Ok(ApiResponse<SubmitQuizResponse>.Success(r)); }

        // Middle Exams
        [HttpGet("middle")] public async Task<IActionResult> GetAllMiddleExams() { var r = await _midSvc.GetAllAsync(); return Ok(ApiResponse<List<MiddleExamResponse>>.Success(r)); }
        [HttpGet("middle/{overviewPartId:long}")] public async Task<IActionResult> GetMiddleExams(long overviewPartId) { var r = await _midSvc.GetByOverviewPartIdAsync(overviewPartId); return Ok(ApiResponse<List<MiddleExamResponse>>.Success(r)); }
        [HttpGet("middle/id/{id:long}")] public async Task<IActionResult> GetMiddleById(long id) { var r = await _midSvc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<MiddleExamResponse>.Success(r)); }
        [HttpPost("middle"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> CreateMiddle([FromBody] MiddleExamRequest req) { var r = await _midSvc.CreateAsync(req); return Ok(ApiResponse<MiddleExamResponse>.Success(r)); }
        [HttpPut("middle/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> UpdateMiddle(long id, [FromBody] MiddleExamRequest req) { var r = await _midSvc.UpdateAsync(id, req); return Ok(ApiResponse<MiddleExamResponse>.Success(r)); }
        [HttpDelete("middle/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> DeleteMiddle(long id) { await _midSvc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
        [HttpPost("middle/{id:long}/submit")] public async Task<IActionResult> SubmitMiddle(long id, [FromBody] List<UserAnswerRequest> answers) { var r = await _midSvc.SubmitExamAsync(id, answers); return Ok(ApiResponse<SubmitQuizResponse>.Success(r)); }
    }
}
