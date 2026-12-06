using System.Text.Json;
using FluentValidation;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Options;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Authentication.Commands.SignInWithGoogle
{
    public class SignInWithGoogleCommandValidator : AbstractValidator<SignInWithGoogleCommand>
    {
        private static readonly HttpClient HttpClient = new();
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GoogleAuthSettings _googleAuthSettings;

        public SignInWithGoogleCommandValidator(
            UserManager<ApplicationUser> userManager,
            IOptions<GoogleAuthSettings> googleAuthOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _googleAuthSettings = googleAuthOptions?.Value ?? new GoogleAuthSettings();

            RuleFor(x => x.DeviceId)
                .Must(deviceId => Guid.TryParse(deviceId, out _))
                .When(x => !string.IsNullOrWhiteSpace(x.DeviceId))
                .WithMessage(localizer[LocalizationKeys.Authentication.DeviceIdInvalid].Value);

            RuleFor(x => x.DeviceToken)
                .MaximumLength(FcmTokenHelper.MaxTokenLength)
                .When(x => !string.IsNullOrWhiteSpace(x.DeviceToken))
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmTokenTooLong, FcmTokenHelper.MaxTokenLength].Value);

            RuleFor(x => x.Platform)
                .IsInEnum()
                .When(x => x.Platform.HasValue)
                .WithMessage(localizer[LocalizationKeys.Notifications.FcmPlatformInvalid].Value);

            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellationToken) =>
                {
                    if (string.IsNullOrWhiteSpace(command.Token))
                    {
                        throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    string? email;
                    try
                    {
                        var response = await HttpClient.GetAsync(
                            $"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(command.Token)}",
                            cancellationToken);
                        if (!response.IsSuccessStatusCode)
                            throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);

                        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                        var root = doc.RootElement;

                        if (!string.IsNullOrWhiteSpace(_googleAuthSettings.WebClientId) &&
                            (!root.TryGetProperty("aud", out var aud) || aud.GetString() != _googleAuthSettings.WebClientId))
                        {
                            throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
                        }

                        email = root.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
                    }
                    catch (UnAuthorizedException) { throw; }
                    catch
                    {
                        throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    var user = await _userManager.FindByEmailAsync(email.Trim());
                    if (user == null || user.IsDeleted || !user.IsActive)
                    {
                        throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
                    }

                    if (await _userManager.IsLockedOutAsync(user))
                    {
                        throw new UnAuthorizedException(LocalizationKeys.Authentication.AccountLocked);
                    }
                });
        }
    }
}
