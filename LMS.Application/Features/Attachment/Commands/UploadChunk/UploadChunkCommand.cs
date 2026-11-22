using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Attachment.Commands.UploadChunk
{
    public class UploadChunkCommand : IRequest<Result<bool>>
    {
        public Guid UploadId { get; set; }

        public int Index { get; set; }

        public long Length { get; set; }

        public Stream? Content { get; set; }
    }
}
