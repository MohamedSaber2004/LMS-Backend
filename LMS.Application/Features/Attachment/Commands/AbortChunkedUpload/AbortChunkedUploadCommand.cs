using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Attachment.Commands.AbortChunkedUpload
{
    public class AbortChunkedUploadCommand : IRequest<Result<bool>>
    {
        public Guid UploadId { get; set; }
    }
}
