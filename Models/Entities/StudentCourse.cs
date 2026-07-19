using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("student_course")]
    public class StudentCourse
    {
        [Key, Column("student_id", Order = 0)]
        public Guid StudentId { get; set; }

        [Key, Column("course_id", Order = 1)]
        public long CourseId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Column("enroll_date")]
        public DateTime EnrollDate { get; set; } = DateTime.UtcNow;
    }
}
