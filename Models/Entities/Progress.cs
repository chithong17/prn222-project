using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("progress")]
    public class Progress
    {
        [Key, Column("student_id", Order = 0)]
        public Guid StudentId { get; set; }

        [Key, Column("lesson_id", Order = 1)]
        public long LessonId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; } = null!;

        [Column("percent_complete")]
        public int PercentComplete { get; set; } = 0;

        [Column("last_accessed")]
        public DateTime? LastAccessed { get; set; }
    }
}
