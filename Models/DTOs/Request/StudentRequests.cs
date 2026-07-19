using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    /// <summary>
    /// DTO cho việc tạo tài khoản sinh viên mới
    /// </summary>
    //public class CreateStudentRequest
    //{
    //    [Required(ErrorMessage = "Email là bắt buộc")]
    //    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    //    public string Email { get; set; } = string.Empty;

    //    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    //    public string FullName { get; set; } = string.Empty;

    //    public string? PhoneNumber { get; set; }
    //    public DateTime? DateOfBirth { get; set; }
    //    public string? Address { get; set; }
    //    public string? StudentCode { get; set; }
    //}

    /// <summary>
    /// DTO cho việc cập nhật thông tin sinh viên
    /// </summary>
    public class UpdateStudentRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? AvatarUrl { get; set; }
    }

    /// <summary>
    /// DTO cho việc thêm sinh viên vào lớp
    /// </summary>
    public class AddStudentToClassRequest
    {
        [Required]
        public Guid StudentId { get; set; }
        [Required]
        public long ClassId { get; set; }
    }
}
