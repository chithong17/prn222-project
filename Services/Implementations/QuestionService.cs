using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class QuestionService : IQuestionService
    {
        private readonly ApplicationDbContext _context;
        public QuestionService(ApplicationDbContext context) => _context = context;

        public async Task<List<QuestionResponse>> GetByLessonIdAsync(long lessonId)
        {
            var items = await _context.Questions
                .Include(q => q.LessonPart)
                .Where(q => q.LessonPart != null && q.LessonPart.LessonId == lessonId)
                .OrderBy(q => q.Id)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<List<QuestionResponse>> GetByLessonAndCategoryAsync(long lessonId, string category)
        {
            var normalizedCategory = (category ?? string.Empty).Trim().ToUpperInvariant();
            var items = await _context.Questions
                .Include(q => q.LessonPart)
                .Where(q => q.LessonPart != null
                         && q.LessonPart.LessonId == lessonId
                         && q.Category != null
                         && q.Category.ToUpper() == normalizedCategory)
                .OrderBy(q => q.Id)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<List<QuestionResponse>> GetByLessonPartIdAsync(long lessonPartId)
        {
            var items = await _context.Questions
                .Where(q => q.LessonPartId == lessonPartId)
                .OrderBy(q => q.Id)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<QuestionResponse?> GetByIdAsync(long id)
        {
            var q = await _context.Questions.FindAsync(id);
            return q == null ? null : Map(q);
        }

        public async Task<QuestionResponse> CreateAsync(QuestionRequest request)
        {
            var q = new Question
            {
                LessonPartId = request.LessonPartId,
                Content = request.Content,
                Category = request.Category,
                QuestionType = request.QuestionType,
                OptionA = request.OptionA,
                OptionB = request.OptionB,
                OptionC = request.OptionC,
                OptionD = request.OptionD,
                CorrectAnswer = request.CorrectAnswer,
                FillAnswer = request.FillAnswer
            };
            _context.Questions.Add(q);
            await _context.SaveChangesAsync();
            return Map(q);
        }

        public async Task<QuestionResponse> UpdateAsync(long id, QuestionRequest request)
        {
            var q = await _context.Questions.FindAsync(id) ?? throw new KeyNotFoundException();
            q.Content = request.Content;
            q.Category = request.Category;
            q.QuestionType = request.QuestionType;
            q.OptionA = request.OptionA;
            q.OptionB = request.OptionB;
            q.OptionC = request.OptionC;
            q.OptionD = request.OptionD;
            q.CorrectAnswer = request.CorrectAnswer;
            q.FillAnswer = request.FillAnswer;
            await _context.SaveChangesAsync();
            return Map(q);
        }

        public async Task DeleteAsync(long id)
        {
            var q = await _context.Questions.FindAsync(id) ?? throw new KeyNotFoundException();
            _context.Questions.Remove(q);
            await _context.SaveChangesAsync();
        }

        public async Task<SubmitQuizResponse> SubmitQuizAsync(long lessonPartId, List<UserAnswerRequest> answers)
        {
            var questions = await _context.Questions
                .Where(q => q.LessonPartId == lessonPartId)
                .OrderBy(q => q.Id)
                .ToListAsync();

            var answerMap = answers
                .GroupBy(a => a.QuestionId)
                .ToDictionary(g => g.Key, g => g.Last().Answer);

            var details = new List<QuestionCheckResponse>();
            int correctCount = 0;

            foreach (var q in questions)
            {
                answerMap.TryGetValue(q.Id, out var userAnswer);
                var correctValue = QuestionGradingHelper.GetCorrectAnswer(q);
                var isCorrect = QuestionGradingHelper.IsCorrect(q, userAnswer);

                if (isCorrect) correctCount++;

                details.Add(new QuestionCheckResponse
                {
                    Id = q.Id,
                    IsCorrect = isCorrect,
                    CorrectAnswer = correctValue,
                    UserAnswer = userAnswer
                });
            }

            return new SubmitQuizResponse
            {
                TotalQuestions = questions.Count,
                CorrectCount = correctCount,
                Score = questions.Count > 0 ? Math.Round((double)correctCount / questions.Count * 10, 2) : 0,
                Details = details
            };
        }

        private QuestionResponse Map(Question q) => new()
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
        };
    }
}
