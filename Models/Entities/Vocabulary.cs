using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Vocabulary")]
    public class Vocabulary
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("lesson_part_id")]
        public long LessonPartId { get; set; }

        [ForeignKey("LessonPartId")]
        public LessonPart LessonPart { get; set; } = null!;

        [Column("word_kana")]
        [MaxLength(255)]
        public string? WordKana { get; set; }

        [Column("word_kanji")]
        [MaxLength(255)]
        public string? WordKanji { get; set; }

        [Column("romaji")]
        [MaxLength(255)]
        public string? Romaji { get; set; }

        [Column("meaning")]
        [MaxLength(500)]
        public string? Meaning { get; set; }

        [Column("word_type")]
        [MaxLength(100)]
        public string? WordType { get; set; }
    }
}
