using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Microsoft.AspNetCore.Http;
namespace Fapanese.Services.Interfaces
{
    public interface IMaterialService
    {
        Task<List<MaterialResponse>> GetByLecturerIdAsync(Guid lecturerId);
        Task<MaterialResponse?> GetByIdAsync(long id);
        Task<MaterialResponse> CreateAsync(MaterialRequest request);
        Task<MaterialResponse> UpdateAsync(long id, MaterialRequest request);
        Task DeleteAsync(long id);
        Task<List<ClassMaterialResponse>> GetByClassCourseIdAsync(long classCourseId, Guid? studentId);
        Task AssignToClassAsync(long classCourseId, long materialId, DateTime? deadline);
        Task UnassignFromClassAsync(long classCourseId, long materialId);
        Task<List<MaterialResponse>> GetAvailableForClassAsync(long classCourseId);
    }
}
