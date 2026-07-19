using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class VocabularyService : IVocabularyService
    {
        private readonly ApplicationDbContext _context;
        public VocabularyService(ApplicationDbContext context) => _context = context;

        public async Task<List<VocabularyResponse>> GetAllAsync()
        {
            var items = await _context.Vocabularies.ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<List<VocabularyResponse>> GetByLessonIdAsync(long lessonId)
        {
            var items = await _context.Vocabularies
                .Include(v => v.LessonPart)
                .Where(v => v.LessonPart != null && v.LessonPart.LessonId == lessonId)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<List<VocabularyResponse>> GetByIdsAsync(List<long> ids)
        {
            var items = await _context.Vocabularies
                .Where(v => ids.Contains(v.Id))
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<List<VocabularyResponse>> GetByLessonPartIdAsync(long lessonPartId)
        {
            var items = await _context.Vocabularies
                .Where(v => v.LessonPartId == lessonPartId)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<VocabularyResponse?> GetByIdAsync(long id)
        {
            var v = await _context.Vocabularies.FindAsync(id);
            return v == null ? null : Map(v);
        }

        public async Task<VocabularyResponse> CreateAsync(VocabularyRequest request)
        {
            var v = new Vocabulary
            {
                LessonPartId = request.LessonPartId,
                WordKana = request.WordKana,
                WordKanji = request.WordKanji,
                Romaji = request.Romaji,
                Meaning = request.Meaning,
                WordType = request.WordType
            };
            _context.Vocabularies.Add(v);
            await _context.SaveChangesAsync();
            return Map(v);
        }

        public async Task<VocabularyResponse> UpdateAsync(long id, VocabularyRequest request)
        {
            var v = await _context.Vocabularies.FindAsync(id)
                ?? throw new KeyNotFoundException();
            v.WordKana = request.WordKana;
            v.WordKanji = request.WordKanji;
            v.Romaji = request.Romaji;
            v.Meaning = request.Meaning;
            v.WordType = request.WordType;
            await _context.SaveChangesAsync();
            return Map(v);
        }

        public async Task DeleteAsync(long id)
        {
            var v = await _context.Vocabularies.FindAsync(id) ?? throw new KeyNotFoundException();
            _context.Vocabularies.Remove(v);
            await _context.SaveChangesAsync();
        }

        private VocabularyResponse Map(Vocabulary v) => new()
        {
            Id = v.Id,
            LessonPartId = v.LessonPartId,
            WordKana = v.WordKana,
            WordKanji = v.WordKanji,
            Romaji = v.Romaji,
            Meaning = v.Meaning,
            WordType = v.WordType
        };
    }
}
