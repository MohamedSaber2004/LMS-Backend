using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.AddCourseExpert
{
    public class AddCourseExpertCommandValidator : AbstractValidator<AddCourseExpertCommand>
    {
        private const int NameMaxLength = 150;
        private const int EducationMaxLength = 300;
        private const int ContactMaxLength = 200;
        private const int MaxCertificateFiles = 10;
        private const int MinYears = 0;
        private const int MaxYears = 70;

        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;

        public AddCourseExpertCommandValidator(
            ILmsDbContext context,
            IFileValidator fileValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _fileValidator = fileValidator;

            RuleFor(command => command.CourseId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.CourseIdRequired].Value)
                .MustAsync((courseId, cancellationToken) =>
                    CoursesValidation.CourseExistsAsync(_context, courseId, cancellationToken))
                .WithMessage(localizer[LocalizationKeys.Courses.CourseNotFound].Value);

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

            RuleFor(command => command.CertificateFiles)
                .Must(files => files is null || files.Count <= MaxCertificateFiles)
                .WithMessage(localizer[
                    LocalizationKeys.Courses.ExpertCertificatesCountTooLarge,
                    MaxCertificateFiles].Value);

            RuleForEach(command => command.CertificateFiles)
                .Custom((file, context) =>
                {
                    if (!_fileValidator.IsValidFile(file))
                    {
                        context.AddFailure(
                            nameof(AddCourseExpertCommand.CertificateFiles),
                            localizer[LocalizationKeys.Attachments.InvalidFileFormat].Value);
                    }
                });
        }
    }
}
