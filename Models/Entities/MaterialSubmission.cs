using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("material_submission")]
    public class MaterialSubmission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("student_id")]
        public Guid StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [Column("material_id")]
        public long MaterialId { get; set; }

        [ForeignKey("MaterialId")]
        public Material Material { get; set; } = null!;

        [Column("class_course_id")]
        public long ClassCourseId { get; set; }

        [ForeignKey("ClassCourseId")]
        public ClassCourse ClassCourse { get; set; } = null!;

        public DateTime? SubmittedAt { get; set; }

        [MaxLength(500)]
        public string? FileUrl { get; set; }

        [MaxLength(100)]
        public string? FileType { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? SubmissionText { get; set; }

        [MaxLength(500)]
        public string? SubmissionLink { get; set; }

        public double? Score { get; set; }

        [MaxLength(1000)]
        public string? Feedback { get; set; }

        [Column("status")]
        public SubmissionStatus Status { get; set; } = SubmissionStatus.PENDING;
    }

    public enum SubmissionStatus
    {
        PENDING,
        SUBMITTED,
        GRADED
    }
}
