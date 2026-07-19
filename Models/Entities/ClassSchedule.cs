using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("class_schedule")]
    public class ClassSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("class_course_id")]
        public long ClassCourseId { get; set; }

        [Column("day_of_week")]
        public int DayOfWeek { get; set; }

        [Column("start_time")]
        public TimeSpan StartTime { get; set; }

        [Column("end_time")]
        public TimeSpan EndTime { get; set; }

        [Column("note")]
        [MaxLength(300)]
        public string? Note { get; set; }

        [ForeignKey("ClassCourseId")]
        public ClassCourse ClassCourse { get; set; } = null!;
    }
}
