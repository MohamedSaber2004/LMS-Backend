using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Commands.DeleteLearnerDevice
{
    public class DeleteLearnerDeviceCommandValidator
        : AbstractValidator<DeleteLearnerDeviceCommand>
    {
        public DeleteLearnerDeviceCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.LearnerId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.LearnerDevices.LearnerNotFound].Value);

            RuleFor(command => command.DeviceId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.LearnerDevices.DeviceNotFound].Value);
        }
    }
}
