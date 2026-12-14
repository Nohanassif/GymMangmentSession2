using GymMangment.Services.Interfaces;

namespace GymMangment.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png"];
        private const long MaxFileSizeInBytes = 5 * 1024 * 1024;

        // Inject hosting environment to resolve the wwwroot path safely
        public AttachmentService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        // Validate and save the uploaded file, returning a unique generated file name
        public async Task<string?> UploadAsync(string folderName, IFormFile file, CancellationToken ct = default)
        {
            if (file is null || file.Length == 0 || file.Length > MaxFileSizeInBytes)
                return null;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return null;

            var folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", folderName);
            Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            await using var fileStream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(fileStream, ct);

            return uniqueFileName;
        }

        // Remove a file from disk when a record is deleted or its photo is replaced
        public bool Delete(string folderName, string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", folderName, fileName);
            if (!File.Exists(filePath))
                return false;

            File.Delete(filePath);
            return true;
        }
    }
}
