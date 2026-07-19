namespace Fapanese.Services.Interfaces
{
    public interface ITextToSpeechService
    {
        Task<Stream> SynthesizeAsync(string text, string language = "ja-JP", string voiceName = "ja-JP-NanaNeural");
        Task<byte[]> SynthesizeToAudioAsync(string text, string language = "ja-JP", string voiceName = "ja-JP-NanaNeural");
        Task<byte[]> SynthesizeJapaneseAsync(string text);
        Task<byte[]> SynthesizePolyglotAsync(string text);
    }
}
