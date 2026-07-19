using Fapanese.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("OverviewPart")]
    public class OverviewPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("overview_id")]
        public long OverviewId { get; set; }

        [ForeignKey("OverviewId")]
        public Overview Overview { get; set; } = null!;

        [Column("title")]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Column("type")]
        public OverviewPartType? Type { get; set; }

        // Navigation
        public ICollection<SpeakingExam> SpeakingExams { get; set; } = new HashSet<SpeakingExam>();
        public ICollection<FinalExam> FinalExams { get; set; } = new HashSet<FinalExam>();
        public ICollection<MiddleExam> MiddleExams { get; set; } = new HashSet<MiddleExam>();
    }
}
