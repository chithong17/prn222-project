using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class SpeakingService : ISpeakingService
    {
        private readonly ApplicationDbContext _ctx;
        public SpeakingService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<SpeakingResponse>> GetByExamIdAsync(long speakingExamId)
        {
            var items = await _ctx.Speakings.Include(s => s.SpeakingQuestions).Where(s => s.SpeakingExamId == speakingExamId).ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<List<SpeakingResponse>> GetByExamIdAndTypeAsync(long speakingExamId, string type)
        {
            var normalizedType = NormalizeType(type);
            var items = await _ctx.Speakings
                .Include(s => s.SpeakingQuestions)
                .Where(s => s.SpeakingExamId == speakingExamId)
                .ToListAsync();

            return items
                .Where(s => NormalizeType(s.Type) == normalizedType)
                .Select(Map)
                .ToList();
        }
        public async Task<List<SpeakingResponse>> GetByOverviewPartIdAndTypeAsync(long overviewPartId, string type)
        {
            var normalizedType = NormalizeType(type);
            var items = await _ctx.Speakings
                .Include(s => s.SpeakingQuestions)
                .Include(s => s.SpeakingExam)
                .Where(s => s.SpeakingExam != null && s.SpeakingExam.OverviewPartId == overviewPartId)
                .ToListAsync();

            return items
                .Where(s => NormalizeType(s.Type) == normalizedType)
                .Select(Map)
                .ToList();
        }
        public async Task<SpeakingResponse?> GetByIdAsync(long id)
        {
            var s = await _ctx.Speakings.Include(x => x.SpeakingQuestions).FirstOrDefaultAsync(x => x.Id == id);
            return s == null ? null : Map(s);
        }
        public async Task<SpeakingResponse> CreateAsync(SpeakingRequest request)
        {
            var s = new Speaking
            {
                SpeakingExamId = request.SpeakingExamId,
                Topic = request.Topic,
                Type = request.Type,
                ImgUrl = request.ImgUrl,
                Passage = request.Passage,
                PassageRomaji = request.PassageRomaji,
                PassageMeaning = request.PassageMeaning,
                Description = request.Description
            };
            _ctx.Speakings.Add(s);
            await _ctx.SaveChangesAsync();
            return Map(s);
        }
        public async Task<SpeakingResponse> UpdateAsync(long id, SpeakingRequest request)
        {
            var s = await _ctx.Speakings.FindAsync(id) ?? throw new KeyNotFoundException();
            s.Topic = request.Topic;
            s.Type = request.Type;
            s.ImgUrl = request.ImgUrl;
            s.Passage = request.Passage;
            s.PassageRomaji = request.PassageRomaji;
            s.PassageMeaning = request.PassageMeaning;
            s.Description = request.Description;
            await _ctx.SaveChangesAsync();
            return Map(s);
        }
        public async Task DeleteAsync(long id)
        {
            var s = await _ctx.Speakings.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.Speakings.Remove(s);
            await _ctx.SaveChangesAsync();
        }
        private static string NormalizeType(string? type) => (type ?? string.Empty).Trim().ToUpperInvariant();
        private SpeakingResponse Map(Speaking s) => new()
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
        };
    }
}
