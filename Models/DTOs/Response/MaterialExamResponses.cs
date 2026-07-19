namespace Fapanese.Models.DTOs.Response
{
    public class MaterialResponse
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? Type { get; set; }
        public Guid LecturerId { get; set; }
        public string? LecturerName { get; set; }
    }

    public class MaterialSubmissionResponse
    {
        public long Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public long MaterialId { get; set; }
        public string? MaterialTitle { get; set; }
        public long ClassCourseId { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public string? SubmissionText { get; set; }
        public string? SubmissionLink { get; set; }
        public double? Score { get; set; }
        public string? Feedback { get; set; }
        public string? Status { get; set; }
    }

    public class ClassMaterialResponse
    {
        public long ClassCourseId { get; set; }
        public long MaterialId { get; set; }
        public string? MaterialTitle { get; set; }
        public string? MaterialType { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? Deadline { get; set; }
        public bool IsSubmitted { get; set; }
    }

    public class FinalExamResponse
    {
        public long Id { get; set; }
        public long OverviewPartId { get; set; }
        public string? ExamTitle { get; set; }
        public string? Semester { get; set; }
        public string? Type { get; set; }
        public int Year { get; set; }
        public List<QuestionResponse> Questions { get; set; } = new();
    }

    public class MiddleExamResponse
    {
        public long Id { get; set; }
        public long OverviewPartId { get; set; }
        public string? ExamTitle { get; set; }
        public string? Semester { get; set; }
        public string? Type { get; set; }
        public int Year { get; set; }
        public List<QuestionResponse> Questions { get; set; } = new();
    }

    public class StudentClassResponse
    {
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentEmail { get; set; }
        public long ClassCourseId { get; set; }
        public string? ClassName { get; set; }
        public string? Semester { get; set; }
        public string? CourseName { get; set; }
        public string? LecturerName { get; set; }
        public string? GoogleMeetLink { get; set; }
        public string? Schedule { get; set; }
        public string? StudyTime { get; set; }
        public List<ClassScheduleResponse> Schedules { get; set; } = new();
        public DateTime EnrollDate { get; set; }
    }

    public class ExcelUploadResponse
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int FailCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class ErrorResponse
    {
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
