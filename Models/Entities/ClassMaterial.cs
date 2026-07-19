using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("class_material")]
    public class ClassMaterial
    {
        [Key, Column("class_course_id", Order = 0)]
        public long ClassCourseId { get; set; }

        [Key, Column("material_id", Order = 1)]
        public long MaterialId { get; set; }

        [ForeignKey("ClassCourseId")]
        public ClassCourse ClassCourse { get; set; } = null!;

        [ForeignKey("MaterialId")]
        public Material Material { get; set; } = null!;

        public DateTime? AssignedAt { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
