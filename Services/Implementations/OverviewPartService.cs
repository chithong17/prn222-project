using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Models.Enums;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class OverviewPartService : IOverviewPartService
    {
        private readonly ApplicationDbContext _ctx;
        public OverviewPartService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<OverviewPartResponse>> GetByOverviewIdAsync(long overviewId)
        {
            var items = await _ctx.OverviewParts.Where(p => p.OverviewId == overviewId).ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<OverviewPartResponse?> GetByIdAsync(long id)
        {
            var p = await _ctx.OverviewParts.FindAsync(id);
            return p == null ? null : Map(p);
        }
        public async Task<OverviewPartResponse> CreateAsync(OverviewPartRequest request)
        {
            var p = new OverviewPart
            {
                OverviewId = request.OverviewId,
                Title = request.Title,
                Type = ParseType(request.Type)
            };
            _ctx.OverviewParts.Add(p);
            await _ctx.SaveChangesAsync();
            return Map(p);
        }
        public async Task<OverviewPartResponse> UpdateAsync(long id, OverviewPartRequest request)
        {
            var p = await _ctx.OverviewParts.FindAsync(id) ?? throw new KeyNotFoundException();
            p.Title = request.Title;
            p.Type = ParseType(request.Type);
            await _ctx.SaveChangesAsync();
            return Map(p);
        }
        public async Task DeleteAsync(long id)
        {
            var p = await _ctx.OverviewParts.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.OverviewParts.Remove(p);
            await _ctx.SaveChangesAsync();
        }
        private static OverviewPartType? ParseType(string? type)
        {
            if (string.IsNullOrWhiteSpace(type)) return null;
            return Enum.TryParse<OverviewPartType>(type, true, out var t) ? t : null;
        }
        private OverviewPartResponse Map(OverviewPart p) => new()
        {
            Id = p.Id,
            OverviewId = p.OverviewId,
            Title = p.Title,
            Type = p.Type?.ToString()
        };
    }
}
