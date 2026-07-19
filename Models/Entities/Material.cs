using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("material")]
    public class Material
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [MaxLength(255)]
        public string? Title { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? FileUrl { get; set; }

        [MaxLength(100)]
        public string? FileType { get; set; }

        public long? FileSize { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [Column("type")]
        public MaterialType Type { get; set; }

        [Column("lecturer_id")]
        public Guid LecturerId { get; set; }

        [ForeignKey("LecturerId")]
        public Lecturer Lecturer { get; set; } = null!;

        // Navigation
        public ICollection<ClassMaterial> ClassMaterials { get; set; } = new HashSet<ClassMaterial>();
        public ICollection<MaterialSubmission> MaterialSubmissions { get; set; } = new HashSet<MaterialSubmission>();
    }

    public enum MaterialType
    {
        RESOURCE = 1,
        ASSIGNMENT = 2
    }
}
