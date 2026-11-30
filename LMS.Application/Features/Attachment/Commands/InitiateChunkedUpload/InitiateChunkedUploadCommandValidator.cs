using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.InitiateChunkedUpload
{
    public class InitiateChunkedUploadCommandValidator : AbstractValidator<InitiateChunkedUploadCommand>
    {
        private const long MegabytesDivisor = 1024 * 1024;

        private readonly IImageValidator _imageValidator;
        private readonly IVideoValidator _videoValidator;
        private readonly IAudioValidator _audioValidator;
        private readonly IFileValidator _fileValidator;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public InitiateChunkedUploadCommandValidator(
            IImageValidator imageValidator,
            IVideoValidator videoValidator,
            IAudioValidator audioValidator,
            IFileValidator fileValidator,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _imageValidator = imageValidator;
            _videoValidator = videoValidator;
            _audioValidator = audioValidator;
            _fileValidator = fileValidator;
            _currentUserService = currentUserService;
            _localizer = localizer;

            RuleFor(command => command.FileName)
                .NotEmpty()
                .WithMessage(_localizer[LocalizationKeys.Attachments.FileNameRequired].Value)
                .Must(fileName => !string.IsNullOrWhiteSpace(Path.GetFileName(fileName)))
                .WithMessage(_localizer[LocalizationKeys.Attachments.FileNameRequired].Value);

            RuleFor(command => command.MediaType)
                .IsInEnum()
                .WithMessage(_localizer[LocalizationKeys.Attachments.UnsupportedMediaKind].Value);

            RuleFor(command => command.Place)
                .GreaterThanOrEqualTo(0)
                .Must(place => !string.IsNullOrWhiteSpace(UploadPaths.GetPath(place)))
                .WithMessage(_localizer[LocalizationKeys.Attachments.InvalidPlace].Value);

            RuleFor(command => command.TotalSize)
                .GreaterThan(0)
                .WithMessage(_localizer[LocalizationKeys.Attachments.FileEmpty].Value);

            RuleFor(command => command.TotalSize)
                .Must((command, totalSize) => totalSize <= ChunkedUploadSettings.GetMaxBytes(command.MediaType))
                .WithMessage(command => _localizer[
                    LocalizationKeys.Attachments.FileTooLarge,
                    ChunkedUploadSettings.GetMaxBytes(command.MediaType) / MegabytesDivisor].Value)
                .When(command => Enum.IsDefined(command.MediaType) && command.TotalSize > 0);

            RuleFor(command => command)
                .Must(IsValidExtension)
                .WithMessage(command => GetInvalidFormatMessage(command))
                .When(command => Enum.IsDefined(command.MediaType) && !string.IsNullOrWhiteSpace(command.FileName));

            RuleFor(command => command)
                .Must(BeAllowedForGuest)
                .WithMessage(_localizer[LocalizationKeys.Attachments.AnonymousUploadRestricted].Value)
                .When(command => !_currentUserService.IsAuthenticated);
        }

        private static bool BeAllowedForGuest(InitiateChunkedUploadCommand command)
        {
            return command.MediaType switch
            {
                MediaKind.Document => command.Place == (int)MediaKind.Document,
                MediaKind.Video => command.Place == (int)MediaKind.Video,
                _ => false
            };
        }

        private bool IsValidExtension(InitiateChunkedUploadCommand command)
        {
            var probe = new FormFile(Stream.Null, 0, 1, "file", command.FileName);

            return command.MediaType switch
            {
                MediaKind.Image => _imageValidator.IsValidImage(probe),
                MediaKind.Video => _videoValidator.IsValidVideo(probe),
                MediaKind.Audio => _audioValidator.IsValidAudio(probe),
                MediaKind.Document => _fileValidator.IsValidFile(probe),
                _ => false
            };
        }

        private string GetInvalidFormatMessage(InitiateChunkedUploadCommand command)
        {
            var key = command.MediaType switch
            {
                MediaKind.Image => LocalizationKeys.Attachments.InvalidImageFormat,
                MediaKind.Video => LocalizationKeys.Attachments.InvalidVideoFormat,
                MediaKind.Audio => LocalizationKeys.Attachments.InvalidAudioFormat,
                MediaKind.Document => LocalizationKeys.Attachments.InvalidFileFormat,
                _ => LocalizationKeys.Attachments.InvalidFormat
            };

            return _localizer[key].Value;
        }
    }
}
