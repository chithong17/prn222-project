using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("GrammarDetail")]
    public class GrammarDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("grammar_id")]
        public long GrammarId { get; set; }

        [ForeignKey("GrammarId")]
        public Grammar Grammar { get; set; } = null!;

        [Column("structure")]
        [MaxLength(500)]
        public string? Structure { get; set; }

        [Column("meaning")]
        [MaxLength(500)]
        public string? Meaning { get; set; }

        [Column("example_sentence", TypeName = "nvarchar(max)")]
        public string? ExampleSentence { get; set; }

        [Column("example_meaning", TypeName = "nvarchar(max)")]
        public string? ExampleMeaning { get; set; }
    }
}
