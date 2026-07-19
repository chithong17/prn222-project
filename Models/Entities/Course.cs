using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("course")]
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [Column("course_name")]
        [MaxLength(255)]
        public string CourseName { get; set; } = string.Empty;

        [Column("description", TypeName = "nvarchar(max)")]
        public string? Description { get; set; }

        [Column("imgUrl")]
        [MaxLength(500)]
        public string? ImgUrl { get; set; }

        [Column("price")]
        [MaxLength(50)]
        public string? Price { get; set; }

        [Column("level")]
        [MaxLength(50)]
        public string? Level { get; set; }

        [Column("code")]
        [MaxLength(50)]
        public string? Code { get; set; }

        [Column("title")]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Column("duration")]
        [MaxLength(50)]
        public string? Duration { get; set; }

        // Navigation
        public ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
        public ICollection<Overview> Overviews { get; set; } = new HashSet<Overview>();
        public ICollection<ClassCourse> ClassCourses { get; set; } = new HashSet<ClassCourse>();
        public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
    }
}
