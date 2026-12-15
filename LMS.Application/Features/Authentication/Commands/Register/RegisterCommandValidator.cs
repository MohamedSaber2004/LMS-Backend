using System.ComponentModel.DataAnnotations;
using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using AppIdentityOptions = LMS.Application.Common.Options.IdentityOptions;

namespace LMS.Application.Features.Authentication.Commands.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        private const int FullNameMaxLength = 200;
        private const int SpecializationMaxLength = 150;
        private const int BioMaxLength = 2000;
        private const int BioMinLength = 30;
        private const int EducationMaxLength = 500;
        private const int LinkedInUrlMaxLength = 500;
        private const int ProfilePictureUrlMaxLength = 500;
        private const int MinYearsOfExperience = 0;
        private const int MaxYearsOfExperience = 60;
        private const decimal MaxHourlyRate = 10000m;

        private static readonly EmailAddressAttribute EmailValidator = new();

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IVideoValidator _videoValidator;
        private readonly IEmailService _emailService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly int _passwordMinLength;

        public RegisterCommandValidator(
            UserManager<ApplicationUser> userManager,
            ILmsDbContext context,
            IFileValidator fileValidator,
            IVideoValidator videoValidator,
            IEmailService emailService,
            IOptions<AppIdentityOptions> identityOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _context = context;
            _fileValidator = fileValidator;
            _videoValidator = videoValidator;
            _emailService = emailService;
            _localizer = localizer;
            _passwordMinLength = identityOptions?.Value?.RequiredLength > 0
                ? identityOptions.Value.RequiredLength
                : 8;

            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.FullNameRequired].Value)
                .MaximumLength(FullNameMaxLength)
                .WithMessage(localizer[LocalizationKeys.Authentication.FullNameTooLong, FullNameMaxLength].Value);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.EmailRequired].Value)
                .Must(email => string.IsNullOrWhiteSpace(email) || EmailValidator.IsValid(email))
                .WithMessage(localizer[LocalizationKeys.Authentication.InvalidEmailFormat].Value);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.PasswordRequired].Value)
                .MinimumLength(_passwordMinLength)
                .WithMessage(localizer[LocalizationKeys.Authentication.PasswordTooShort, _passwordMinLength].Value);

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.ConfirmPasswordRequired].Value)
                .Equal(x => x.Password)
                .WithMessage(localizer[LocalizationKeys.Authentication.PasswordsDoNotMatch].Value);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.PhoneNumberRequired].Value)
                .Must(PhoneNumberValidationHelper.IsValid)
                .WithMessage(localizer[LocalizationKeys.Authentication.InvalidPhoneNumber].Value);

            RuleFor(x => x.CountryId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Authentication.CountryRequired].Value);

            RuleFor(x => x.Role)
                .Must(role => role == UserType.Learner || role == UserType.Instructor)
                .WithMessage(localizer[LocalizationKeys.Authentication.InvalidRegistrationRole].Value);

            RuleFor(x => x.ProfilePictureUrl)
                .MaximumLength(ProfilePictureUrlMaxLength)
                .WithMessage(localizer[LocalizationKeys.Authentication.ProfilePictureUrlTooLong, ProfilePictureUrlMaxLength].Value)
                .When(x => !string.IsNullOrWhiteSpace(x.ProfilePictureUrl));

            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellationToken) =>
                {
                    var email = command.Email?.Trim();
                    var isEmailValid = !string.IsNullOrWhiteSpace(email) && EmailValidator.IsValid(email);

                    if (isEmailValid)
                    {
                        var existingUser = await _userManager.FindByEmailAsync(email!);
                        existingUser ??= await _userManager.FindByNameAsync(email!);

                        if (existingUser is not null && !existingUser.IsDeleted)
                        {
                            context.AddFailure(
                                nameof(RegisterCommand.Email),
                                _localizer[LocalizationKeys.Authentication.EmailAlreadyRegistered].Value);
                        }
                    }

                    var phone = PhoneNumberValidationHelper.Normalize(command.PhoneNumber);
                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        var phoneInUse = await _context.ApplicationUsers
                            .AnyAsync(user => user.PhoneNumber == phone, cancellationToken);

                        if (phoneInUse)
                        {
                            context.AddFailure(
                                nameof(RegisterCommand.PhoneNumber),
                                _localizer[LocalizationKeys.Authentication.PhoneNumberAlreadyRegistered].Value);
                        }
                    }

                    if (command.CountryId != Guid.Empty)
                    {
                        var countryExists = await _context.Countries
                            .AnyAsync(country => country.Id == command.CountryId, cancellationToken);

                        if (!countryExists)
                        {
                            context.AddFailure(
                                nameof(RegisterCommand.CountryId),
                                _localizer[LocalizationKeys.Authentication.CountryNotFound].Value);
                        }
                    }

                    if (string.IsNullOrWhiteSpace(command.Password)
                        || string.IsNullOrWhiteSpace(command.ConfirmPassword)
                        || command.Password != command.ConfirmPassword)
                    {
                        return;
                    }

                    var passwordProbe = new ApplicationUser
                    {
                        UserName = email,
                        Email = email
                    };

                    if (!await AuthenticationValidationHelper.MeetsPasswordPolicyAsync(
                            _userManager,
                            passwordProbe,
                            command.Password))
                    {
                        context.AddFailure(
                            nameof(RegisterCommand.Password),
                            _localizer[LocalizationKeys.Authentication.PasswordRequirementsNotMet].Value);
                    }
                });

            When(x => x.Role == UserType.Learner && x.HourlyRate.HasValue, () =>
            {
                RuleFor(x => x.HourlyRate)
                    .Must(rate => rate is null || rate.Value > 0m)
                    .WithMessage(localizer[LocalizationKeys.Authentication.HourlyRateRequired].Value)
                    .Must(rate => rate is null || rate.Value <= MaxHourlyRate)
                    .WithMessage(localizer[LocalizationKeys.Authentication.HourlyRateTooLarge, MaxHourlyRate].Value);
            });

            When(x => x.Role == UserType.Instructor, () =>
            {
                RuleFor(x => x)
                    .Custom((_, context) =>
                    {
                        if (!_emailService.IsConfigured)
                        {
                            context.AddFailure(_localizer[LocalizationKeys.ExceptionMessages.EmailServiceNotConfigured].Value);
                        }
                    });

                RuleFor(x => x.Specialization)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.Authentication.SpecializationRequired].Value)
                    .MaximumLength(SpecializationMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Authentication.SpecializationTooLong, SpecializationMaxLength].Value);

                RuleFor(x => x.Bio)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.Authentication.BioRequired].Value)
                    .MinimumLength(BioMinLength)
                    .WithMessage(localizer[LocalizationKeys.Authentication.BioTooShort, BioMinLength].Value)
                    .MaximumLength(BioMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Authentication.BioTooLong, BioMaxLength].Value);

                RuleFor(x => x.YearsOfExperience)
                    .NotNull()
                    .WithMessage(localizer[LocalizationKeys.Authentication.YearsOfExperienceRequired].Value)
                    .Must(value => value.HasValue
                        && value.Value >= MinYearsOfExperience
                        && value.Value <= MaxYearsOfExperience)
                    .WithMessage(localizer[
                        LocalizationKeys.Authentication.InvalidYearsOfExperience,
                        MinYearsOfExperience,
                        MaxYearsOfExperience].Value);

                RuleFor(x => x.HourlyRate)
                    .NotNull()
                    .WithMessage(localizer[LocalizationKeys.Authentication.HourlyRateRequired].Value)
                    .Must(rate => rate is null || rate.Value > 0m)
                    .WithMessage(localizer[LocalizationKeys.Authentication.HourlyRateRequired].Value)
                    .Must(rate => rate is null || rate.Value <= MaxHourlyRate)
                    .WithMessage(localizer[LocalizationKeys.Authentication.HourlyRateTooLarge, MaxHourlyRate].Value);

                RuleFor(x => x.Education)
                    .NotEmpty()
                    .WithMessage(localizer[LocalizationKeys.Authentication.EducationRequired].Value)
                    .MaximumLength(EducationMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Authentication.EducationTooLong, EducationMaxLength].Value);

                RuleFor(x => x.LinkedInUrl)
                    .MaximumLength(LinkedInUrlMaxLength)
                    .WithMessage(localizer[LocalizationKeys.Authentication.LinkedInUrlTooLong, LinkedInUrlMaxLength].Value)
                    .Must(BeValidUrl)
                    .WithMessage(localizer[LocalizationKeys.Authentication.InvalidLinkedInUrl].Value)
                    .When(x => !string.IsNullOrWhiteSpace(x.LinkedInUrl));

                RuleFor(x => x.Certificates)
                    .Custom(ValidateCertificates);

                RuleFor(x => x.IntroVideo)
                    .Custom(ValidateIntroVideo);
            });
        }

        private void ValidateIntroVideo(string? fileName, CustomContext context)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            if (!TryResolveStoredPath(fileName, MediaKind.Video, out var storedPath))
            {
                context.AddFailure(
                    nameof(RegisterCommand.IntroVideo),
                    _localizer[LocalizationKeys.Authentication.InvalidIntroVideoFile].Value);
                return;
            }

            if (!_videoValidator.VideoIsExisted(storedPath))
            {
                context.AddFailure(
                    nameof(RegisterCommand.IntroVideo),
                    _localizer[LocalizationKeys.Authentication.IntroVideoFileNotFound].Value);
            }
        }

        private void ValidateCertificates(List<string>? files, CustomContext context)
        {
            if (files is null || files.Count == 0)
            {
                context.AddFailure(
                    nameof(RegisterCommand.Certificates),
                    _localizer[LocalizationKeys.Authentication.CertificatesRequired].Value);
                return;
            }

            var storedPaths = new List<string>(files.Count);
            foreach (var file in files)
            {
                if (!TryResolveStoredPath(file, MediaKind.Document, out var storedPath))
                {
                    context.AddFailure(
                        nameof(RegisterCommand.Certificates),
                        _localizer[LocalizationKeys.Authentication.InvalidCertificateFile].Value);
                    return;
                }

                storedPaths.Add(storedPath);
            }

            if (storedPaths.Any(path => !_fileValidator.FileIsExisted(path)))
            {
                context.AddFailure(
                    nameof(RegisterCommand.Certificates),
                    _localizer[LocalizationKeys.Authentication.CertificateFileNotFound].Value);
            }
        }

        private static bool TryResolveStoredPath(string? token, MediaKind expectedKind, out string storedPath)
        {
            storedPath = string.Empty;

            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            var value = token.Trim();
            if (!IsSafeStoredName(value))
            {
                return false;
            }

            var expectedPlace = (int)expectedKind;
            var prefixIndex = value.IndexOf('_');

            if (prefixIndex > 0 && int.TryParse(value.AsSpan(0, prefixIndex), out var place))
            {
                if (place != expectedPlace)
                {
                    return false;
                }

                value = value[(prefixIndex + 1)..];
                if (!IsSafeStoredName(value))
                {
                    return false;
                }
            }

            var folder = UploadPaths.GetPath(expectedPlace);
            if (string.IsNullOrWhiteSpace(folder))
            {
                return false;
            }

            storedPath = BuildStoredPath(folder, value);
            return true;
        }

        private static bool IsSafeStoredName(string fileName)
        {
            return fileName != "."
                && fileName != ".."
                && fileName == Path.GetFileName(fileName)
                && fileName.IndexOfAny(['/', '\\']) < 0;
        }

        private static string BuildStoredPath(string folder, string fileName)
        {
            return string.IsNullOrWhiteSpace(folder)
                ? fileName
                : $"{folder.TrimEnd('/', '\\')}/{fileName}";
        }

        private static bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
