using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/interview")]
    public class InterviewApiController : ControllerBase
    {
        private readonly ISpeechToTextService _stt;
        private readonly IOpenAIService _openAi;
        private readonly ITextToSpeechService _tts;
        private readonly ILogger<InterviewApiController> _logger;

        public InterviewApiController(
            ISpeechToTextService stt,
            IOpenAIService openAi,
            ITextToSpeechService tts,
            ILogger<InterviewApiController> logger)
        {
            _stt = stt;
            _openAi = openAi;
            _tts = tts;
            _logger = logger;
        }

        [HttpPost("stt")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SpeechToText(IFormFile audio)
        {
            if (audio == null || audio.Length == 0)
                return BadRequest(new { code = 400, message = "Khong co file audio." });

            try
            {
                var text = await _stt.RecognizeUploadedAudioAsync(audio, "ja-JP");
                return Ok(new { text });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Interview STT failed");
                return Ok(new { text = "", warning = ex.Message });
            }
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] InterviewChatRequest request)
        {
            var userText = request.Text ?? string.Empty;
            try
            {
                var aiText = await _openAi.ChatInterviewAsync(userText);
                return Ok(new { userText, aiText });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Interview chat failed");
                return Ok(new
                {
                    userText,
                    aiText = "AI hien khong kha dung. Hay thu lai sau.",
                    warning = ex.Message
                });
            }
        }

        [HttpPost("tts/{mode:int}")]
        public async Task<IActionResult> TextToSpeech([FromRoute] int mode, [FromBody] InterviewChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { code = 400, message = "Text is required." });

            try
            {
                var audio = mode == 2
                    ? await _tts.SynthesizePolyglotAsync(request.Text)
                    : await _tts.SynthesizeJapaneseAsync(request.Text);
                return File(audio, "audio/wav", "reply.wav");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Interview TTS failed");
                return StatusCode(503, new { code = 503, message = "TTS service unavailable.", warning = ex.Message });
            }
        }

        [HttpPost("interact")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Interact(IFormFile audio)
        {
            if (audio == null || audio.Length == 0)
                return BadRequest(new { code = 400, message = "Khong co file audio." });

            try
            {
                var userText = await _stt.RecognizeUploadedAudioAsync(audio, "ja-JP");
                var aiText = await _openAi.ChatInterviewAsync(userText);
                var aiAudio = await _tts.SynthesizePolyglotAsync(aiText);

                return Ok(new
                {
                    userText,
                    aiText,
                    audioBase64 = Convert.ToBase64String(aiAudio)
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Interview interact failed");
                return Ok(new
                {
                    userText = "",
                    aiText = "AI hien khong kha dung. Hay thu lai sau.",
                    audioBase64 = "",
                    warning = ex.Message
                });
            }
        }

        [HttpPost("explain-exam")]
        public async Task<IActionResult> ExplainExam([FromBody] ExplainExamRequest request)
        {
            try
            {
                var result = await _openAi.ExplainExamAsync(
                    request.Question ?? string.Empty,
                    request.Options ?? string.Empty,
                    request.CorrectAnswer ?? string.Empty);
                return Ok(new { code = 1000, result });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Explain exam failed");
                return Ok(new { code = 1000, result = "AI hien khong kha dung.", warning = ex.Message });
            }
        }
    }

    public class InterviewChatRequest
    {
        public string? Text { get; set; }
    }

    public class ExplainExamRequest
    {
        public string? Question { get; set; }
        public string? Options { get; set; }
        public string? CorrectAnswer { get; set; }
    }
}
