using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Attachment;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.CompleteChunkedUpload
{
    public class CompleteChunkedUploadCommandHandler
        : IRequestHandler<CompleteChunkedUploadCommand, Result<string>>
    {
        private const int CopyBufferSize = 1024 * 1024;

        private readonly IChunkedUploadStorage _chunkedUploadStorage;
        private readonly IImageValidator _imageValidator;
        private readonly IVideoValidator _videoValidator;
        private readonly IAudioValidator _audioValidator;
        private readonly IFileValidator _fileValidator;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public CompleteChunkedUploadCommandHandler(
            IChunkedUploadStorage chunkedUploadStorage,
            IImageValidator imageValidator,
            IVideoValidator videoValidator,
            IAudioValidator audioValidator,
            IFileValidator fileValidator,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _chunkedUploadStorage = chunkedUploadStorage;
            _imageValidator = imageValidator;
            _videoValidator = videoValidator;
            _audioValidator = audioValidator;
            _fileValidator = fileValidator;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            CompleteChunkedUploadCommand request,
            CancellationToken cancellationToken)
        {
            var (failure, source) = await _chunkedUploadStorage.MergeAsync(
                request.UploadId, _currentUserService.UserId, cancellationToken);

            if (failure != ChunkedUploadFailure.None || source is null)
                return failure.ToFailure<string>(_localizer);

            try
            {
                await using var content = new FileStream(
                    source.PhysicalPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    CopyBufferSize,
                    FileOptions.Asynchronous | FileOptions.SequentialScan);

                var file = new FormFile(content, 0, content.Length, "file", source.FileName);
                var (uploaded, result) = await UploadByMediaKindAsync(source, file, cancellationToken);

                return uploaded
                    ? Result<string>.Success(result)
                    : Result<string>.Failure(result, StatusCodes.Status400BadRequest);
            }
            finally
            {
                await _chunkedUploadStorage.DeleteSessionAsync(request.UploadId);
            }
        }

        private Task<(bool Uploaded, string Result)> UploadByMediaKindAsync(
            ChunkedUploadSource source,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            return source.MediaType switch
            {
                MediaKind.Image => _imageValidator.UploadImage(file, source.Place, cancellationToken),
                MediaKind.Video => _videoValidator.UploadVideo(file, source.Place, cancellationToken),
                MediaKind.Audio => _audioValidator.UploadAudio(file, source.Place, cancellationToken),
                MediaKind.Document => _fileValidator.UploadFile(file, source.Place, cancellationToken),
                _ => Task.FromResult((false, _localizer[LocalizationKeys.Attachments.UnsupportedMediaKind].Value))
            };
        }
    }
}
