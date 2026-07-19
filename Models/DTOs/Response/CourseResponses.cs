namespace Fapanese.Models.DTOs.Response
{
    public class CourseResponse
    {
        public long Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImgUrl { get; set; }
        public string? Price { get; set; }
        public string? Level { get; set; }
        public string? Code { get; set; }
        public string? Title { get; set; }
        public string? Duration { get; set; }
        public int LessonCount { get; set; }
        public int OverviewCount { get; set; }
    }

    public class LessonResponse
    {
        public long Id { get; set; }
        public string? LessonTitle { get; set; }
        public string? Description { get; set; }
        public int? OrderIndex { get; set; }
        public long CourseId { get; set; }
        public List<LessonPartSimpleResponse> LessonParts { get; set; } = new();
    }

    public class LessonPartSimpleResponse
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
    }

    public class ClassCourseResponse
    {
        public long Id { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public long CourseId { get; set; }
        public string? CourseName { get; set; }
        public Guid LecturerId { get; set; }
        public string? LecturerName { get; set; }
        public string? GoogleMeetLink { get; set; }
        public string? Schedule { get; set; }
        public string? StudyTime { get; set; }
        public List<ClassScheduleResponse> Schedules { get; set; } = new();
        public int StudentCount { get; set; }
    }

    public class ClassScheduleResponse
    {
        public long Id { get; set; }
        public int DayOfWeek { get; set; }
        public string DayLabel { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string TimeRange { get; set; } = string.Empty;
        public string? Note { get; set; }
    }

    public class ClassStudentImportItemResponse
    {
        public int RowNumber { get; set; }
        public string Identifier { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class ClassStudentImportResponse
    {
        public int TotalRowsProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<ClassStudentImportItemResponse> Items { get; set; } = new();
    }

    public class NotificationResponse
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Link { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
