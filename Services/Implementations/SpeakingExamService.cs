using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class SpeakingExamService : ISpeakingExamService
    {
        private readonly ApplicationDbContext _ctx;
        public SpeakingExamService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<SpeakingExamResponse>> GetByOverviewPartIdAsync(long overviewPartId)
        {
            var items = await _ctx.SpeakingExams
                .Include(e => e.Speakings)
                .ThenInclude(s => s.SpeakingQuestions)
                .Where(e => e.OverviewPartId == overviewPartId)
                .ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<SpeakingExamResponse?> GetByIdAsync(long id)
        {
            var e = await _ctx.SpeakingExams
                .Include(x => x.Speakings)
                .ThenInclude(s => s.SpeakingQuestions)
                .FirstOrDefaultAsync(x => x.Id == id);
            return e == null ? null : Map(e);
        }
        public async Task<SpeakingExamResponse> CreateAsync(SpeakingExamRequest request)
        {
            var e = new SpeakingExam
            {
                OverviewPartId = request.OverviewPartId,
                Title = request.Title,
                Type = request.Type
            };
            _ctx.SpeakingExams.Add(e);
            await _ctx.SaveChangesAsync();
            return Map(e);
        }
        public async Task<SpeakingExamResponse> UpdateAsync(long id, SpeakingExamRequest request)
        {
            var e = await _ctx.SpeakingExams.FindAsync(id) ?? throw new KeyNotFoundException();
            e.Title = request.Title;
            e.Type = request.Type;
            await _ctx.SaveChangesAsync();
            return Map(e);
        }
        public async Task DeleteAsync(long id)
        {
            var e = await _ctx.SpeakingExams.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.SpeakingExams.Remove(e);
            await _ctx.SaveChangesAsync();
        }
        private SpeakingExamResponse Map(SpeakingExam e) => new()
        {
            Id = e.Id,
            OverviewPartId = e.OverviewPartId ?? 0,
            Title = e.Title,
            Type = e.Type?.ToString(),
            Speakings = e.Speakings?.Select(s => new SpeakingResponse
            {
                Id = s.Id,
                SpeakingExamId = s.SpeakingExamId ?? 0,
                Topic = s.Topic,
                Type = s.Type?.ToString(),
                ImgUrl = s.ImgUrl,
                Passage = s.Passage,
                PassageRomaji = s.PassageRomaji,
                PassageMeaning = s.PassageMeaning,
                Description = s.Description,
                SpeakingQuestions = s.SpeakingQuestions?.Select(q => new SpeakingQuestionResponse
                {
                    Id = q.Id,
                    SpeakingId = q.SpeakingId,
                    Question = q.Question,
                    QuestionRomaji = q.QuestionRomaji,
                    QuestionMeaning = q.QuestionMeaning,
                    Answer = q.Answer,
                    AnswerRomaji = q.AnswerRomaji,
                    AnswerMeaning = q.AnswerMeaning
                }).ToList() ?? new()
            }).ToList() ?? new()
        };
    }
}
