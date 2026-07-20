using Fapanese.Data;
using Fapanese.Helpers;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Implementations;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/questions")]
    public class QuestionApiController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly ApplicationDbContext _ctx;

        public QuestionApiController(IQuestionService questionService, ApplicationDbContext ctx)
        {
            _questionService = questionService;
            _ctx = ctx;
        }

        [HttpGet]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _ctx.Questions
                .OrderByDescending(q => q.Id)
                .Select(q => new QuestionResponse
                {
                    Id = q.Id,
                    Content = q.Content,
                    Category = q.Category,
                    QuestionType = q.QuestionType,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    CorrectAnswer = q.CorrectAnswer,
                    FillAnswer = q.FillAnswer,
                    LessonPartId = q.LessonPartId
                })
                .ToListAsync();

            return Ok(ApiResponse<List<QuestionResponse>>.Success(result));
        }

        [HttpGet("lesson/{lessonId:long}")]
        public async Task<IActionResult> GetByLessonId(long lessonId)
        {
            var result = await _questionService.GetByLessonIdAsync(lessonId);
            return Ok(ApiResponse<List<QuestionResponse>>.Success(result));
        }

        [HttpGet("lesson/{lessonId:long}/category/{category}")]
        public async Task<IActionResult> GetByLessonAndCategory(long lessonId, string category)
        {
            var result = await _questionService.GetByLessonAndCategoryAsync(lessonId, category);
            return Ok(ApiResponse<List<QuestionResponse>>.Success(result));
        }

        [HttpGet("lesson-part/{lessonPartId:long}")]
        public async Task<IActionResult> GetByLessonPartId(long lessonPartId)
        {
            var result = await _questionService.GetByLessonPartIdAsync(lessonPartId);
            return Ok(ApiResponse<List<QuestionResponse>>.Success(result));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _questionService.GetByIdAsync(id);
            return result == null
                ? NotFound(ApiResponse<object>.Error(404, "Question kh\u00f4ng t\u00ecm th\u1ea5y"))
                : Ok(ApiResponse<QuestionResponse>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Create([FromBody] QuestionRequest request)
        {
            var result = await _questionService.CreateAsync(request);
            return Ok(ApiResponse<QuestionResponse>.Success(result));
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Update(long id, [FromBody] QuestionRequest request)
        {
            var result = await _questionService.UpdateAsync(id, request);
            return Ok(ApiResponse<QuestionResponse>.Success(result));
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Delete(long id)
        {
            await _questionService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Success(null));
        }

        // Old endpoint - kept for backward compat (filter by lessonPartId)
        [HttpPost("submit/{lessonPartId:long}")]
        public async Task<IActionResult> Submit(long lessonPartId, [FromBody] List<UserAnswerRequest> answers)
        {
            var result = await _questionService.SubmitQuizAsync(lessonPartId, answers);
            return Ok(ApiResponse<SubmitQuizResponse>.Success(result));
        }

        // New endpoint - grade by question IDs directly (no lessonPartId filter)
        [HttpPost("submit-by-ids")]
        public async Task<IActionResult> SubmitByIds([FromBody] List<UserAnswerRequest> answers)
        {
            if (answers == null || !answers.Any())
                return Ok(ApiResponse<SubmitQuizResponse>.Success(new SubmitQuizResponse
                {
                    TotalQuestions = 0, CorrectCount = 0, Score = 0, Details = new()
                }));

            var ids = answers.Select(a => a.QuestionId).ToList();
            var questions = await _ctx.Questions
                .Where(q => ids.Contains(q.Id))
                .ToListAsync();

            var details = new List<QuestionCheckResponse>();
            int correct = 0;

            foreach (var answer in answers)
            {
                var q = questions.FirstOrDefault(x => x.Id == answer.QuestionId);
                if (q == null) continue;

                var expected = QuestionGradingHelper.GetCorrectAnswer(q);
                var isCorrect = QuestionGradingHelper.IsCorrect(q, answer.Answer);
                if (isCorrect) correct++;

                details.Add(new QuestionCheckResponse
                {
                    Id            = q.Id,
                    IsCorrect     = isCorrect,
                    CorrectAnswer = expected,
                    UserAnswer    = answer.Answer
                });
            }

            int total = details.Count;
            return Ok(ApiResponse<SubmitQuizResponse>.Success(new SubmitQuizResponse
            {
                TotalQuestions = total,
                CorrectCount   = correct,
                Score          = total > 0 ? Math.Round((double)correct / total * 10, 2) : 0,
                Details        = details
            }));
        }
        // \u2500\u2500 Bulk import Questions from Excel \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        // Excel columns: Content | Category | QuestionType | OptionA | OptionB | OptionC | OptionD | CorrectAnswer | FillAnswer
        [HttpPost("import-excel")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            if (file == null)
                return BadRequest(ApiResponse<object>.Error(400, "Thi\u1ebfu file Excel"));

            var rows = ExcelHelper.ParseSheetRows(file.OpenReadStream());
            if (rows == null)
                return BadRequest(ApiResponse<object>.Error(400, "Kh\u00f4ng \u0111\u1ecdc \u0111\u01b0\u1ee3c file Excel. Vui l\u00f2ng d\u00f9ng file .xlsx h\u1ee3p l\u1ec7."));

            int count = 0;
            var errors = new List<string>();
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var content = row.ElementAtOrDefault(0)?.Trim();
                if (string.IsNullOrWhiteSpace(content)) continue;
                try
                {
                    await _questionService.CreateAsync(new QuestionRequest
                    {
                        Content       = content,
                        Category      = row.ElementAtOrDefault(1)?.Trim(),
                        QuestionType  = row.ElementAtOrDefault(2)?.Trim() ?? "MULTIPLE_CHOICE",
                        OptionA       = row.ElementAtOrDefault(3)?.Trim(),
                        OptionB       = row.ElementAtOrDefault(4)?.Trim(),
                        OptionC       = row.ElementAtOrDefault(5)?.Trim(),
                        OptionD       = row.ElementAtOrDefault(6)?.Trim(),
                        CorrectAnswer = row.ElementAtOrDefault(7)?.Trim(),
                        FillAnswer    = row.ElementAtOrDefault(8)?.Trim()
                    });
                    count++;
                }
                catch (Exception ex) { errors.Add($"D\u00f2ng {i + 2}: {ex.Message}"); }
            }
            return Ok(ApiResponse<object>.Success(new { Imported = count, Errors = errors }));
        }
    }
}
