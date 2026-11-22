using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Attachment.DTOs;
using MediatR;

namespace LMS.Application.Features.Attachment.Commands.InitiateChunkedUpload
{
    public class InitiateChunkedUploadCommandHandler
        : IRequestHandler<InitiateChunkedUploadCommand, Result<ChunkedUploadSessionDto>>
    {
        private readonly IChunkedUploadStorage _chunkedUploadStorage;
        private readonly ICurrentUserService _currentUserService;

        public InitiateChunkedUploadCommandHandler(
            IChunkedUploadStorage chunkedUploadStorage,
            ICurrentUserService currentUserService)
        {
            _chunkedUploadStorage = chunkedUploadStorage;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ChunkedUploadSessionDto>> Handle(
            InitiateChunkedUploadCommand request,
            CancellationToken cancellationToken)
        {
            var session = await _chunkedUploadStorage.CreateSessionAsync(
                Path.GetFileName(request.FileName.Trim()),
                request.TotalSize,
                request.MediaType,
                request.Place,
                _currentUserService.UserId,
                cancellationToken);

            return Result<ChunkedUploadSessionDto>.Success(
                new ChunkedUploadSessionDto(session.UploadId, session.ChunkSize, session.TotalChunks));
        }
    }
}
