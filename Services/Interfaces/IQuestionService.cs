using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<List<QuestionResponse>> GetByLessonIdAsync(long lessonId);
        Task<List<QuestionResponse>> GetByLessonAndCategoryAsync(long lessonId, string category);
        Task<List<QuestionResponse>> GetByLessonPartIdAsync(long lessonPartId);
        Task<QuestionResponse?> GetByIdAsync(long id);
        Task<QuestionResponse> CreateAsync(QuestionRequest request);
        Task<QuestionResponse> UpdateAsync(long id, QuestionRequest request);
        Task DeleteAsync(long id);
        Task<SubmitQuizResponse> SubmitQuizAsync(long lessonPartId, List<UserAnswerRequest> answers);
    }
}
