using Fapanese.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("LessonSubPart")]
    public class LessonSubPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("lesson_part_id")]
        public long LessonPartId { get; set; }

        [ForeignKey("LessonPartId")]
        public LessonPart LessonPart { get; set; } = null!;

        [Column("title")]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Column("type")]
        public LessonSubPartType? Type { get; set; }
    }
}
