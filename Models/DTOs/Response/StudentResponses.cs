namespace Fapanese.Models.DTOs.Response
{
    /// <summary>
    /// Response cho tạo tài khoản sinh viên
    /// </summary>
    public class CreateStudentAccountResponse
    {
        public Guid StudentId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string TemporaryPassword { get; set; } = string.Empty;
        public bool EmailSent { get; set; }
    }

    /// <summary>
    /// Response cho thông tin sinh viên
    /// </summary>
    public class StudentResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? StudentCode { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<StudentClassResponse>? Classes { get; set; }
    }
}
