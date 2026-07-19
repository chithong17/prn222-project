using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    public class UserRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvtUrl { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Campus { get; set; }
        public string? Expertise { get; set; }
        public string? Bio { get; set; }
        public string? StudentCode { get; set; }
        public List<string>? Roles { get; set; }
    }

    /// <summary>Update profile info — no password needed</summary>
    public class UpdateProfileRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DateOfBirth { get; set; }  // accept string, parse to DateOnly
        public string? Campus { get; set; }
        public string? Expertise { get; set; }
        public string? Bio { get; set; }
        public string? AvtUrl { get; set; }
    }

    /// <summary>Update avatar URL only</summary>
    public class UpdateAvatarRequest
    {
        public string? AvtUrl { get; set; }
    }

    public class ChangePasswordRequest
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class CreateStudentRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StudentCode { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? AvtUrl { get; set; }
        public long? ClassCourseId { get; set; }
    }
}
