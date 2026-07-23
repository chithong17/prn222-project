using Fapanese.Helpers;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Xml.Linq;
namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/vocabularies")]
    public class VocabularyApiController : ControllerBase
    {
        private readonly IVocabularyService _svc;
        public VocabularyApiController(IVocabularyService svc) => _svc = svc;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var r = await _svc.GetAllAsync();
            return Ok(ApiResponse<List<VocabularyResponse>>.Success(r));
        }

        [HttpGet("lesson/{lessonId:long}")]
        public async Task<IActionResult> GetByLesson(long lessonId)
        {
            var r = await _svc.GetByLessonIdAsync(lessonId);
            return Ok(ApiResponse<List<VocabularyResponse>>.Success(r));
        }

        [HttpPost("by-ids")]
        public async Task<IActionResult> GetByIds([FromBody] List<long> ids)
        {
            var r = await _svc.GetByIdsAsync(ids);
            return Ok(ApiResponse<List<VocabularyResponse>>.Success(r));
        }

        [HttpGet("lesson-part/{lessonPartId:long}")]
        public async Task<IActionResult> GetByLessonPart(long lessonPartId)
        {
            var r = await _svc.GetByLessonPartIdAsync(lessonPartId);
            return Ok(ApiResponse<List<VocabularyResponse>>.Success(r));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var r = await _svc.GetByIdAsync(id);
            return r == null ? NotFound(ApiResponse<object>.Error(404, "Not found")) : Ok(ApiResponse<VocabularyResponse>.Success(r));
        }
        [HttpPost, Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Create([FromBody] VocabularyRequest req)
        {
            var r = await _svc.CreateAsync(req);
            return Ok(ApiResponse<VocabularyResponse>.Success(r));
        }
        [HttpPut("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Update(long id, [FromBody] VocabularyRequest req)
        {
            var r = await _svc.UpdateAsync(id, req);
            return Ok(ApiResponse<VocabularyResponse>.Success(r));
        }
        [HttpDelete("{id:long}"), Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Delete(long id) { await _svc.DeleteAsync(id); return Ok(ApiResponse<object>.Success(null)); }

        // ── Bulk import from Excel ────────────────────────────────────
        [HttpPost("import-excel")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> ImportExcel(IFormFile file, [FromForm] long lessonPartId)
        {
            if (file == null || lessonPartId <= 0)
                return BadRequest(ApiResponse<object>.Error(400, "Thiếu file hoặc lessonPartId"));

            var rows = ExcelHelper.ParseSheetRows(file.OpenReadStream());
            if (rows == null)
                return BadRequest(ApiResponse<object>.Error(400, "Không đọc được file Excel. Vui lòng dùng file .xlsx hợp lệ."));

            int count = 0;
            var errors = new List<string>();
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var kana = row.ElementAtOrDefault(0)?.Trim();
                if (string.IsNullOrWhiteSpace(kana)) continue;
                try
                {
                    await _svc.CreateAsync(new VocabularyRequest
                    {
                        LessonPartId = lessonPartId,
                        WordKana  = kana,
                        WordKanji = row.ElementAtOrDefault(1)?.Trim(),
                        Romaji    = row.ElementAtOrDefault(2)?.Trim(),
                        Meaning   = row.ElementAtOrDefault(3)?.Trim(),
                        WordType  = row.ElementAtOrDefault(4)?.Trim()
                    });
                    count++;
                }
                catch (Exception ex) { errors.Add($"Dòng {i + 2}: {ex.Message}"); }
            }

            return Ok(ApiResponse<object>.Success(new { Imported = count, Errors = errors }));
        }
    }
}
