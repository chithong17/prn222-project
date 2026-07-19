using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("MiddleExam")]
    public class MiddleExam
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("overview_part_id")]
        public long? OverviewPartId { get; set; }

        [ForeignKey("OverviewPartId")]
        public OverviewPart? OverviewPart { get; set; }

        [Column("exam_title")]
        [MaxLength(255)]
        public string? ExamTitle { get; set; }

        [Column("semester")]
        [MaxLength(50)]
        public string? Semester { get; set; }

        [Column("type")]
        [MaxLength(50)]
        public string? Type { get; set; }

        [Column("year")]
        public int Year { get; set; }

        // Many-to-Many with Question via MiddleExamQuestion join table
        public ICollection<Question> Questions { get; set; } = new HashSet<Question>();
    }
}
