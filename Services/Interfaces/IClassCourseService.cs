using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
namespace Fapanese.Services.Interfaces
{
    public interface IClassCourseService
    {
        Task<List<ClassCourseResponse>> GetAllAsync(string? search = null);
        Task<List<ClassCourseResponse>> GetByLecturerIdAsync(Guid lecturerId, string? search = null);
        Task<ClassCourseResponse?> GetByIdAsync(long id);
        Task<ClassCourseResponse> CreateAsync(ClassCourseRequest request);
        Task<ClassCourseResponse> UpdateAsync(long id, ClassCourseRequest request);
        Task DeleteAsync(long id);
        Task<List<StudentClassResponse>> GetStudentsAsync(long classId);
        Task AddStudentAsync(long classId, Guid studentId);
        Task<ClassStudentImportResponse> ImportStudentsAsync(long classId, IFormFile file);
        Task RemoveStudentAsync(long classId, Guid studentId);
    }
}
