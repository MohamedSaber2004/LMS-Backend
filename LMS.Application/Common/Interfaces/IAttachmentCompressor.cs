namespace LMS.Application.Common.Interfaces
{
    public interface IAttachmentCompressor
    {
        Task<string> CompressImageAsync(string relativePath, CancellationToken cancellationToken = default);
        Task<string> CompressDocumentAsync(string relativePath, CancellationToken cancellationToken = default);
        Task<string> CompressAudioAsync(string relativePath, CancellationToken cancellationToken = default);
        Task<string> CompressVideoAsync(string relativePath, CancellationToken cancellationToken = default);
    }
}
