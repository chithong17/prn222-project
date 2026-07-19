using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;

namespace Fapanese.Services.Interfaces
{
    /// <summary>
    /// Interface cho Student Service
    /// Quản lý các chức năng liên quan đến sinh viên
    /// </summary>
    public interface IStudentService
    {
        // ── CRUD Operations ──────────────────────────────────────────
        Task<ApiResponse<CreateStudentAccountResponse>> CreateStudentAsync(CreateStudentRequest request);
        Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(Guid studentId);
        Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email);
        Task<ApiResponse<List<StudentResponse>>> GetAllStudentsAsync();
        Task<ApiResponse<StudentResponse>> UpdateStudentAsync(Guid studentId, UpdateStudentRequest request);
        Task<ApiResponse<bool>> DeleteStudentAsync(Guid studentId);

        // ── Class Management ─────────────────────────────────────────
        Task<ApiResponse<List<StudentClassResponse>>> GetClassesByStudentAsync(Guid studentId);
        Task<ApiResponse<bool>> EnrollStudentInClassAsync(Guid studentId, long classId);
        Task<ApiResponse<bool>> RemoveStudentFromClassAsync(Guid studentId, long classId);

        // ── Statistics & Progress ────────────────────────────────────
        Task<ApiResponse<object>> GetStudentStatisticsAsync(Guid studentId);
        Task<ApiResponse<List<MaterialSubmissionResponse>>> GetStudentSubmissionsAsync(Guid studentId);
    }
}
