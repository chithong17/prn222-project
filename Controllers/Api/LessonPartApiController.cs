using Fapanese.Data;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/lesson-parts")]
    public class LessonPartApiController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;
        public LessonPartApiController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet("lesson/{lessonId:long}")]
        public async Task<IActionResult> GetByLesson(long lessonId)
        {
            var parts = await _ctx.LessonParts
                .Where(lp => lp.LessonId == lessonId)
                .Select(lp => new LessonPartSimpleResponse
                {
                    Id = lp.Id,
                    Title = lp.Title,
                    Type = lp.Type != null ? lp.Type.ToString() : null
                }).ToListAsync();
            return Ok(ApiResponse<List<LessonPartSimpleResponse>>.Success(parts));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var lp = await _ctx.LessonParts
                .Include(x => x.Vocabularies)
                .Include(x => x.Grammars).ThenInclude(g => g.GrammarDetails)
                .Include(x => x.Questions)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (lp == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy LessonPart"));
            return Ok(ApiResponse<object>.Success(new
            {
                lp.Id, lp.LessonId, lp.Title,
                Type = lp.Type?.ToString(),
                VocabCount = lp.Vocabularies?.Count ?? 0,
                GrammarCount = lp.Grammars?.Count ?? 0,
                QuestionCount = lp.Questions?.Count ?? 0
            }));
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Create([FromBody] CreateLessonPartRequest req)
        {
            if (!Enum.TryParse<LessonPartType>(req.Type, true, out var partType))
                return BadRequest(ApiResponse<object>.Error(400, "Loại không hợp lệ"));
            var lp = new LessonPart { LessonId = req.LessonId, Title = req.Title, Type = partType };
            _ctx.LessonParts.Add(lp);
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<LessonPartSimpleResponse>.Success(new LessonPartSimpleResponse
            {
                Id = lp.Id, Title = lp.Title, Type = lp.Type.ToString()
            }));
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Update(long id, [FromBody] CreateLessonPartRequest req)
        {
            var lp = await _ctx.LessonParts.FindAsync(id);
            if (lp == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy"));
            lp.Title = req.Title;
            if (Enum.TryParse<LessonPartType>(req.Type, true, out var t)) lp.Type = t;
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<LessonPartSimpleResponse>.Success(new LessonPartSimpleResponse
            {
                Id = lp.Id, Title = lp.Title, Type = lp.Type.ToString()
            }));
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            var lp = await _ctx.LessonParts.FindAsync(id);
            if (lp == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy"));
            _ctx.LessonParts.Remove(lp);
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(null));
        }
    }

    public class CreateLessonPartRequest
    {
        public long LessonId { get; set; }
        public string? Title { get; set; }
        public string Type { get; set; } = "VOCABULARY";
    }
}
