using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment.Commands.CompleteChunkedUpload
{
    public class CompleteChunkedUploadCommandValidator : AbstractValidator<CompleteChunkedUploadCommand>
    {
        public CompleteChunkedUploadCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.UploadId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Attachments.ChunkedUploadNotFound].Value);
        }
    }
}
