using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Attachment.Commands.CompleteChunkedUpload
{
    public class CompleteChunkedUploadCommand : IRequest<Result<string>>
    {
        public Guid UploadId { get; set; }
    }
}
