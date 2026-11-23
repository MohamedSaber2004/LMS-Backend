using FluentValidation;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Commands.UpdateLearnerDevicePolicy
{
    public class UpdateLearnerDevicePolicyCommandValidator
        : AbstractValidator<UpdateLearnerDevicePolicyCommand>
    {
        public UpdateLearnerDevicePolicyCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.InactivityDays)
                .InclusiveBetween(1, LearnerDevicePolicy.MaxInactivityDays)
                .WithMessage(localizer[
                    LocalizationKeys.LearnerDevices.InactivityOutOfRange,
                    LearnerDevicePolicy.MaxInactivityDays].Value);
        }
    }
}
