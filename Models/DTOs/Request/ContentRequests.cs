using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    public class VocabularyRequest
    {
        [Required]
        public long LessonPartId { get; set; }
        public string? WordKana { get; set; }
        public string? WordKanji { get; set; }
        public string? Romaji { get; set; }
        public string? Meaning { get; set; }
        public string? WordType { get; set; }
    }

    public class GrammarRequest
    {
        [Required]
        public long LessonPartId { get; set; }
        public string? Title { get; set; }
        public string? Explanation { get; set; }
    }

    public class GrammarDetailRequest
    {
        [Required]
        public long GrammarId { get; set; }
        public string? Structure { get; set; }
        public string? Meaning { get; set; }
        public string? ExampleSentence { get; set; }
        public string? ExampleMeaning { get; set; }
    }

    public class QuestionRequest
    {
        public long? LessonPartId { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; }
        public string? QuestionType { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? FillAnswer { get; set; }
    }

    public class OverviewRequest
    {
        [Required]
        public long CourseId { get; set; }
        public string? OverviewTitle { get; set; }
        public string? Description { get; set; }
    }

    public class OverviewPartRequest
    {
        [Required]
        public long OverviewId { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
    }
}
