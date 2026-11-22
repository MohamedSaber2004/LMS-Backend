using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Attachment;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.UploadChunk
{
    public class UploadChunkCommandHandler : IRequestHandler<UploadChunkCommand, Result<bool>>
    {
        private readonly IChunkedUploadStorage _chunkedUploadStorage;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UploadChunkCommandHandler(
            IChunkedUploadStorage chunkedUploadStorage,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _chunkedUploadStorage = chunkedUploadStorage;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<bool>> Handle(UploadChunkCommand request, CancellationToken cancellationToken)
        {
            var failure = await _chunkedUploadStorage.SaveChunkAsync(
                request.UploadId,
                _currentUserService.UserId,
                request.Index,
                request.Length,
                request.Content!,
                cancellationToken);

            return failure == ChunkedUploadFailure.None
                ? Result<bool>.Success(true)
                : failure.ToFailure<bool>(_localizer);
        }
    }
}
