using Microsoft.AspNetCore.Http;

namespace LMS.Application.Common.Interfaces
{
    public interface IBaseFileService
    {
        Task<(bool Uploaded, string Result)> UploadFileAsync(
            IFormFile? file,
            string folderPath,
            CancellationToken cancellationToken = default);
        bool FileExists(string? fullFilePath);
        Task<bool> DeleteFileAsync(string fileName, string folderPath);
        string GetUniqueFileName(string? fileName);
        Task<(bool Success, string Result)> DownloadFileAsync(string folderPath, string fileName);
        string GetPhysicalPath(string relativePath);
    }
}
