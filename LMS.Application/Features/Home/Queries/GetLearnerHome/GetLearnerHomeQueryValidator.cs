using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Home.Queries.GetLearnerHome
{
    public class GetLearnerHomeQueryValidator : AbstractValidator<GetLearnerHomeQuery>
    {
        public GetLearnerHomeQueryValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(query => query.MaxPrice)
                .GreaterThan(0m)
                .WithMessage(localizer[LocalizationKeys.Home.MaxPriceInvalid].Value)
                .When(query => query.MaxPrice.HasValue);
        }
    }
}
