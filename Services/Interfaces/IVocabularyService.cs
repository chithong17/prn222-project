using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IVocabularyService
    {
        Task<List<VocabularyResponse>> GetAllAsync();
        Task<List<VocabularyResponse>> GetByLessonPartIdAsync(long lessonPartId);
        Task<List<VocabularyResponse>> GetByLessonIdAsync(long lessonId);
        Task<List<VocabularyResponse>> GetByIdsAsync(List<long> ids);
        Task<VocabularyResponse?> GetByIdAsync(long id);
        Task<VocabularyResponse> CreateAsync(VocabularyRequest request);
        Task<VocabularyResponse> UpdateAsync(long id, VocabularyRequest request);
        Task DeleteAsync(long id);
    }
}
