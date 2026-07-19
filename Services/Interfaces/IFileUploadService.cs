namespace Fapanese.Services.Interfaces
{
    public interface IFileUploadService
    {
        Task<string> UploadImageAsync(IFormFile file, string folder = "images");
        Task<string> UploadFileAsync(IFormFile file, string folder = "files");
        Task DeleteFileAsync(string publicId);
        Task<bool> IsValidImageAsync(IFormFile file);
        Task<bool> IsValidFileAsync(IFormFile file, long maxSizeBytes = 52428800); // 50MB default
    }
}
