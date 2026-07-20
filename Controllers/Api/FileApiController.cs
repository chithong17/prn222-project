using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/files")]
    [Authorize]
    public class FileApiController : ControllerBase
    {
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<FileApiController> _logger;
        private readonly IWebHostEnvironment _env;

        public FileApiController(
            IFileUploadService fileUploadService,
            ILogger<FileApiController> logger,
            IWebHostEnvironment env)
        {
            _fileUploadService = fileUploadService;
            _logger = logger;
            _env = env;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse<object>.Error(400, "File khong duoc de trong"));

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var imageExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

            try
            {
                var url = imageExts.Contains(ext)
                    ? await _fileUploadService.UploadImageAsync(file, "fapanese-uploads")
                    : await _fileUploadService.UploadFileAsync(file, "fapanese-uploads");

                return Ok(ApiResponse<object>.Success(BuildUploadResult(url, file), "Upload thanh cong"));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cloud upload failed. Falling back to local storage.");
                var localUrl = await SaveLocalAsync(file);
                return Ok(ApiResponse<object>.Success(BuildUploadResult(localUrl, file), "Upload thanh cong (local)"));
            }
        }

        [HttpPost("upload-image")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromQuery] string folder = "images")
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse<object>.Error(400, "File khong duoc de trong"));

            try
            {
                var url = await _fileUploadService.UploadImageAsync(file, folder);
                return Ok(ApiResponse<object>.Success(BuildUploadResult(url, file), "Upload hinh anh thanh cong"));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Image upload failed. Falling back to local storage.");
                var localUrl = await SaveLocalAsync(file);
                return Ok(ApiResponse<object>.Success(BuildUploadResult(localUrl, file), "Upload thanh cong (local)"));
            }
        }

        [HttpPost("upload-file")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery] string folder = "files")
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse<object>.Error(400, "File khong duoc de trong"));

            try
            {
                var url = await _fileUploadService.UploadFileAsync(file, folder);
                return Ok(ApiResponse<object>.Success(BuildUploadResult(url, file), "Upload file thanh cong"));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "File upload failed. Falling back to local storage.");
                var localUrl = await SaveLocalAsync(file);
                return Ok(ApiResponse<object>.Success(BuildUploadResult(localUrl, file), "Upload thanh cong (local)"));
            }
        }

        [HttpGet("download")]
        [AllowAnonymous]
        public async Task<IActionResult> Download([FromQuery] string url, [FromQuery] string? filename)
        {
            if (string.IsNullOrWhiteSpace(url))
                return BadRequest("url is required");

            try
            {
                var localUrl = NormalizeLocalUploadUrl(url);
                if (localUrl != null)
                {
                    var localPath = Path.Combine(_env.WebRootPath, localUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (!System.IO.File.Exists(localPath))
                        return NotFound("File not found");

                    var fn = SanitizeDownloadFileName(filename, Path.GetExtension(localPath)) ?? Path.GetFileName(localPath);
                    return PhysicalFile(localPath, GetContentType(localPath), fn);
                }

                if (!Uri.TryCreate(url, UriKind.Absolute, out var remoteUri)
                    || (remoteUri.Scheme != Uri.UriSchemeHttp && remoteUri.Scheme != Uri.UriSchemeHttps))
                {
                    return BadRequest(ApiResponse<object>.Error(400, "URL file khong hop le"));
                }

                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
                var response = await http.GetAsync(remoteUri);
                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Khong the tai file");

                var content = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
                var dlName = SanitizeDownloadFileName(filename, Path.GetExtension(remoteUri.AbsolutePath)) ?? Path.GetFileName(remoteUri.AbsolutePath);
                if (string.IsNullOrWhiteSpace(dlName))
                    dlName = "file";

                return File(content, contentType, dlName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Download error");
                return BadRequest(ApiResponse<object>.Error(400, "Loi tai file: " + ex.Message));
            }
        }

        [HttpDelete("{publicId}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> DeleteFile(string publicId)
        {
            try
            {
                await _fileUploadService.DeleteFileAsync(publicId);
                return Ok(ApiResponse<object>.Success(null, "Xoa file thanh cong"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete error");
                return BadRequest(ApiResponse<object>.Error(400, ex.Message));
            }
        }

        private async Task<string> SaveLocalAsync(IFormFile file)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var safeName = MakeSafeFileName(Path.GetFileNameWithoutExtension(file.FileName));
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{safeName}{ext}";
            var fullPath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/{fileName}";
        }

        private static Dictionary<string, object?> BuildUploadResult(string url, IFormFile file) => new()
        {
            ["Url"] = url,
            ["url"] = url,
            ["FileUrl"] = url,
            ["fileUrl"] = url,
            ["FileName"] = file.FileName,
            ["fileName"] = file.FileName,
            ["FileType"] = file.ContentType,
            ["fileType"] = file.ContentType,
            ["FileSize"] = file.Length,
            ["fileSize"] = file.Length
        };

        private static string MakeSafeFileName(string value)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var safe = new string(value.Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray())
                .Replace(" ", "_")
                .Replace("..", "_")
                .Trim('_');

            return string.IsNullOrWhiteSpace(safe) ? "file" : safe;
        }

        private static string? SanitizeDownloadFileName(string? filename, string? fallbackExtension = null)
        {
            if (string.IsNullOrWhiteSpace(filename))
                return null;

            var extension = Path.GetExtension(filename);
            if (string.IsNullOrWhiteSpace(extension))
                extension = fallbackExtension;

            return MakeSafeFileName(Path.GetFileNameWithoutExtension(filename)) + extension;
        }

        private static string? NormalizeLocalUploadUrl(string url)
        {
            if (url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                return url;

            if (url.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
                return "/" + url;

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase))
                && uri.AbsolutePath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return uri.AbsolutePath;
            }

            return null;
        }

        private static string GetContentType(string path)
        {
            return Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".zip" => "application/zip",
                ".rar" => "application/vnd.rar",
                _ => "application/octet-stream"
            };
        }
    }
}
