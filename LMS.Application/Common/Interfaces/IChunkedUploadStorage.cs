using LMS.Application.Common.Models;
using LMS.Domain.Enums;

namespace LMS.Application.Common.Interfaces
{
    public interface IChunkedUploadStorage
    {
        Task<ChunkedUploadSession> CreateSessionAsync(
            string fileName,
            long totalSize,
            MediaKind mediaType,
            int place,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<ChunkedUploadFailure> SaveChunkAsync(
            Guid uploadId,
            Guid userId,
            int index,
            long length,
            Stream content,
            CancellationToken cancellationToken = default);

        Task<(ChunkedUploadFailure Failure, ChunkedUploadSource? Source)> MergeAsync(
            Guid uploadId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<ChunkedUploadFailure> AbortAsync(Guid uploadId, Guid userId);

        Task DeleteSessionAsync(Guid uploadId);
    }
}
