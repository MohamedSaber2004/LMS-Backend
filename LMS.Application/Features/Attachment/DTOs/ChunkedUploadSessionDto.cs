namespace LMS.Application.Features.Attachment.DTOs
{
    public class ChunkedUploadSessionDto
    {
        public ChunkedUploadSessionDto(Guid uploadId, int chunkSize, int totalChunks)
        {
            UploadId = uploadId;
            ChunkSize = chunkSize;
            TotalChunks = totalChunks;
        }

        public Guid UploadId { get; }
        public int ChunkSize { get; }
        public int TotalChunks { get; }
    }
}
