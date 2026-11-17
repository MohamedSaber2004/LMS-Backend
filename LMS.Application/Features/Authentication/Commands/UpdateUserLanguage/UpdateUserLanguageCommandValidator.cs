using FluentValidation;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Authentication.Commands.UpdateUserLanguage
{
    public class UpdateUserLanguageCommandValidator : AbstractValidator<UpdateUserLanguageCommand>
    {
        public UpdateUserLanguageCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.Language)
                .Must(language => Enum.IsDefined(typeof(Language), language))
                .WithMessage(localizer[LocalizationKeys.Authentication.InvalidLanguage].Value);
        }
    }
}
