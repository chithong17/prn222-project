using Fapanese.Services.Interfaces;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Fapanese.Services.Implementations
{
    public class SpeechToTextService : ISpeechToTextService
    {
        private readonly string _apiKey;
        private readonly string _endpoint;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private readonly ILogger<SpeechToTextService> _logger;

        public SpeechToTextService(IConfiguration config, HttpClient httpClient, ILogger<SpeechToTextService> logger)
        {
            _apiKey = FirstConfigured(
                config["Groq:ApiKey"],
                config["GROQ_API_KEY"],
                Environment.GetEnvironmentVariable("Groq__ApiKey"),
                Environment.GetEnvironmentVariable("GROQ_API_KEY"))
                ?? throw new InvalidOperationException("Groq API key not configured");
            _endpoint = (config["Groq:Endpoint"] ?? "https://api.groq.com/openai/v1").TrimEnd('/');
            _model = config["Groq:SpeechToTextModel"] ?? "whisper-large-v3-turbo";
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> RecognizeAsync(Stream audioStream, string language = "ja-JP")
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var fileContent = new StreamContent(audioStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
                content.Add(fileContent, "file", "audio.wav");
                content.Add(new StringContent(_model), "model");
                content.Add(new StringContent("json"), "response_format");
                content.Add(new StringContent("0"), "temperature");

                var languageCode = GetLanguageCode(language);
                if (!string.IsNullOrWhiteSpace(languageCode))
                    content.Add(new StringContent(languageCode), "language");

                using var request = new HttpRequestMessage(HttpMethod.Post, $"{_endpoint}/audio/transcriptions")
                {
                    Content = content
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var response = await _httpClient.SendAsync(request);

                response.EnsureSuccessStatusCode();
                var responseText = await response.Content.ReadAsStringAsync();
                
                using (var doc = JsonDocument.Parse(responseText))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("text", out var text))
                        return text.GetString() ?? "";
                }

                return "";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recognizing speech: {ex.Message}");
                throw;
            }
        }

        public async Task<string> RecognizeFromFileAsync(IFormFile audioFile, string language = "ja-JP")
        {
            try
            {
                using (var stream = audioFile.OpenReadStream())
                {
                    return await RecognizeAsync(stream, language);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recognizing audio from file: {ex.Message}");
                throw;
            }
        }

        public async Task<string> RecognizeUploadedAudioAsync(IFormFile audioFile, string language = "ja-JP")
        {
            if (audioFile == null || audioFile.Length == 0)
                return string.Empty;

            var ext = Path.GetExtension(audioFile.FileName);
            if (string.Equals(ext, ".wav", StringComparison.OrdinalIgnoreCase))
                return await RecognizeFromFileAsync(audioFile, language);

            var ffmpeg = ResolveFfmpegPath();
            if (string.IsNullOrWhiteSpace(ffmpeg))
                return await RecognizeFromFileAsync(audioFile, language);

            var inputPath = Path.Combine(Path.GetTempPath(), $"fapanese-audio-{Guid.NewGuid():N}{ext}");
            var wavPath = Path.Combine(Path.GetTempPath(), $"fapanese-audio-{Guid.NewGuid():N}.wav");

            try
            {
                await using (var fs = File.Create(inputPath))
                    await audioFile.CopyToAsync(fs);

                var psi = new ProcessStartInfo
                {
                    FileName = ffmpeg,
                    Arguments = $"-y -i \"{inputPath}\" -ar 16000 -ac 1 -f wav \"{wavPath}\"",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi)
                    ?? throw new InvalidOperationException("Cannot start ffmpeg.");
                await process.WaitForExitAsync();

                if (process.ExitCode != 0 || !File.Exists(wavPath) || new FileInfo(wavPath).Length == 0)
                {
                    var error = await process.StandardError.ReadToEndAsync();
                    throw new InvalidOperationException("FFmpeg convert failed: " + error);
                }

                await using var wav = File.OpenRead(wavPath);
                return await RecognizeAsync(wav, language);
            }
            finally
            {
                try { if (File.Exists(inputPath)) File.Delete(inputPath); } catch { }
                try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch { }
            }
        }

        private static string? ResolveFfmpegPath()
        {
            var candidates = new[]
            {
                @"C:\ProgramData\chocolatey\bin\ffmpeg.exe",
                @"C:\ffmpeg\bin\ffmpeg.exe",
                "ffmpeg"
            };

            return candidates.FirstOrDefault(path =>
                path == "ffmpeg" || File.Exists(path));
        }

        private string GetLanguageCode(string language)
        {
            return language switch
            {
                "ja-JP" => "ja",
                "en-US" => "en",
                "vi-VN" => "vi",
                _ => "ja"
            };
        }

        private static bool IsConfigured(string? value)
        {
            return !string.IsNullOrWhiteSpace(value)
                   && !value.Contains("your-", StringComparison.OrdinalIgnoreCase);
        }

        private static string? FirstConfigured(params string?[] values)
            => values.FirstOrDefault(IsConfigured);
    }
}
