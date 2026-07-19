using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Question")]
    public class Question
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("content", TypeName = "nvarchar(max)")]
        public string? Content { get; set; }

        [Column("category")]
        [MaxLength(100)]
        public string? Category { get; set; }

        [Column("question_type")]
        [MaxLength(100)]
        public string? QuestionType { get; set; }

        [Column("option_a")]
        [MaxLength(500)]
        public string? OptionA { get; set; }

        [Column("option_b")]
        [MaxLength(500)]
        public string? OptionB { get; set; }

        [Column("option_c")]
        [MaxLength(500)]
        public string? OptionC { get; set; }

        [Column("option_d")]
        [MaxLength(500)]
        public string? OptionD { get; set; }

        [Column("correct_answer")]
        [MaxLength(500)]
        public string? CorrectAnswer { get; set; }

        [Column("fill_answer")]
        [MaxLength(500)]
        public string? FillAnswer { get; set; }

        [Column("lesson_part_id")]
        public long? LessonPartId { get; set; }

        [ForeignKey("LessonPartId")]
        public LessonPart? LessonPart { get; set; }

        // Navigation for Many-to-Many with FinalExam
        public ICollection<FinalExam> FinalExams { get; set; } = new HashSet<FinalExam>();

        // Navigation for Many-to-Many with MiddleExam
        public ICollection<MiddleExam> MiddleExams { get; set; } = new HashSet<MiddleExam>();
    }
}
