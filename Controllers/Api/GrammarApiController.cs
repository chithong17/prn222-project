using Fapanese.Helpers;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/grammars")]
    public class GrammarApiController : ControllerBase
    {
        private readonly IGrammarService _svc;
        public GrammarApiController(IGrammarService svc) => _svc = svc;

        [HttpGet("lesson-part/{lessonPartId:long}")]
        public async Task<IActionResult> GetByLessonPart(long lessonPartId) { var r = await _svc.GetByLessonPartIdAsync(lessonPartId); return Ok(ApiResponse<List<GrammarResponse>>.Success(r)); }
        [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id) { var r = await _svc.GetByIdAsync(id); return r == null ? NotFound(ApiResponse<object>.Error(404,"Not found")) : Ok(ApiResponse<GrammarResponse>.Success(r)); }
        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Create([FromBody] GrammarRequest req) { var r = await _svc.CreateAsync(req); return Ok(ApiResponse<GrammarResponse>.Success(r)); }
        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Update(long id, [FromBody] GrammarRequest req) { var r = await _svc.UpdateAsync(id, req); return Ok(ApiResponse<GrammarResponse>.Success(r)); }
        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> Delete(long id) { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }
        [HttpPost("details"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> AddDetail([FromBody] GrammarDetailRequest req) { var r = await _svc.AddDetailAsync(req); return Ok(ApiResponse<GrammarDetailResponse>.Success(r)); }
        [HttpPut("details/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> UpdateDetail(long id, [FromBody] GrammarDetailRequest req) { var r = await _svc.UpdateDetailAsync(id, req); return Ok(ApiResponse<GrammarDetailResponse>.Success(r)); }
        [HttpDelete("details/{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")] public async Task<IActionResult> DeleteDetail(long id) { await _svc.DeleteDetailAsync(id); return Ok(ApiResponse<object>.Success(null)); }

        // ── Bulk import Grammar from Excel ─────────────────────────────
        // Excel columns: Tiêu đề | Giải thích
        [HttpPost("import-excel")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> ImportExcel(IFormFile file, [FromForm] long lessonPartId)
        {
            if (file == null || lessonPartId <= 0)
                return BadRequest(ApiResponse<object>.Error(400, "Thiếu file hoặc lessonPartId"));

            var rows = ExcelHelper.ParseSheetRows(file.OpenReadStream());
            if (rows == null)
                return BadRequest(ApiResponse<object>.Error(400, "Không đọc được file Excel."));

            int count = 0;
            var errors = new List<string>();
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var title = row.ElementAtOrDefault(0)?.Trim();
                if (string.IsNullOrWhiteSpace(title)) continue;
                try
                {
                    await _svc.CreateAsync(new GrammarRequest
                    {
                        LessonPartId = lessonPartId,
                        Title       = title,
                        Explanation = row.ElementAtOrDefault(1)?.Trim()
                    });
                    count++;
                }
                catch (Exception ex) { errors.Add($"Dòng {i + 2}: {ex.Message}"); }
            }
            return Ok(ApiResponse<object>.Success(new { Imported = count, Errors = errors }));
        }
    }
}
