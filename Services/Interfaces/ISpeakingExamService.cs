using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface ISpeakingExamService
    {
        Task<List<SpeakingExamResponse>> GetByOverviewPartIdAsync(long overviewPartId);
        Task<SpeakingExamResponse?> GetByIdAsync(long id);
        Task<SpeakingExamResponse> CreateAsync(SpeakingExamRequest request);
        Task<SpeakingExamResponse> UpdateAsync(long id, SpeakingExamRequest request);
        Task DeleteAsync(long id);
    }
}
