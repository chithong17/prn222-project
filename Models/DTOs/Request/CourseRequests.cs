using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    public class CourseRequest
    {
        [Required]
        public string CourseName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImgUrl { get; set; }
        public string? Price { get; set; }
        public string? Level { get; set; }
        public string? Code { get; set; }
        public string? Title { get; set; }
        public string? Duration { get; set; }
    }

    public class LessonRequest
    {
        [Required]
        public long CourseId { get; set; }
        public string? LessonTitle { get; set; }
        public string? Description { get; set; }
        public int? OrderIndex { get; set; }
    }

    public class ClassCourseRequest
    {
        [Required]
        public string ClassName { get; set; } = string.Empty;
        [Required]
        public string Semester { get; set; } = string.Empty;
        [Required]
        public long CourseId { get; set; }
        [Required]
        public Guid LecturerId { get; set; }
        public string? GoogleMeetLink { get; set; }
        public string? Schedule { get; set; }
        public string? StudyTime { get; set; }
        public List<ClassScheduleRequest> Schedules { get; set; } = new();
    }

    public class ClassScheduleRequest
    {
        [Range(1, 7)]
        public int DayOfWeek { get; set; }

        [Required]
        public string StartTime { get; set; } = string.Empty;

        [Required]
        public string EndTime { get; set; } = string.Empty;

        public string? Note { get; set; }
    }
}
