using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("SpeakingQuestion")]
    public class SpeakingQuestion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("speaking_id")]
        public long SpeakingId { get; set; }

        [ForeignKey("SpeakingId")]
        public Speaking Speaking { get; set; } = null!;

        [Column("question")]
        [MaxLength(1000)]
        public string? Question { get; set; }

        [Column("question_romaji")]
        [MaxLength(1000)]
        public string? QuestionRomaji { get; set; }

        [Column("question_meaning")]
        [MaxLength(1000)]
        public string? QuestionMeaning { get; set; }

        [Column("answer")]
        [MaxLength(1000)]
        public string? Answer { get; set; }

        [Column("answer_romaji")]
        [MaxLength(1000)]
        public string? AnswerRomaji { get; set; }

        [Column("answer_meaning")]
        [MaxLength(1000)]
        public string? AnswerMeaning { get; set; }
    }
}
