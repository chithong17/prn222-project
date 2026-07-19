using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface IMiddleExamService
    {
        Task<List<MiddleExamResponse>> GetAllAsync();
        Task<List<MiddleExamResponse>> GetByOverviewPartIdAsync(long overviewPartId);
        Task<MiddleExamResponse?> GetByIdAsync(long id);
        Task<MiddleExamResponse> CreateAsync(MiddleExamRequest request);
        Task<MiddleExamResponse> UpdateAsync(long id, MiddleExamRequest request);
        Task DeleteAsync(long id);
        Task<SubmitQuizResponse> SubmitExamAsync(long examId, List<UserAnswerRequest> answers);
    }
}
