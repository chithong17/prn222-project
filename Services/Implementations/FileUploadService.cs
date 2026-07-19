using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Fapanese.Services.Interfaces;

namespace Fapanese.Services.Implementations
{
    public class FileUploadService : IFileUploadService
    {
        private readonly Cloudinary? _cloudinary;
        private readonly ILogger<FileUploadService> _logger;
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private readonly List<string> _allowedFileExtensions = new()
        {
            ".pdf", ".doc", ".docx", ".xlsx", ".xls", ".ppt", ".pptx", ".zip", ".rar", ".txt",
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        public FileUploadService(IConfiguration config, ILogger<FileUploadService> logger)
        {
            _logger = logger;
            var cloudName = config["Cloudinary:CloudName"];
            var apiKey = config["Cloudinary:ApiKey"];
            var apiSecret = config["Cloudinary:ApiSecret"];

            if (IsMissingCloudinaryValue(cloudName)
                || IsMissingCloudinaryValue(apiKey)
                || IsMissingCloudinaryValue(apiSecret))
            {
                _logger.LogWarning("Cloudinary is not configured. Upload endpoints will use local storage fallback.");
                return;
            }

            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder = "images")
        {
            if (!await IsValidImageAsync(file))
                throw new InvalidOperationException("Invalid image file");

            if (_cloudinary == null)
                throw new InvalidOperationException("Cloudinary credentials not configured");

            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"fapanese/{folder}",
                PublicIdPrefix = "img_"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("Image uploaded successfully: {Url}", uploadResult.SecureUrl);
                return uploadResult.SecureUrl.ToString();
            }

            throw new Exception($"Upload failed: {uploadResult.Error?.Message}");
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder = "files")
        {
            if (!await IsValidFileAsync(file))
                throw new InvalidOperationException("Invalid file or file is too large");

            if (_cloudinary == null)
                throw new InvalidOperationException("Cloudinary credentials not configured");

            await using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"fapanese/{folder}",
                PublicIdPrefix = "file_"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("File uploaded successfully: {Url}", uploadResult.SecureUrl);
                return uploadResult.SecureUrl.ToString();
            }

            throw new Exception($"Upload failed: {uploadResult.Error?.Message}");
        }

        public async Task DeleteFileAsync(string publicId)
        {
            if (_cloudinary == null)
                throw new InvalidOperationException("Cloudinary credentials not configured");

            var deleteParams = new DeletionParams(publicId);
            await _cloudinary.DestroyAsync(deleteParams);
            _logger.LogInformation("File deleted: {PublicId}", publicId);
        }

        public Task<bool> IsValidImageAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Task.FromResult(false);

                if (file.Length > 52_428_800)
                    return Task.FromResult(false);

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedImageExtensions.Contains(ext))
                    return Task.FromResult(false);

                var validMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
                if (!validMimeTypes.Contains(file.ContentType))
                    return Task.FromResult(false);

                using var reader = new BinaryReader(file.OpenReadStream());
                var signature = reader.ReadBytes(12);
                return Task.FromResult(IsValidImageSignature(signature));
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<bool> IsValidFileAsync(IFormFile file, long maxSizeBytes = 52_428_800)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Task.FromResult(false);

                if (file.Length > maxSizeBytes)
                    return Task.FromResult(false);

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                return Task.FromResult(_allowedFileExtensions.Contains(ext));
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        private static bool IsMissingCloudinaryValue(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                || value.StartsWith("your-", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsValidImageSignature(byte[] signature)
        {
            if (signature.Length < 4)
                return false;

            if (signature[0] == 0xFF && signature[1] == 0xD8 && signature[2] == 0xFF)
                return true;

            if (signature[0] == 0x89 && signature[1] == 0x50 && signature[2] == 0x4E && signature[3] == 0x47)
                return true;

            if (signature[0] == 0x47 && signature[1] == 0x49 && signature[2] == 0x46)
                return true;

            return signature.Length >= 12
                && signature[0] == 0x52
                && signature[1] == 0x49
                && signature[2] == 0x46
                && signature[3] == 0x46
                && signature[8] == 0x57
                && signature[9] == 0x45
                && signature[10] == 0x42
                && signature[11] == 0x50;
        }
    }
}
