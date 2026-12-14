using Microsoft.AspNetCore.Http;

namespace GymMangment.Services.Interfaces
{
    // Contract for uploading and deleting attachment files
    public interface IAttachmentService
    {
        // Save an uploaded file inside a target folder under wwwroot and return the stored file name
        Task<string?> UploadAsync(string folderName, IFormFile file, CancellationToken ct = default);

        // Delete a stored file from a target folder under wwwroot if it exists
        bool Delete(string folderName, string? fileName);
    }
}
