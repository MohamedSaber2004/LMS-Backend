using LMS.Application.Common.Models;
using LMS.Application.Features.Attachment.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Attachment.Commands.InitiateChunkedUpload
{
    public class InitiateChunkedUploadCommand : IRequest<Result<ChunkedUploadSessionDto>>
    {
        public string FileName { get; set; } = string.Empty;

        public long TotalSize { get; set; }

        public MediaKind MediaType { get; set; }

        public int Place { get; set; }
    }
}
