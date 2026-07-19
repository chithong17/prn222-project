namespace Fapanese.Models.DTOs.Response
{
    public class VocabularyResponse
    {
        public long Id { get; set; }
        public long LessonPartId { get; set; }
        public string? WordKana { get; set; }
        public string? WordKanji { get; set; }
        public string? Romaji { get; set; }
        public string? Meaning { get; set; }
        public string? WordType { get; set; }
    }

    public class GrammarResponse
    {
        public long Id { get; set; }
        public long LessonPartId { get; set; }
        public string? Title { get; set; }
        public string? Explanation { get; set; }
        public List<GrammarDetailResponse> GrammarDetails { get; set; } = new();
    }

    public class GrammarDetailResponse
    {
        public long Id { get; set; }
        public long GrammarId { get; set; }
        public string? Structure { get; set; }
        public string? Meaning { get; set; }
        public string? ExampleSentence { get; set; }
        public string? ExampleMeaning { get; set; }
    }

    public class QuestionResponse
    {
        public long Id { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; }
        public string? QuestionType { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? FillAnswer { get; set; }
        public long? LessonPartId { get; set; }
    }

    public class QuestionCheckResponse
    {
        public long Id { get; set; }
        public bool IsCorrect { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? UserAnswer { get; set; }
    }

    public class SubmitQuizResponse
    {
        public int TotalQuestions { get; set; }
        public int CorrectCount { get; set; }
        public double Score { get; set; }
        public List<QuestionCheckResponse> Details { get; set; } = new();
    }

    public class OverviewResponse
    {
        public long Id { get; set; }
        public long CourseId { get; set; }
        public string? OverviewTitle { get; set; }
        public string? Description { get; set; }
        public List<OverviewPartResponse> OverviewParts { get; set; } = new();
    }

    public class OverviewPartResponse
    {
        public long Id { get; set; }
        public long OverviewId { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
    }
}
