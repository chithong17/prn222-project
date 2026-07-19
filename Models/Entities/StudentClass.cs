using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("student_class")]
    public class StudentClass
    {
        [Key, Column("student_id", Order = 0)]
        public Guid StudentId { get; set; }

        [Key, Column("class_course_id", Order = 1)]
        public long ClassCourseId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [ForeignKey("ClassCourseId")]
        public ClassCourse ClassCourse { get; set; } = null!;

        [Column("enroll_date")]
        public DateTime EnrollDate { get; set; } = DateTime.UtcNow;
    }
}
