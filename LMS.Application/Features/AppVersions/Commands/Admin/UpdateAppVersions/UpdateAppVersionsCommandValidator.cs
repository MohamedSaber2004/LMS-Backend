using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.AppVersions.Commands.Admin.UpdateAppVersions
{
    public class UpdateAppVersionsCommandValidator : AbstractValidator<UpdateAppVersionsCommand>
    {
        public UpdateAppVersionsCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.Android)
                .NotNull()
                .SetValidator(new AppVersionInputValidator(localizer));

            RuleFor(command => command.Ios)
                .NotNull()
                .SetValidator(new AppVersionInputValidator(localizer));
        }

        private sealed class AppVersionInputValidator : AbstractValidator<AppVersionInput>
        {
            private const int VersionMaxLength = 20;
            public AppVersionInputValidator(IStringLocalizer<Messages> localizer)
            {
                RuleFor(input => input.LatestVersion)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.AppVersions.LatestVersionRequired].Value)
                    .MaximumLength(VersionMaxLength)
                    .WithMessage(localizer[LocalizationKeys.AppVersions.InvalidVersion].Value)
                    .Must(IsValidVersion)
                    .WithMessage(localizer[LocalizationKeys.AppVersions.InvalidVersion].Value);

                RuleFor(input => input.MinimumVersion)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.AppVersions.MinimumVersionRequired].Value)
                    .MaximumLength(VersionMaxLength)
                    .WithMessage(localizer[LocalizationKeys.AppVersions.InvalidVersion].Value)
                    .Must(IsValidVersion)
                    .WithMessage(localizer[LocalizationKeys.AppVersions.InvalidVersion].Value);

                RuleFor(input => input)
                    .Must(input =>
                        !IsValidVersion(input.LatestVersion)
                        || !IsValidVersion(input.MinimumVersion)
                        || Version.Parse(input.MinimumVersion).CompareTo(Version.Parse(input.LatestVersion)) <= 0)
                    .WithMessage(localizer[LocalizationKeys.AppVersions.MinimumVersionTooHigh].Value);
            }

            private static bool IsValidVersion(string version) =>
                !string.IsNullOrWhiteSpace(version) && Version.TryParse(version, out _);
        }
    }
}
