using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface IOverviewService
    {
        Task<List<OverviewResponse>> GetByCourseIdAsync(long courseId);
        Task<OverviewResponse?> GetByIdAsync(long id);
        Task<OverviewResponse> CreateAsync(OverviewRequest request);
        Task<OverviewResponse> UpdateAsync(long id, OverviewRequest request);
        Task DeleteAsync(long id);
    }
}
