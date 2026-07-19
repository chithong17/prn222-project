using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    public class MaterialRequest
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public string Type { get; set; } = "RESOURCE";
        public Guid LecturerId { get; set; }
    }

    public class MaterialSubmissionRequest
    {
        [Required]
        public Guid StudentId { get; set; }
        [Required]
        public long MaterialId { get; set; }
        [Required]
        public long ClassCourseId { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public string? SubmissionText { get; set; }
        public string? SubmissionLink { get; set; }
    }

    public class MaterialSubmissionGradeRequest
    {
        public double Score { get; set; }
        public string? Feedback { get; set; }
    }

    public class UpdateDeadlineRequest
    {
        public DateTime? Deadline { get; set; }
    }

    public class FinalExamRequest
    {
        [Required]
        public long OverviewPartId { get; set; }
        public string? ExamTitle { get; set; }
        public string? Semester { get; set; }
        public string? Type { get; set; }
        public int Year { get; set; }
        public List<long> QuestionIds { get; set; } = new();
    }

    public class MiddleExamRequest
    {
        [Required]
        public long OverviewPartId { get; set; }
        public string? ExamTitle { get; set; }
        public string? Semester { get; set; }
        public string? Type { get; set; }
        public int Year { get; set; }
        public List<long> QuestionIds { get; set; } = new();
    }

    //public class UserAnswerRequest
    //{
    //    public long QuestionId { get; set; }
    //    public string? Answer { get; set; }
    //}

    //public class ExplainExamRequest
    //{
    //    public string? Prompt { get; set; }
    //}
}
