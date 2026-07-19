using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("Overview")]
    public class Overview
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("course_id")]
        public long CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Column("overview_title")]
        [MaxLength(255)]
        public string? OverviewTitle { get; set; }

        [Column("description")]
        [MaxLength(500)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<OverviewPart> OverviewParts { get; set; } = new HashSet<OverviewPart>();
    }
}
