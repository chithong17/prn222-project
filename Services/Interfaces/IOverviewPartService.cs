using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface IOverviewPartService
    {
        Task<List<OverviewPartResponse>> GetByOverviewIdAsync(long overviewId);
        Task<OverviewPartResponse?> GetByIdAsync(long id);
        Task<OverviewPartResponse> CreateAsync(OverviewPartRequest request);
        Task<OverviewPartResponse> UpdateAsync(long id, OverviewPartRequest request);
        Task DeleteAsync(long id);
    }
}
