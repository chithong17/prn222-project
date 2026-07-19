namespace Fapanese.Models.DTOs.Response
{
    public class SpeakingResponse
    {
        public long Id { get; set; }
        public long SpeakingExamId { get; set; }
        public string? Topic { get; set; }
        public string? Type { get; set; }
        public string? ImgUrl { get; set; }
        public string? Passage { get; set; }
        public string? PassageRomaji { get; set; }
        public string? PassageMeaning { get; set; }
        public string? Description { get; set; }
        public List<SpeakingQuestionResponse> SpeakingQuestions { get; set; } = new();
    }

    public class SpeakingQuestionResponse
    {
        public long Id { get; set; }
        public long SpeakingId { get; set; }
        public string? Question { get; set; }
        public string? QuestionRomaji { get; set; }
        public string? QuestionMeaning { get; set; }
        public string? Answer { get; set; }
        public string? AnswerRomaji { get; set; }
        public string? AnswerMeaning { get; set; }
    }

    public class SpeakingExamResponse
    {
        public long Id { get; set; }
        public long OverviewPartId { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public List<SpeakingResponse> Speakings { get; set; } = new();
    }

    public class GradingSpeakingTestResponse
    {
        public string? RecognizedText { get; set; }
        public double Score { get; set; }
        public string? Feedback { get; set; }
    }

    public class SpeakingTestResponse
    {
        public long SpeakingExamId { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public List<SpeakingTestItemResponse> Items { get; set; } = new();
    }

    public class SpeakingTestItemResponse
    {
        public long SpeakingId { get; set; }
        public string? Topic { get; set; }
        public string? ImgUrl { get; set; }
        public string? Passage { get; set; }
        public List<SpeakingTestQuestionResponse> Questions { get; set; } = new();
    }

    public class SpeakingTestQuestionResponse
    {
        public long Id { get; set; }
        public string? Question { get; set; }
        public string? QuestionRomaji { get; set; }
        public string? QuestionMeaning { get; set; }
    }
}
