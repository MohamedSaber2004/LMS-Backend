using FluentValidation;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.UploadChunk
{
    public class UploadChunkCommandValidator : AbstractValidator<UploadChunkCommand>
    {
        public UploadChunkCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.Index)
                .GreaterThanOrEqualTo(0)
                .WithMessage(localizer[LocalizationKeys.Attachments.ChunkIndexOutOfRange].Value);

            RuleFor(command => command.Content)
                .NotNull()
                .WithMessage(localizer[LocalizationKeys.Attachments.FileEmpty].Value);

            RuleFor(command => command.Length)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Attachments.FileEmpty].Value)
                .LessThanOrEqualTo(ChunkedUploadSettings.ChunkSizeBytes)
                .WithMessage(localizer[LocalizationKeys.Attachments.ChunkSizeMismatch].Value);
        }
    }
}
