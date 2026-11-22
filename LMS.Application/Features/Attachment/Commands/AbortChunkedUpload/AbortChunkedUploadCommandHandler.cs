using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Attachment;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.AbortChunkedUpload
{
    public class AbortChunkedUploadCommandHandler
        : IRequestHandler<AbortChunkedUploadCommand, Result<bool>>
    {
        private readonly IChunkedUploadStorage _chunkedUploadStorage;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public AbortChunkedUploadCommandHandler(
            IChunkedUploadStorage chunkedUploadStorage,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _chunkedUploadStorage = chunkedUploadStorage;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<bool>> Handle(
            AbortChunkedUploadCommand request,
            CancellationToken cancellationToken)
        {
            var failure = await _chunkedUploadStorage.AbortAsync(
                request.UploadId, _currentUserService.UserId);

            return failure == ChunkedUploadFailure.None
                ? Result<bool>.Success(true)
                : failure.ToFailure<bool>(_localizer);
        }
    }
}
