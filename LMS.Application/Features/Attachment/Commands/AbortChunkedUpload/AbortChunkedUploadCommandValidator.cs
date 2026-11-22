using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.AbortChunkedUpload
{
    public class AbortChunkedUploadCommandValidator : AbstractValidator<AbortChunkedUploadCommand>
    {
        public AbortChunkedUploadCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.UploadId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Attachments.ChunkedUploadNotFound].Value);
        }
    }
}
