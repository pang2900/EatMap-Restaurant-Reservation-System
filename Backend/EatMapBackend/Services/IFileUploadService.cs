using Microsoft.AspNetCore.Http;

namespace EatMapBackend.Services
{
    public interface IFileUploadService
    {
        Task<string> UploadAvatarAsync(IFormFile file, int memberId);
        Task<string> UploadImageAsync(IFormFile file, string folder);
        Task<bool> DeleteAvatarAsync(string fileName);
        bool ValidateImageFile(IFormFile file);
        string GetAvatarUrl(string fileName);
    }
}