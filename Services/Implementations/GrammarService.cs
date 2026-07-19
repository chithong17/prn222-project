using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class GrammarService : IGrammarService
    {
        private readonly ApplicationDbContext _context;
        public GrammarService(ApplicationDbContext context) => _context = context;

        public async Task<List<GrammarResponse>> GetByLessonPartIdAsync(long lessonPartId)
        {
            var items = await _context.Grammars
                .Include(g => g.GrammarDetails)
                .Where(g => g.LessonPartId == lessonPartId)
                .ToListAsync();
            return items.Select(Map).ToList();
        }

        public async Task<GrammarResponse?> GetByIdAsync(long id)
        {
            var g = await _context.Grammars
                .Include(x => x.GrammarDetails)
                .FirstOrDefaultAsync(x => x.Id == id);
            return g == null ? null : Map(g);
        }

        public async Task<GrammarResponse> CreateAsync(GrammarRequest request)
        {
            var g = new Grammar
            {
                LessonPartId = request.LessonPartId,
                Title = request.Title,
                Explanation = request.Explanation
            };
            _context.Grammars.Add(g);
            await _context.SaveChangesAsync();
            return Map(g);
        }

        public async Task<GrammarResponse> UpdateAsync(long id, GrammarRequest request)
        {
            var g = await _context.Grammars.FindAsync(id) ?? throw new KeyNotFoundException();
            g.Title = request.Title;
            g.Explanation = request.Explanation;
            await _context.SaveChangesAsync();
            return Map(g);
        }

        public async Task DeleteAsync(long id)
        {
            var g = await _context.Grammars.FindAsync(id) ?? throw new KeyNotFoundException();
            _context.Grammars.Remove(g);
            await _context.SaveChangesAsync();
        }

        public async Task<GrammarDetailResponse> AddDetailAsync(GrammarDetailRequest request)
        {
            var d = new GrammarDetail
            {
                GrammarId = request.GrammarId,
                Structure = request.Structure,
                Meaning = request.Meaning,
                ExampleSentence = request.ExampleSentence,
                ExampleMeaning = request.ExampleMeaning
            };
            _context.GrammarDetails.Add(d);
            await _context.SaveChangesAsync();
            return MapDetail(d);
        }

        public async Task<GrammarDetailResponse> UpdateDetailAsync(long detailId, GrammarDetailRequest request)
        {
            var d = await _context.GrammarDetails.FindAsync(detailId) ?? throw new KeyNotFoundException();
            d.Structure = request.Structure;
            d.Meaning = request.Meaning;
            d.ExampleSentence = request.ExampleSentence;
            d.ExampleMeaning = request.ExampleMeaning;
            await _context.SaveChangesAsync();
            return MapDetail(d);
        }

        public async Task DeleteDetailAsync(long detailId)
        {
            var d = await _context.GrammarDetails.FindAsync(detailId) ?? throw new KeyNotFoundException();
            _context.GrammarDetails.Remove(d);
            await _context.SaveChangesAsync();
        }

        private GrammarResponse Map(Grammar g) => new()
        {
            Id = g.Id,
            LessonPartId = g.LessonPartId,
            Title = g.Title,
            Explanation = g.Explanation,
            GrammarDetails = g.GrammarDetails?.Select(MapDetail).ToList() ?? new()
        };

        private GrammarDetailResponse MapDetail(GrammarDetail d) => new()
        {
            Id = d.Id,
            GrammarId = d.GrammarId,
            Structure = d.Structure,
            Meaning = d.Meaning,
            ExampleSentence = d.ExampleSentence,
            ExampleMeaning = d.ExampleMeaning
        };
    }
}
