using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;

namespace Fapanese.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponse>> GetAllAsync();
        Task<CourseResponse?> GetByIdAsync(long id);
        Task<CourseResponse?> GetByCodeAsync(string code);
        Task<CourseResponse> CreateAsync(CourseRequest request);
        Task<CourseResponse> UpdateAsync(long id, CourseRequest request);
        Task DeleteAsync(long id);
    }
}
