using FluentValidation;
using LMS.Application.Common.Helpers;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.RegisterFcmToken
{
    public class RegisterFcmTokenCommandValidator : AbstractValidator<RegisterFcmTokenCommand>
    {
        public RegisterFcmTokenCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.FcmDeviceToken)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmTokenRequired].Value)
                .MaximumLength(FcmTokenHelper.MaxTokenLength)
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmTokenTooLong, FcmTokenHelper.MaxTokenLength].Value);

            RuleFor(command => command.Platform)
                .IsInEnum()
                .When(command => command.Platform.HasValue)
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmPlatformInvalid].Value);
        }
    }
}
