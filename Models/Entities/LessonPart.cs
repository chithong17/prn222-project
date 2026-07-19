using Fapanese.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("LessonPart")]
    public class LessonPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("lesson_id")]
        public long LessonId { get; set; }

        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; } = null!;

        [Column("title")]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Column("type")]
        public LessonPartType? Type { get; set; }

        // Navigation
        public ICollection<LessonSubPart> LessonSubParts { get; set; } = new HashSet<LessonSubPart>();
        public ICollection<Vocabulary> Vocabularies { get; set; } = new HashSet<Vocabulary>();
        public ICollection<Grammar> Grammars { get; set; } = new HashSet<Grammar>();
        public ICollection<Question> Questions { get; set; } = new HashSet<Question>();
    }
}
