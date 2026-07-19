using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    /// <summary>
    /// DTO cho việc import câu hỏi từ Excel
    /// </summary>
    public class ExcelUploadRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;
        
        public long? LessonPartId { get; set; }
        public string? Category { get; set; }
    }

    /// <summary>
    /// DTO cho việc giải thích đáp án bài thi
    /// </summary>
    public class ExplainExamRequest
    {
        [Required]
        public long ExamId { get; set; }
        
        [Required]
        public long QuestionId { get; set; }
        
        public string? UserAnswer { get; set; }
    }

    /// <summary>
    /// DTO cho câu trả lời của user trong bài thi
    /// </summary>
    public class UserAnswerRequest
    {
        [Required]
        public long QuestionId { get; set; }
        
        public string? Answer { get; set; }
    }

    /// <summary>
    /// DTO cho việc submit quiz/exam
    /// </summary>
    public class SubmitQuizRequest
    {
        [Required]
        public long ExamId { get; set; }
        
        [Required]
        public Guid StudentId { get; set; }
        
        [Required]
        public List<UserAnswerRequest> Answers { get; set; } = new();
    }

    /// <summary>
    /// DTO cho việc chấm điểm bài thi speaking
    /// </summary>
    public class GradingSpeakingTestRequest
    {
        [Required]
        public long SpeakingExamId { get; set; }
        
        [Required]
        public Guid StudentId { get; set; }
        
        [Required]
        public List<SpeakingQuestionGradeRequest> QuestionGrades { get; set; } = new();
    }

    public class SpeakingQuestionGradeRequest
    {
        [Required]
        public long QuestionId { get; set; }
        
        [Range(0, 100)]
        public int Grade { get; set; }
        
        public string? AudioUrl { get; set; }
        public string? Feedback { get; set; }
    }
}
