using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface IFinalExamService
    {
        Task<List<FinalExamResponse>> GetAllAsync();
        Task<List<FinalExamResponse>> GetByOverviewPartIdAsync(long overviewPartId);
        Task<FinalExamResponse?> GetByIdAsync(long id);
        Task<FinalExamResponse> CreateAsync(FinalExamRequest request);
        Task<FinalExamResponse> UpdateAsync(long id, FinalExamRequest request);
        Task DeleteAsync(long id);
        Task<SubmitQuizResponse> SubmitExamAsync(long examId, List<UserAnswerRequest> answers);
    }
}
