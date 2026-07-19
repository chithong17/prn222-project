using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface ILessonService
    {
        Task<List<LessonResponse>> GetByCourseIdAsync(long courseId);
        Task<LessonResponse?> GetByIdAsync(long id);
        Task<LessonResponse> CreateAsync(LessonRequest request);
        Task<LessonResponse> UpdateAsync(long id, LessonRequest request);
        Task DeleteAsync(long id);
        Task<List<LessonResponse>> GetByCourseCodeAsync(string courseCode);
    }
}
