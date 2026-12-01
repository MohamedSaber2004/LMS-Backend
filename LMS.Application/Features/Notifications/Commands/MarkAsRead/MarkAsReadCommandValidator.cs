using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.MarkAsRead
{
    public class MarkAsReadCommandValidator : AbstractValidator<MarkAsReadCommand>
    {
        public MarkAsReadCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.NotificationId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Notifications.NotFound].Value);
        }
    }
}
