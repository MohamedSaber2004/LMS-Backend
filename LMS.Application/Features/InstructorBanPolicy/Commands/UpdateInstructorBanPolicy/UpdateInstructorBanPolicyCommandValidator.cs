using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorBanPolicy.Commands.UpdateInstructorBanPolicy
{
    public class UpdateInstructorBanPolicyCommandValidator
        : AbstractValidator<UpdateInstructorBanPolicyCommand>
    {
        public UpdateInstructorBanPolicyCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.DurationHours)
                .InclusiveBetween(1, LMS.Domain.Entities.InstructorBanPolicy.MaxDurationHours)
                .WithMessage(localizer[
                    LocalizationKeys.InstructorBanPolicy.DurationOutOfRange,
                    LMS.Domain.Entities.InstructorBanPolicy.MaxDurationHours].Value);
        }
    }
}
