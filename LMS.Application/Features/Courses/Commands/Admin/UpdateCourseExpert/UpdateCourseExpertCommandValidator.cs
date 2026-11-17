using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.UpdateCourseExpert
{
    public class UpdateCourseExpertCommandValidator : AbstractValidator<UpdateCourseExpertCommand>
    {
        private const int NameMaxLength = 150;
        private const int EducationMaxLength = 300;
        private const int ContactMaxLength = 200;
        private const int CertificateFileNameMaxLength = 500;
        private const int MaxCertificateFiles = 10;
        private const int MinYears = 0;
        private const int MaxYears = 70;

        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateCourseExpertCommandValidator(
            ILmsDbContext context,
            IFileValidator fileValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _fileValidator = fileValidator;
            _localizer = localizer;

            RuleFor(command => command.ExpertId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertIdRequired].Value)
                .MustAsync((expertId, cancellationToken) =>
                    CoursesValidation.CourseExpertExistsAsync(_context, expertId, cancellationToken))
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertNotFound].Value);

            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertNameRequired].Value)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertNameRequired].Value)
                .MaximumLength(NameMaxLength)
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertNameTooLong, NameMaxLength].Value);

            RuleFor(command => command.YearsOfExperience)
                .InclusiveBetween(MinYears, MaxYears)
                .When(command => command.YearsOfExperience.HasValue)
                .WithMessage(localizer[
                    LocalizationKeys.Courses.ExpertYearsInvalid,
                    MinYears,
                    MaxYears].Value);

            RuleFor(command => command.Education)
                .MaximumLength(EducationMaxLength)
                .WithMessage(localizer[
                    LocalizationKeys.Courses.ExpertEducationTooLong,
                    EducationMaxLength].Value);

            RuleFor(command => command.Contact)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertContactRequired].Value)
                .Must(contact => !string.IsNullOrWhiteSpace(contact))
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertContactRequired].Value)
                .MaximumLength(ContactMaxLength)
                .WithMessage(localizer[
                    LocalizationKeys.Courses.ExpertContactTooLong,
                    ContactMaxLength].Value);

            RuleForEach(command => command.RemovedCertificates)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.CertificateFileNameRequired].Value)
                .MaximumLength(CertificateFileNameMaxLength)
                .WithMessage(localizer[
                    LocalizationKeys.Courses.CertificateFileNameTooLong,
                    CertificateFileNameMaxLength].Value);

            RuleForEach(command => command.CertificateFiles)
                .Custom((file, context) =>
                {
                    if (!_fileValidator.IsValidFile(file))
                    {
                        context.AddFailure(
                            nameof(UpdateCourseExpertCommand.CertificateFiles),
                            localizer[LocalizationKeys.Attachments.InvalidFileFormat].Value);
                    }
                });

            RuleFor(command => command)
                .CustomAsync(ValidateCertificateCountAsync);
        }

        private async Task ValidateCertificateCountAsync(
            UpdateCourseExpertCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var existingFiles = await _context.CourseExpertCertificates
                .AsNoTracking()
                .Where(certificate => certificate.CourseExpertId == command.ExpertId)
                .Select(certificate => certificate.FileName)
                .ToListAsync(cancellationToken);

            var removedNames = (command.RemovedCertificates ?? [])
                .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                .Select(fileName => fileName.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var removedCount = existingFiles.Count(removedNames.Contains);
            var addedCount = command.CertificateFiles?.Count ?? 0;

            if (existingFiles.Count - removedCount + addedCount > MaxCertificateFiles)
            {
                context.AddFailure(
                    nameof(UpdateCourseExpertCommand.CertificateFiles),
                    _localizer[
                        LocalizationKeys.Courses.ExpertCertificatesCountTooLarge,
                        MaxCertificateFiles].Value);
            }
        }
    }
}
