using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class OverviewService : IOverviewService
    {
        private readonly ApplicationDbContext _ctx;
        public OverviewService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<OverviewResponse>> GetByCourseIdAsync(long courseId)
        {
            var items = await _ctx.Overviews.Include(o => o.OverviewParts).Where(o => o.CourseId == courseId).ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<OverviewResponse?> GetByIdAsync(long id)
        {
            var o = await _ctx.Overviews.Include(x => x.OverviewParts).FirstOrDefaultAsync(x => x.Id == id);
            return o == null ? null : Map(o);
        }
        public async Task<OverviewResponse> CreateAsync(OverviewRequest request)
        {
            var o = new Overview { CourseId = request.CourseId, OverviewTitle = request.OverviewTitle, Description = request.Description };
            _ctx.Overviews.Add(o);
            await _ctx.SaveChangesAsync();
            return Map(o);
        }
        public async Task<OverviewResponse> UpdateAsync(long id, OverviewRequest request)
        {
            var o = await _ctx.Overviews.FindAsync(id) ?? throw new KeyNotFoundException();
            o.OverviewTitle = request.OverviewTitle;
            o.Description = request.Description;
            await _ctx.SaveChangesAsync();
            return Map(o);
        }
        public async Task DeleteAsync(long id)
        {
            var o = await _ctx.Overviews.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.Overviews.Remove(o);
            await _ctx.SaveChangesAsync();
        }
        private OverviewResponse Map(Overview o) => new()
        {
            Id = o.Id,
            CourseId = o.CourseId,
            OverviewTitle = o.OverviewTitle,
            Description = o.Description,
            OverviewParts = o.OverviewParts?.Select(p => new OverviewPartResponse
            {
                Id = p.Id,
                OverviewId = p.OverviewId,
                Title = p.Title,
                Type = p.Type?.ToString()
            }).ToList() ?? new()
        };
    }
}
