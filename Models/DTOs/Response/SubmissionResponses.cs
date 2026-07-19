namespace Fapanese.Models.DTOs.Response
{


    public class QuestionResultResponse
    {
        public long QuestionId { get; set; }
        public string QuestionContent { get; set; } = string.Empty;
        public string UserAnswer { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public string? Explanation { get; set; }
    }

    public class SpeakingQuestionGradeResponse
    {
        public long QuestionId { get; set; }
        public string QuestionContent { get; set; } = string.Empty;
        public int Grade { get; set; }
        public string? AudioUrl { get; set; }
        public string? Feedback { get; set; }
    }

}
