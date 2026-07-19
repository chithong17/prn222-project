using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("students")]
    public class Student
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(500)]
        public string? AvtUrl { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string? StudentCode { get; set; }

        [MaxLength(100)]
        public string? Campus { get; set; }

        // One-to-One with User
        [ForeignKey("Id")]
        public User User { get; set; } = null!;

        // Navigation
        public ICollection<StudentClass> StudentClasses { get; set; } = new HashSet<StudentClass>();
        public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
        public ICollection<Progress> Progresses { get; set; } = new HashSet<Progress>();
        public ICollection<MaterialSubmission> MaterialSubmissions { get; set; } = new HashSet<MaterialSubmission>();
    }
}
