using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface IGrammarService
    {
        Task<List<GrammarResponse>> GetByLessonPartIdAsync(long lessonPartId);
        Task<GrammarResponse?> GetByIdAsync(long id);
        Task<GrammarResponse> CreateAsync(GrammarRequest request);
        Task<GrammarResponse> UpdateAsync(long id, GrammarRequest request);
        Task DeleteAsync(long id);
        Task<GrammarDetailResponse> AddDetailAsync(GrammarDetailRequest request);
        Task<GrammarDetailResponse> UpdateDetailAsync(long detailId, GrammarDetailRequest request);
        Task DeleteDetailAsync(long detailId);
    }
}
