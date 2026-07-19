using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Grammar")]
    public class Grammar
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

        [Column("explanation", TypeName = "nvarchar(max)")]
        public string? Explanation { get; set; }

        // Navigation
        public ICollection<GrammarDetail> GrammarDetails { get; set; } = new HashSet<GrammarDetail>();
    }
}
