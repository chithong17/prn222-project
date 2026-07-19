using Fapanese.Services.Interfaces;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Xml;

namespace Fapanese.Services.Implementations
{
    public class TextToSpeechService : ITextToSpeechService
    {
        private readonly string _apiKey;
        private readonly string _endpoint;
        private readonly string _model;
        private readonly string _voice;
        private readonly HttpClient _httpClient;
        private readonly ILogger<TextToSpeechService> _logger;

        public TextToSpeechService(IConfiguration config, HttpClient httpClient, ILogger<TextToSpeechService> logger)
        {
            _apiKey = FirstConfigured(
                config["Groq:ApiKey"],
                config["GROQ_API_KEY"],
                Environment.GetEnvironmentVariable("Groq__ApiKey"),
                Environment.GetEnvironmentVariable("GROQ_API_KEY"))
                ?? throw new InvalidOperationException("Groq API key not configured");
            _endpoint = (config["Groq:Endpoint"] ?? "https://api.groq.com/openai/v1").TrimEnd('/');
            _model = config["Groq:TextToSpeechModel"] ?? "canopylabs/orpheus-v1-english";
            _voice = config["Groq:TextToSpeechVoice"] ?? "tara";
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Stream> SynthesizeAsync(string text, string language = "ja-JP", string voiceName = "ja-JP-NanaNeural")
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{_endpoint}/audio/speech")
                {
                    Content = JsonContent.Create(new
                    {
                        model = _model,
                        input = NormalizeSpeechText(text),
                        voice = MapGroqVoice(voiceName),
                        response_format = "wav"
                    })
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStreamAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error synthesizing text: {ex.Message}");
                throw;
            }
        }

        public async Task<byte[]> SynthesizeToAudioAsync(string text, string language = "ja-JP", string voiceName = "ja-JP-NanaNeural")
        {
            try
            {
                using (var stream = await SynthesizeAsync(text, language, voiceName))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        return memoryStream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error synthesizing audio: {ex.Message}");
                throw;
            }
        }

        public Task<byte[]> SynthesizeJapaneseAsync(string text)
            => SynthesizeToAudioAsync(text, "ja-JP", "ja-JP-NanamiNeural");

        public async Task<byte[]> SynthesizePolyglotAsync(string text)
        {
            try
            {
                return await SynthesizeToAudioAsync(NormalizeSpeechText(text), "vi-VN", _voice);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error synthesizing polyglot audio: {ex.Message}");
                throw;
            }
        }

        private string BuildSsml(string text, string voiceName, string language)
        {
            var doc = new XmlDocument();
            var rootElement = doc.CreateElement("speak");
            rootElement.SetAttribute("version", "1.0");
            rootElement.SetAttribute("xmlns", "http://www.w3.org/2001/10/synthesis");
            rootElement.SetAttribute("xml:lang", language);
            doc.AppendChild(rootElement);

            var voiceElement = doc.CreateElement("voice");
            voiceElement.SetAttribute("name", voiceName);
            voiceElement.AppendChild(doc.CreateTextNode(text));
            rootElement.AppendChild(voiceElement);

            return doc.OuterXml;
        }

        private static string BuildPolyglotSsml(string text)
        {
            const string viVoice = "vi-VN-HoaiMyNeural";
            const string jaVoice = "ja-JP-NanamiNeural";
            var parts = new List<string>();
            var pattern = new Regex(@"\[JA:(.*?):JA\]", RegexOptions.Singleline);
            var last = 0;

            foreach (Match match in pattern.Matches(text ?? string.Empty))
            {
                var vi = text.Substring(last, match.Index - last);
                if (!string.IsNullOrWhiteSpace(vi))
                    parts.Add($"<voice name='{viVoice}'>{EscapeSsml(vi)}</voice>");

                var ja = match.Groups[1].Value;
                if (!string.IsNullOrWhiteSpace(ja))
                    parts.Add($"<voice name='{jaVoice}'>{EscapeSsml(ja)}</voice>");

                last = match.Index + match.Length;
            }

            var rest = (text ?? string.Empty).Substring(last);
            if (!string.IsNullOrWhiteSpace(rest))
                parts.Add($"<voice name='{viVoice}'>{EscapeSsml(rest)}</voice>");

            return $"<speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='vi-VN'>{string.Join("", parts)}</speak>";
        }

        private static string EscapeSsml(string text)
            => (text ?? string.Empty)
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");

        private string MapGroqVoice(string? requestedVoice)
        {
            var configured = _voice;
            if (!string.IsNullOrWhiteSpace(requestedVoice)
                && !requestedVoice.Contains("-", StringComparison.OrdinalIgnoreCase)
                && !requestedVoice.EndsWith("Neural", StringComparison.OrdinalIgnoreCase))
            {
                configured = requestedVoice;
            }
            return configured;
        }

        private static string NormalizeSpeechText(string? text)
            => Regex.Replace(text ?? string.Empty, @"\[JA:(.*?):JA\]", "$1", RegexOptions.Singleline).Trim();

        private static bool IsConfigured(string? value)
        {
            return !string.IsNullOrWhiteSpace(value)
                   && !value.Contains("your-", StringComparison.OrdinalIgnoreCase);
        }

        private static string? FirstConfigured(params string?[] values)
            => values.FirstOrDefault(IsConfigured);
    }
}
