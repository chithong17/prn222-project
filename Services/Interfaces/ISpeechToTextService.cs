namespace Fapanese.Services.Interfaces
{
    public interface ISpeechToTextService
    {
        Task<string> RecognizeAsync(Stream audioStream, string language = "ja-JP");
        Task<string> RecognizeFromFileAsync(IFormFile audioFile, string language = "ja-JP");
        Task<string> RecognizeUploadedAudioAsync(IFormFile audioFile, string language = "ja-JP");
    }
}
