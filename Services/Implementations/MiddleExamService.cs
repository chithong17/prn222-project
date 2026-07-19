using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class MiddleExamService : IMiddleExamService
    {
        private readonly ApplicationDbContext _ctx;
        public MiddleExamService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<MiddleExamResponse>> GetAllAsync()
        {
            var items = await _ctx.MiddleExams.Include(e => e.Questions).ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<List<MiddleExamResponse>> GetByOverviewPartIdAsync(long overviewPartId)
        {
            var items = await _ctx.MiddleExams.Include(e => e.Questions).Where(e => e.OverviewPartId == overviewPartId).ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<MiddleExamResponse?> GetByIdAsync(long id)
        {
            var e = await _ctx.MiddleExams.Include(x => x.Questions).FirstOrDefaultAsync(x => x.Id == id);
            return e == null ? null : Map(e);
        }
        public async Task<MiddleExamResponse> CreateAsync(MiddleExamRequest request)
        {
            var questions = await _ctx.Questions.Where(q => request.QuestionIds.Contains(q.Id)).ToListAsync();
            var e = new MiddleExam
            {
                OverviewPartId = request.OverviewPartId,
                ExamTitle = request.ExamTitle,
                Semester = request.Semester,
                Type = request.Type,
                Year = request.Year,
                Questions = questions.ToHashSet()
            };
            _ctx.MiddleExams.Add(e);
            await _ctx.SaveChangesAsync();
            return Map(e);
        }
        public async Task<MiddleExamResponse> UpdateAsync(long id, MiddleExamRequest request)
        {
            var e = await _ctx.MiddleExams.Include(x => x.Questions).FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException();
            e.ExamTitle = request.ExamTitle;
            e.Semester = request.Semester;
            e.Type = request.Type;
            e.Year = request.Year;
            var questions = await _ctx.Questions.Where(q => request.QuestionIds.Contains(q.Id)).ToListAsync();
            e.Questions = questions.ToHashSet();
            await _ctx.SaveChangesAsync();
            return Map(e);
        }
        public async Task DeleteAsync(long id)
        {
            var e = await _ctx.MiddleExams.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.MiddleExams.Remove(e);
            await _ctx.SaveChangesAsync();
        }
        public async Task<SubmitQuizResponse> SubmitExamAsync(long examId, List<UserAnswerRequest> answers)
        {
            var exam = await _ctx.MiddleExams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.Id == examId)
                ?? throw new KeyNotFoundException();
            int correct = 0;
            var details = new List<QuestionCheckResponse>();
            var answerMap = answers
                .GroupBy(a => a.QuestionId)
                .ToDictionary(g => g.Key, g => g.Last().Answer);
            foreach (var q in exam.Questions.OrderBy(q => q.Id))
            {
                answerMap.TryGetValue(q.Id, out var userAnswer);
                var isCorrect = QuestionGradingHelper.IsCorrect(q, userAnswer);
                if (isCorrect) correct++;
                details.Add(new QuestionCheckResponse
                {
                    Id = q.Id,
                    IsCorrect = isCorrect,
                    CorrectAnswer = QuestionGradingHelper.GetCorrectAnswer(q),
                    UserAnswer = userAnswer
                });
            }
            return new SubmitQuizResponse
            {
                TotalQuestions = exam.Questions.Count,
                CorrectCount = correct,
                Score = exam.Questions.Count > 0 ? Math.Round((double)correct / exam.Questions.Count * 10, 2) : 0,
                Details = details
            };
        }
        private MiddleExamResponse Map(MiddleExam e) => new()
        {
            Id = e.Id,
            OverviewPartId = e.OverviewPartId ?? 0,
            ExamTitle = e.ExamTitle,
            Semester = e.Semester,
            Type = e.Type?.ToString(),
            Year = e.Year,
            Questions = e.Questions?.Select(q => new QuestionResponse
            {
                Id = q.Id,
                Content = q.Content,
                Category = q.Category?.ToString(),
                QuestionType = q.QuestionType?.ToString(),
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer,
                FillAnswer = q.FillAnswer,
                LessonPartId = q.LessonPartId
            }).ToList() ?? new()
        };
    }
}
