namespace Fapanese.Services.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GenerateContentAsync(string prompt, int maxTokens = 500);
        Task<string> GenerateSpeakingQuestionAsync(string topic, string level);
        Task<decimal> GradeSpeakingResponseAsync(string question, string userResponse, string correctAnswer);
        Task<string> ExplainGrammarAsync(string grammar, string example);
        Task<string> GenerateVocabularyExampleAsync(string word, string meaning);
        Task<string> ChatInterviewAsync(string userText);
        Task<string> ExplainExamAsync(string question, string options, string correctAnswer);
    }
}
