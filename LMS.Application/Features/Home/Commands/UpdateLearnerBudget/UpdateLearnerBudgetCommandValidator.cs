using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Home.Commands.UpdateLearnerBudget
{
    public class UpdateLearnerBudgetCommandValidator : AbstractValidator<UpdateLearnerBudgetCommand>
    {
        public UpdateLearnerBudgetCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.MaxPrice)
                .GreaterThan(0m)
                .WithMessage(localizer[LocalizationKeys.Home.MaxPriceInvalid].Value);
        }
    }
}
