using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("SpeakingExam")]
    public class SpeakingExam
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("overview_part_id")]
        public long? OverviewPartId { get; set; }

        [ForeignKey("OverviewPartId")]
        public OverviewPart? OverviewPart { get; set; }

        [Column("title")]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Column("type")]
        [MaxLength(100)]
        public string? Type { get; set; }

        // Navigation
        public ICollection<Speaking> Speakings { get; set; } = new HashSet<Speaking>();
    }
}
