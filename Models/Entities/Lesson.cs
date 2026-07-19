using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Lesson")]
    public class Lesson
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column("course_id")]
        public long CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Column("lesson_title")]
        [MaxLength(255)]
        public string? LessonTitle { get; set; }

        [Column("order_index")]
        public int? OrderIndex { get; set; }

        // Navigation
        public ICollection<LessonPart> LessonParts { get; set; } = new HashSet<LessonPart>();
        public ICollection<Progress> Progresses { get; set; } = new HashSet<Progress>();
    }
}
