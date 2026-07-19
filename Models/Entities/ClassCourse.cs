using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("class_course")]
    public class ClassCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [Column("class_name")]
        [MaxLength(100)]
        public string ClassName { get; set; } = string.Empty;

        [Required]
        [Column("semester")]
        [MaxLength(50)]
        public string Semester { get; set; } = string.Empty;

        [Column("google_meet_link")]
        [MaxLength(500)]
        public string? GoogleMeetLink { get; set; }

        [Column("schedule")]
        [MaxLength(500)]
        public string? Schedule { get; set; }

        [Column("study_time")]
        [MaxLength(200)]
        public string? StudyTime { get; set; }

        [Column("course_id")]
        public long CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Column("lecturer_id")]
        public Guid LecturerId { get; set; }

        [ForeignKey("LecturerId")]
        public Lecturer Lecturer { get; set; } = null!;

        // Navigation
        public ICollection<ClassMaterial> ClassMaterials { get; set; } = new HashSet<ClassMaterial>();
        public ICollection<StudentClass> StudentClasses { get; set; } = new HashSet<StudentClass>();
        public ICollection<ClassSchedule> Schedules { get; set; } = new List<ClassSchedule>();
    }
}
