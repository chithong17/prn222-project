using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/ai")]
    public class AiApiController : ControllerBase
    {
        private readonly IOpenAIService _openAI;
        private readonly ISpeechToTextService _stt;
        private readonly ITextToSpeechService _tts;
        private readonly ILogger<AiApiController> _logger;

        public AiApiController(
            IOpenAIService openAI,
            ISpeechToTextService stt,
            ITextToSpeechService tts,
            ILogger<AiApiController> logger)
        {
            _openAI = openAI;
            _stt = stt;
            _tts = tts;
            _logger = logger;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] AiChatRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Text))
                return BadRequest(new { code = 400, message = "Text is required" });

            try
            {
                var result = await _openAI.ChatInterviewAsync(req.Text);
                return Ok(new { code = 200, result, userText = req.Text });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI chat failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("exercise-help")]
        public async Task<IActionResult> ExerciseHelp([FromBody] ExerciseHelpRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Question))
                return BadRequest(new { code = 400, message = "Question is required" });

            try
            {
                var prompt = $"""
Ban la tro ly AI cua Fapanese, ho tro hoc vien giai bai tap tieng Nhat.
Tra loi bang tieng Viet, ngan gon, ro rang, theo dung cau truc:
1. Dap an dung
2. Giai thich vi sao dung
3. Phan tich cac lua chon sai neu co
4. Tu vung/ngu phap can nho
5. Mot vi du tuong tu bang tieng Nhat kem nghia tieng Viet

Khong chi viet dap an, phai giai thich de hoc vien hieu cach lam.

Loai bai: {req.Mode ?? "exercise"}
Cau hoi:
{req.Question}

Cac lua chon:
{req.Options ?? "(khong co)"}

Dap an hoc vien da chon:
{req.UserAnswer ?? "(chua chon)"}

Dap an dung:
{req.CorrectAnswer ?? "(chua co)"}

Ngu canh bo sung:
{req.Context ?? "(khong co)"}
""";

                var result = await _openAI.GenerateContentAsync(prompt, 900);
                return Ok(new { code = 200, result });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI exercise help failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("explain-exam")]
        public async Task<IActionResult> ExplainExam([FromBody] ExerciseHelpRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Question))
                return BadRequest(new { code = 400, message = "Question is required" });

            try
            {
                var result = await _openAI.ExplainExamAsync(
                    req.Question,
                    req.Options ?? string.Empty,
                    req.CorrectAnswer ?? string.Empty);
                return Ok(new { code = 200, result });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI exam explain failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("grammar-explain")]
        public async Task<IActionResult> GrammarExplain([FromBody] GrammarExplainRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Grammar))
                return BadRequest(new { code = 400, message = "Grammar is required" });

            try
            {
                var explanation = await _openAI.ExplainGrammarAsync(req.Grammar, req.Example ?? "");
                return Ok(new { code = 200, result = explanation });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI grammar explain failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("grammar-explain-text")]
        public async Task<IActionResult> GrammarExplainText([FromBody] GrammarExplainTextRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Text))
                return BadRequest(new { code = 400, message = "Text is required" });

            try
            {
                var prompt = $"""
Hay giai thich ngan gon bang tieng Viet cau/cau truc tieng Nhat sau.
Neu co loi, hay sua va neu cach dung tu nhien hon.

Noi dung:
{req.Text}
""";
                var result = await _openAI.GenerateContentAsync(prompt, 500);
                return Ok(new { code = 200, result });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Grammar explain text failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("vocab-example")]
        public async Task<IActionResult> VocabExample([FromBody] VocabExampleRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Word))
                return BadRequest(new { code = 400, message = "Word is required" });

            try
            {
                var example = await _openAI.GenerateVocabularyExampleAsync(req.Word, req.Meaning ?? "");
                return Ok(new { code = 200, result = example });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI vocab example failed");
                return Ok(new { code = 200, result = BuildAiErrorMessage(ex), warning = ex.Message });
            }
        }

        [HttpPost("evaluate-text-answer")]
        public async Task<IActionResult> EvaluateTextAnswer([FromBody] EvalTextAnswerRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.UserAnswer))
                return BadRequest(new { code = 400, message = "UserAnswer is required" });

            try
            {
                var prompt = $$"""
Ban la giao vien tieng Nhat. Hay cham va nhan xet cau tra loi dang text cua hoc vien.
Tra ve JSON hop le, khong markdown:
{"Score":8,"Feedback":"nhan xet ngan bang tieng Viet","Correction":"cau sua dung/tu nhien hon","GrammarNotes":"ghi chu ngu phap"}

Cau hoi: {{req.QuestionText ?? "(tu do)"}}
Dap an dung/mau: {{req.ExpectedAnswer ?? "(khong co)"}}
Hoc vien tra loi: {{req.UserAnswer}}
""";

                var raw = await _openAI.GenerateContentAsync(prompt, 500);
                var parsed = TryParseJson<AiTextEvalResult>(raw);
                return Ok(new
                {
                    code = 200,
                    result = parsed ?? new AiTextEvalResult
                    {
                        Score = 7,
                        Feedback = raw,
                        Correction = "",
                        GrammarNotes = ""
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI text answer evaluation failed");
                return Ok(new
                {
                    code = 200,
                    result = new AiTextEvalResult
                    {
                        Score = 0,
                        Feedback = "AI hien khong kha dung. Hay thu lai sau.",
                        Correction = "",
                        GrammarNotes = ""
                    },
                    warning = ex.Message
                });
            }
        }

        [HttpPost("full-grade-speaking")]
        public async Task<IActionResult> FullGradeSpeaking([FromBody] FullGradeRequest req)
        {
            try
            {
                var prompt = $$"""
Ban la giao vien tieng Nhat. Bo qua cham phat am, chi danh gia noi dung transcript dang text.
Tra ve JSON hop le, khong markdown:
{"overall":"nhan xet tong","passage":"nhan xet phan 1","picture":"nhan xet phan 2","question1":"nhan xet cau 1","question2":"nhan xet cau 2","score":8.5}

Phan 1 - Doc doan van:
{{req.PassageTranscript ?? "(khong co)"}}

Phan 2 - Mo ta tranh:
Cau hoi: {{req.PictureQuestion ?? ""}}
Tra loi: {{req.PictureTranscript ?? "(khong co)"}}

Phan 3 - Cau hoi 1:
Cau hoi: {{req.Question1Text ?? ""}}
Tra loi: {{req.Q1Transcript ?? "(khong co)"}}

Phan 4 - Cau hoi 2:
Cau hoi: {{req.Question2Text ?? ""}}
Tra loi: {{req.Q2Transcript ?? "(khong co)"}}
""";

                var raw = await _openAI.GenerateContentAsync(prompt, 800);
                return Ok(new { code = 200, result = TryParseJson<FeedbackResult>(raw) ?? new FeedbackResult { Overall = raw, Score = 7.5m } });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Full AI grading failed");
                return Ok(new { code = 200, result = new FeedbackResult { Overall = "AI hien khong kha dung.", Score = 0 }, warning = ex.Message });
            }
        }

        [HttpPost("evaluate-speaking")]
        public async Task<IActionResult> EvaluateSpeaking([FromBody] EvalSpeakingRequest req)
        {
            return await EvaluateTextAnswer(new EvalTextAnswerRequest
            {
                QuestionText = req.QuestionText,
                UserAnswer = req.UserSpeech,
                ExpectedAnswer = null
            });
        }

        [HttpPost("transcribe")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Transcribe(IFormFile audio)
        {
            if (audio == null || audio.Length == 0)
                return BadRequest(new { code = 400, message = "Khong co file audio" });

            try
            {
                var transcript = await _stt.RecognizeUploadedAudioAsync(audio, "ja-JP");
                return Ok(new { code = 200, result = transcript });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "STT service failed");
                return Ok(new { code = 200, result = "", warning = "STT service unavailable" });
            }
        }

        [HttpPost("tts")]
        public async Task<IActionResult> TextToSpeech([FromBody] TtsRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Text))
                return BadRequest(new { code = 400, message = "Text is required" });

            try
            {
                var bytes = await _tts.SynthesizeToAudioAsync(req.Text, req.Lang ?? "ja-JP", req.Voice ?? "ja-JP-NanaNeural");
                return File(bytes, "audio/mpeg");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TTS service failed");
                return StatusCode(503, new { code = 503, message = "TTS service unavailable" });
            }
        }

        private static T? TryParseJson<T>(string raw)
        {
            var start = raw.IndexOf('{');
            var end = raw.LastIndexOf('}');
            if (start < 0 || end <= start) return default;

            try
            {
                var json = raw.Substring(start, end - start + 1);
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return default;
            }
        }

        private static string BuildAiErrorMessage(Exception ex)
        {
            if (ex.Message.Contains("Groq API key", StringComparison.OrdinalIgnoreCase))
            {
                return "AI chưa được cấu hình Groq API key. Hãy set biến môi trường Groq__ApiKey hoặc GROQ_API_KEY rồi restart server.";
            }

            if (ex.Message.Contains("401", StringComparison.OrdinalIgnoreCase) ||
                ex.Message.Contains("Unauthorized", StringComparison.OrdinalIgnoreCase))
            {
                return "Groq API key không hợp lệ hoặc đã hết hạn. Hãy tạo key mới và restart server.";
            }

            if (ex.Message.Contains("429", StringComparison.OrdinalIgnoreCase))
            {
                return "Groq đang giới hạn lượt gọi. Hãy chờ một chút rồi thử lại.";
            }

            return "AI hiện không khả dụng. Hãy thử lại sau.";
        }
    }

    public class TtsRequest { public string? Text { get; set; } public string? Lang { get; set; } public string? Voice { get; set; } }
    public class AiChatRequest { public string? Text { get; set; } }
    public class GrammarExplainRequest { public string? Grammar { get; set; } public string? Example { get; set; } }
    public class VocabExampleRequest { public string? Word { get; set; } public string? Meaning { get; set; } }
    public class GrammarExplainTextRequest { public string? Text { get; set; } }
    public class ExerciseHelpRequest
    {
        public string? Mode { get; set; }
        public string? Question { get; set; }
        public string? Options { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? UserAnswer { get; set; }
        public string? Context { get; set; }
    }
    public class EvalTextAnswerRequest { public string? UserAnswer { get; set; } public string? QuestionText { get; set; } public string? ExpectedAnswer { get; set; } }
    public class EvalSpeakingRequest { public string? UserSpeech { get; set; } public string? QuestionText { get; set; } }
    public class AiTextEvalResult { public int Score { get; set; } public string? Feedback { get; set; } public string? Correction { get; set; } public string? GrammarNotes { get; set; } }
    public class SpeakEvalResult { public int Score { get; set; } public string? Feedback { get; set; } public string? Pronunciation { get; set; } }
    public class FullGradeRequest
    {
        public string? PassageTranscript { get; set; }
        public string? PictureQuestion { get; set; }
        public string? PictureTranscript { get; set; }
        public string? Question1Text { get; set; }
        public string? Q1Transcript { get; set; }
        public string? Question2Text { get; set; }
        public string? Q2Transcript { get; set; }
    }
    public class FeedbackResult
    {
        public string? Overall { get; set; }
        public string? Passage { get; set; }
        public string? Picture { get; set; }
        public string? Question1 { get; set; }
        public string? Question2 { get; set; }
        public decimal Score { get; set; }
    }
}
