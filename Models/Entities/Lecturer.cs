using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("lecturers")]
    public class Lecturer
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(255)]
        public string? Expertise { get; set; }

        [MaxLength(500)]
        public string? AvtUrl { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? Bio { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        // One-to-One with User
        [ForeignKey("Id")]
        public User User { get; set; } = null!;

        // Navigation
        public ICollection<ClassCourse> ClassCourses { get; set; } = new HashSet<ClassCourse>();
        public ICollection<Material> Materials { get; set; } = new HashSet<Material>();
    }
}
