using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    public class SpeakingRequest
    {
        [Required]
        public long SpeakingExamId { get; set; }
        public string? Topic { get; set; }
        public string? Type { get; set; }
        public string? ImgUrl { get; set; }
        public string? Passage { get; set; }
        public string? PassageRomaji { get; set; }
        public string? PassageMeaning { get; set; }
        public string? Description { get; set; }
    }

    public class SpeakingQuestionRequest
    {
        [Required]
        public long SpeakingId { get; set; }
        public string? Question { get; set; }
        public string? QuestionRomaji { get; set; }
        public string? QuestionMeaning { get; set; }
        public string? Answer { get; set; }
        public string? AnswerRomaji { get; set; }
        public string? AnswerMeaning { get; set; }
    }

    public class SpeakingExamRequest
    {
        [Required]
        public long OverviewPartId { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
    }
}
