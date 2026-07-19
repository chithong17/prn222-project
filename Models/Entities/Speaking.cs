using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Speaking")]
    public class Speaking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("speaking_exam_id")]
        public long? SpeakingExamId { get; set; }

        [ForeignKey("SpeakingExamId")]
        public SpeakingExam? SpeakingExam { get; set; }

        [Column("topic")]
        [MaxLength(500)]
        public string? Topic { get; set; }

        [Column("type")]
        [MaxLength(100)]
        public string? Type { get; set; }

        [Column("img_url")]
        [MaxLength(500)]
        public string? ImgUrl { get; set; }

        [Column("passage", TypeName = "nvarchar(max)")]
        public string? Passage { get; set; }

        [Column("passage_romaji", TypeName = "nvarchar(max)")]
        public string? PassageRomaji { get; set; }

        [Column("passage_meaning", TypeName = "nvarchar(max)")]
        public string? PassageMeaning { get; set; }

        [Column("description", TypeName = "nvarchar(max)")]
        public string? Description { get; set; }

        // Navigation
        public ICollection<SpeakingQuestion> SpeakingQuestions { get; set; } = new HashSet<SpeakingQuestion>();
    }
}
