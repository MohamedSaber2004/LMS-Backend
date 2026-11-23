using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Commands.ResetLearnerDevices
{
    public class ResetLearnerDevicesCommandValidator
        : AbstractValidator<ResetLearnerDevicesCommand>
    {
        public ResetLearnerDevicesCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.LearnerId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.LearnerDevices.LearnerNotFound].Value);
        }
    }
}
