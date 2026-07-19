using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface ISpeakingService
    {
        Task<List<SpeakingResponse>> GetByExamIdAsync(long speakingExamId);
        Task<List<SpeakingResponse>> GetByExamIdAndTypeAsync(long speakingExamId, string type);
        Task<List<SpeakingResponse>> GetByOverviewPartIdAndTypeAsync(long overviewPartId, string type);
        Task<SpeakingResponse?> GetByIdAsync(long id);
        Task<SpeakingResponse> CreateAsync(SpeakingRequest request);
        Task<SpeakingResponse> UpdateAsync(long id, SpeakingRequest request);
        Task DeleteAsync(long id);
    }
}
