using LMS.Domain.Enums;

namespace LMS.Application.Common.Models
{
    public enum ChunkedUploadFailure
    {
        None = 0,
        SessionNotFound,
        Forbidden,
        InvalidChunkIndex,
        ChunkSizeMismatch,
        UploadIncomplete,
        StorageFailure
    }

    public sealed record ChunkedUploadSession(Guid UploadId, int ChunkSize, int TotalChunks);

    public sealed record ChunkedUploadSource(string PhysicalPath, string FileName, MediaKind MediaType, int Place);
}
