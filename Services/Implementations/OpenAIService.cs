using Fapanese.Services.Interfaces;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Fapanese.Services.Implementations
{
    public class OpenAIService : IOpenAIService
    {
        private readonly string _provider;
        private readonly string _endpoint;
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private readonly ILogger<OpenAIService> _logger;

        public OpenAIService(IConfiguration config, HttpClient httpClient, ILogger<OpenAIService> logger)
        {
            var groqKey = FirstConfigured(
                config["Groq:ApiKey"],
                config["GROQ_API_KEY"],
                Environment.GetEnvironmentVariable("Groq__ApiKey"),
                Environment.GetEnvironmentVariable("GROQ_API_KEY"));
            var preferredProvider = config["AI:Provider"] ?? config["OpenAI:Provider"];
            var wantsGroq = string.IsNullOrWhiteSpace(preferredProvider) ||
                            preferredProvider.Equals("Groq", StringComparison.OrdinalIgnoreCase);

            if (wantsGroq)
            {
                _provider = "Groq";
                _endpoint = (config["Groq:Endpoint"] ?? "https://api.groq.com/openai/v1").TrimEnd('/');
                _apiKey = groqKey ?? string.Empty;
                _model = config["Groq:Model"] ?? "llama-3.1-8b-instant";
            }
            else if (preferredProvider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase))
            {
                _provider = "OpenAI";
                _endpoint = (config["OpenAI:Endpoint"] ?? "https://api.openai.com/v1").TrimEnd('/');
                _apiKey = FirstConfigured(
                    config["OpenAI:ApiKey"],
                    config["OPENAI_API_KEY"],
                    Environment.GetEnvironmentVariable("OpenAI__ApiKey"),
                    Environment.GetEnvironmentVariable("OPENAI_API_KEY")) ?? string.Empty;
                _model = config["OpenAI:Model"] ?? "gpt-4o-mini";
            }
            else
            {
                _provider = "AzureOpenAI";
                _endpoint = (config["Azure:OpenAI:Endpoint"] ??
                             throw new InvalidOperationException("Azure OpenAI Endpoint not configured")).TrimEnd('/');
                _apiKey = config["Azure:OpenAI:Key"] ??
                          throw new InvalidOperationException("Azure OpenAI Key not configured");
                _model = config["Azure:OpenAI:DeploymentName"] ?? "gpt-4o";
            }

            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> GenerateContentAsync(string prompt, int maxTokens = 500)
        {
            try
            {
                return await GenerateChatAsync(null, prompt, maxTokens, 0.7);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating content with {Provider}", _provider);
                throw;
            }
        }

        public async Task<string> GenerateSpeakingQuestionAsync(string topic, string level)
        {
            var prompt = $"Generate a Japanese speaking question for topic: {topic} at level: {level}. " +
                         "Return only the question in Japanese without any explanation.";
            return await GenerateContentAsync(prompt, 100);
        }

        public async Task<decimal> GradeSpeakingResponseAsync(string question, string userResponse, string correctAnswer)
        {
            var prompt = $"Grade the following Japanese speaking response on a scale of 0-100:\n" +
                         $"Question: {question}\n" +
                         $"Expected: {correctAnswer}\n" +
                         $"User Response: {userResponse}\n" +
                         "Consider pronunciation, grammar, and accuracy. Return only a number between 0-100.";

            try
            {
                var response = await GenerateContentAsync(prompt, 10);
                return decimal.TryParse(response.Trim(), out var score) ? score : 50;
            }
            catch
            {
                return 50;
            }
        }

        public async Task<string> ExplainGrammarAsync(string grammar, string example)
        {
            var prompt = $"Explain the Japanese grammar '{grammar}' with the example: '{example}'. " +
                         "Provide a clear explanation in Vietnamese. Keep it concise.";
            return await GenerateContentAsync(prompt, 300);
        }

        public async Task<string> GenerateVocabularyExampleAsync(string word, string meaning)
        {
            var prompt = $"Generate a simple Japanese example sentence using the word '{word}' (meaning: {meaning}). " +
                         "Return in format: Japanese | Romaji | English translation";
            return await GenerateContentAsync(prompt, 150);
        }

        public async Task<string> ChatInterviewAsync(string userText)
        {
            var system = """
You are Fapanese AI, a Vietnamese-speaking Japanese conversation tutor.

ROLE:
- Help learners practice natural daily Japanese conversation.
- Focus on everyday expression, basic grammar, natural/casual style, and continuing the conversation.
- Do not over-focus on keigo unless the user asks.

RESPONSE LANGUAGE:
- Reply in Vietnamese.

REQUIRED STRUCTURE:
1. Danh gia & tong quan: quick note about clarity and naturalness.
2. Phan tich chuyen sau: grammar/vocabulary/style corrections if needed.
3. Goi y nang cap & hoi thoai tiep theo: suggest a more natural expression and ask one follow-up question.

TTS FORMAT RULE:
- Wrap every Japanese word, phrase, sentence, example, and follow-up question in [JA:...:JA].
- Keep the answer concise enough to be spoken aloud.
""";

            return await GenerateChatAsync(system, "Cau sinh vien noi: " + (userText ?? ""), 700, 0.6);
        }

        public async Task<string> ExplainExamAsync(string question, string options, string correctAnswer)
        {
            var system = """
Ban la giang vien tieng Nhat nguoi Viet, dang ho tro sinh vien luyen de.
Hay giai thich ngan gon, than thien:
- Vi sao dap an dung la dung.
- Vi sao cac dap an sai khong phu hop neu co du lieu.
- Dich y chinh sang tieng Viet.
- Neu cau truc ngu phap/tu vung dang chu y.
- Cho them mot vi du tuong tu.
""";

            var prompt = $"""
Cau hoi:
{question}

Dap an:
{options}

Dap an dung:
{correctAnswer}
""";

            return await GenerateChatAsync(system, prompt, 700, 0.6);
        }

        private async Task<string> GenerateChatAsync(string? systemPrompt, string userPrompt, int maxTokens, double temperature)
        {
            if (_provider == "Groq" && !IsConfigured(_apiKey))
            {
                throw new InvalidOperationException("Groq API key is not configured. Set Groq__ApiKey or GROQ_API_KEY, then restart the ASP.NET server.");
            }
            if (_provider == "OpenAI" && !IsConfigured(_apiKey))
            {
                throw new InvalidOperationException("OpenAI API key is not configured. Set OpenAI__ApiKey or OPENAI_API_KEY, then restart the ASP.NET server.");
            }

            var messages = new List<object>();
            if (!string.IsNullOrWhiteSpace(systemPrompt))
            {
                messages.Add(new { role = "system", content = systemPrompt });
            }
            messages.Add(new { role = "user", content = userPrompt });

            using var request = new HttpRequestMessage(HttpMethod.Post, BuildChatUrl())
            {
                Content = JsonContent.Create(BuildChatRequestBody(messages, maxTokens, temperature))
            };

            if (_provider == "Groq" || _provider == "OpenAI")
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            }
            else
            {
                request.Headers.Add("api-key", _apiKey);
            }

            var response = await _httpClient.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "{Provider} chat request failed with status {StatusCode}: {Body}",
                    _provider,
                    (int)response.StatusCode,
                    responseText);
                response.EnsureSuccessStatusCode();
            }

            using var doc = JsonDocument.Parse(responseText);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }

        private string BuildChatUrl()
        {
            return _provider == "Groq"
                ? $"{_endpoint}/chat/completions"
                : _provider == "OpenAI"
                    ? $"{_endpoint}/chat/completions"
                : $"{_endpoint}/openai/deployments/{_model}/chat/completions?api-version=2024-02-15-preview";
        }

        private object BuildChatRequestBody(List<object> messages, int maxTokens, double temperature)
        {
            if (_provider == "Groq" || _provider == "OpenAI")
            {
                return new
                {
                    model = _model,
                    messages,
                    max_tokens = maxTokens,
                    temperature
                };
            }

            return new
            {
                messages,
                max_tokens = maxTokens,
                temperature
            };
        }

        private static bool IsConfigured(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   !value.Contains("your-", StringComparison.OrdinalIgnoreCase);
        }

        private static string? FirstConfigured(params string?[] values)
        {
            return values.FirstOrDefault(IsConfigured);
        }
    }
}
