using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Policies.Commands.Admin.UpdatePolicy
{
    public class UpdatePolicyCommandValidator : AbstractValidator<UpdatePolicyCommand>
    {
        private const int TitleMaxLength = 200;
        private const int SectionTitleMaxLength = 200;
        private const int SectionBodyMaxLength = 20000;
        private const int MaxSections = 50;

        public UpdatePolicyCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.Title)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Policies.TitleRequired].Value)
                .Must(title => !string.IsNullOrWhiteSpace(title))
                .WithMessage(localizer[LocalizationKeys.Policies.TitleRequired].Value)
                .MaximumLength(TitleMaxLength)
                .WithMessage(localizer[LocalizationKeys.Policies.TitleTooLong, TitleMaxLength].Value);

            RuleFor(command => command.Sections)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Policies.SectionsRequired].Value)
                .Must(sections => sections.Count <= MaxSections)
                .WithMessage(localizer[LocalizationKeys.Policies.TooManySections, MaxSections].Value);

            RuleForEach(command => command.Sections).ChildRules(section =>
            {
                section.RuleFor(item => item.Title)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionTitleRequired].Value)
                    .Must(title => !string.IsNullOrWhiteSpace(title))
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionTitleRequired].Value)
                    .MaximumLength(SectionTitleMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionTitleTooLong, SectionTitleMaxLength].Value);

                section.RuleFor(item => item.Body)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionBodyRequired].Value)
                    .Must(body => !string.IsNullOrWhiteSpace(body))
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionBodyRequired].Value)
                    .MaximumLength(SectionBodyMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Policies.SectionBodyTooLong, SectionBodyMaxLength].Value);
            });
        }
    }
}
