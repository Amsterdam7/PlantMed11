using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace PlantMed.Services
{
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _environment;

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg", "image/png", "image/webp", "image/gif"
        };

        // Updated to 5MB
        private const long MaxFileSize = 5 * 1024 * 1024;

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<(bool Success, string? FilePath, string? ErrorMessage)> SaveImageAsync(
            IFormFile? file,
            string folder)
        {
            if (file == null || file.Length == 0)
            {
                return (false, null, "No file was uploaded.");
            }

            // Logic check against the 5MB constant
            if (file.Length > MaxFileSize)
            {
                // Dynamic error message calculation
                int maxMb = (int)(MaxFileSize / (1024 * 1024));
                return (false, null, $"File size must not exceed {maxMb}MB.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            {
                return (false, null, "Only .jpg, .jpeg, .png, .webp, and .gif files are allowed.");
            }

            if (string.IsNullOrWhiteSpace(file.ContentType) || !AllowedMimeTypes.Contains(file.ContentType))
            {
                return (false, null, "Invalid image MIME type.");
            }

            if (!await IsValidImageSignatureAsync(file))
            {
                return (false, null, "The uploaded file is not a valid image.");
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);

            var safeFileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(uploadsFolder, safeFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            var relativePath = $"/uploads/{folder}/{safeFileName}";
            return (true, relativePath, null);
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            var trimmedPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_environment.WebRootPath, trimmedPath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private static async Task<bool> IsValidImageSignatureAsync(IFormFile file)
        {
            byte[] header = new byte[12];

            await using var stream = file.OpenReadStream();
            var bytesRead = await stream.ReadAsync(header, 0, header.Length);

            if (bytesRead < 4)
                return false;

            // JPG
            if (header[0] == 0xFF && header[1] == 0xD8)
                return true;

            // PNG
            if (bytesRead >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 &&
                header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A &&
                header[6] == 0x1A && header[7] == 0x0A)
                return true;

            // GIF
            if (bytesRead >= 6 &&
                header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46)
                return true;

            // WEBP
            if (bytesRead >= 12 &&
                header[0] == 0x52 && header[1] == 0x49 &&
                header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 &&
                header[10] == 0x42 && header[11] == 0x50)
                return true;

            return false;
        }
    }
}