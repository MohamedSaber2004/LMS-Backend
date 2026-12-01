using System.ComponentModel.DataAnnotations;
using FluentValidation;
using LMS.Application.Common.Exceptions;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using AppIdentityOptions = LMS.Application.Common.Options.IdentityOptions;

namespace LMS.Application.Features.Authentication.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        private static readonly EmailAddressAttribute EmailValidator = new();
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppIdentityOptions _identityOptions;

        public LoginCommandValidator(
            UserManager<ApplicationUser> userManager,
            IOptions<AppIdentityOptions> identityOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _identityOptions = identityOptions?.Value ?? new AppIdentityOptions();

            RuleFor(x => x.DeviceId)
                .Must(deviceId => Guid.TryParse(deviceId, out _))
                .When(x => !string.IsNullOrWhiteSpace(x.DeviceId))
                .WithMessage(localizer[LocalizationKeys.Authentication.DeviceIdInvalid].Value);

            RuleFor(x => x.FcmDeviceToken)
                .MaximumLength(LMS.Application.Common.Helpers.FcmTokenHelper.MaxTokenLength)
                .When(x => !string.IsNullOrWhiteSpace(x.FcmDeviceToken))
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmTokenTooLong, LMS.Application.Common.Helpers.FcmTokenHelper.MaxTokenLength].Value);

            RuleFor(x => x.Platform)
                .IsInEnum()
                .When(x => x.Platform.HasValue)
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmPlatformInvalid].Value);

            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellationToken) =>
                {
                    if (string.IsNullOrWhiteSpace(command.Email) ||
                        string.IsNullOrWhiteSpace(command.Password) ||
                        !EmailValidator.IsValid(command.Email))
                    {
                        throw new UnAuthorizedException(LMS.Application.Localization.LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    var user = await _userManager.FindByEmailAsync(command.Email);
                    if (user == null || user.IsDeleted || !user.IsActive)
                    {
                        throw new UnAuthorizedException(LMS.Application.Localization.LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    if (await _userManager.IsLockedOutAsync(user))
                    {
                        throw new UnAuthorizedException(LMS.Application.Localization.LocalizationKeys.Authentication.AccountLocked);
                    }

                    if (_identityOptions.RequireConfirmedEmail && !await _userManager.IsEmailConfirmedAsync(user))
                    {
                        throw new UnAuthorizedException(LMS.Application.Localization.LocalizationKeys.Authentication.EmailNotConfirmed);
                    }

                    var isPasswordValid = await _userManager.CheckPasswordAsync(user, command.Password);
                    if (!isPasswordValid)
                    {
                        await _userManager.AccessFailedAsync(user);
                        throw new UnAuthorizedException(LMS.Application.Localization.LocalizationKeys.Authentication.InvalidCredentials);
                    }
                });
        }
    }
}
