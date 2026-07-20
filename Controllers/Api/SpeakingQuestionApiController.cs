using Fapanese.Data;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/speaking-questions")]
    public class SpeakingQuestionApiController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;
        public SpeakingQuestionApiController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet("speaking/{speakingId:long}")]
        public async Task<IActionResult> GetBySpeaking(long speakingId)
        {
            var items = await _ctx.SpeakingQuestions
                .Where(sq => sq.SpeakingId == speakingId)
                .ToListAsync();
            return Ok(ApiResponse<List<object>>.Success(items.Select(sq => (object)new
            {
                sq.Id, sq.SpeakingId, sq.Question, sq.QuestionRomaji, sq.QuestionMeaning
            }).ToList()));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var sq = await _ctx.SpeakingQuestions.FindAsync(id);
            if (sq == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy"));
            return Ok(ApiResponse<object>.Success(new { sq.Id, sq.SpeakingId, sq.Question, sq.QuestionRomaji, sq.QuestionMeaning }));
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Create([FromBody] SpeakingQuestionRequest req)
        {
            var sq = new SpeakingQuestion
            {
                SpeakingId = req.SpeakingId,
                Question = req.Question,
                QuestionRomaji = req.QuestionRomaji,
                QuestionMeaning = req.QuestionMeaning,
                Answer = req.Answer,
                AnswerRomaji = req.AnswerRomaji,
                AnswerMeaning = req.AnswerMeaning
            };
            _ctx.SpeakingQuestions.Add(sq);
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(new { sq.Id, sq.SpeakingId, sq.Question, sq.QuestionRomaji, sq.QuestionMeaning }));
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Update(long id, [FromBody] SpeakingQuestionRequest req)
        {
            var sq = await _ctx.SpeakingQuestions.FindAsync(id);
            if (sq == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy"));
            sq.Question = req.Question;
            sq.QuestionRomaji = req.QuestionRomaji;
            sq.QuestionMeaning = req.QuestionMeaning;
            sq.Answer = req.Answer;
            sq.AnswerRomaji = req.AnswerRomaji;
            sq.AnswerMeaning = req.AnswerMeaning;
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(new { sq.Id, sq.SpeakingId, sq.Question, sq.QuestionRomaji, sq.QuestionMeaning }));
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            var sq = await _ctx.SpeakingQuestions.FindAsync(id);
            if (sq == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy"));
            _ctx.SpeakingQuestions.Remove(sq);
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(null));
        }
    }

    public class SpeakingQuestionRequest
    {
        public long SpeakingId { get; set; }
        public string? Question { get; set; }
        public string? QuestionRomaji { get; set; }
        public string? QuestionMeaning { get; set; }
        public string? Answer { get; set; }
        public string? AnswerRomaji { get; set; }
        public string? AnswerMeaning { get; set; }
    }
}
