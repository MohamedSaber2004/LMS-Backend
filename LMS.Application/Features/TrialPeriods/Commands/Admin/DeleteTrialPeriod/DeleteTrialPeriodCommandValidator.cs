using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.DeleteTrialPeriod
{
    public class DeleteTrialPeriodCommandValidator : AbstractValidator<DeleteTrialPeriodCommand>
    {
        public DeleteTrialPeriodCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.IdRequired].Value);
        }
    }
}
