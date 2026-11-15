using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.UpdateCourseCategory
{
    public class UpdateCourseCategoryCommandValidator : AbstractValidator<UpdateCourseCategoryCommand>
    {
        private const int NameMaxLength = 150;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateCourseCategoryCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.CourseCategories.CategoryIdRequired].Value);

            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.CourseCategories.NameRequired].Value)
                .MaximumLength(NameMaxLength)
                .WithMessage(localizer[LocalizationKeys.CourseCategories.NameTooLong, NameMaxLength].Value);

            RuleFor(command => command.Order)
                .GreaterThanOrEqualTo(0)
                .WithMessage(localizer[LocalizationKeys.CourseCategories.OrderMustBeNonNegative].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateNameIsFreeAsync);
        }

        private async Task ValidateNameIsFreeAsync(
            UpdateCourseCategoryCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var name = command.Name?.Trim();

            if (command.Id == Guid.Empty || string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            if (await _context.CourseCategories
                    .AnyAsync(category => category.Id != command.Id && category.Name == name, cancellationToken))
            {
                context.AddFailure(
                    nameof(UpdateCourseCategoryCommand.Name),
                    _localizer[LocalizationKeys.CourseCategories.NameAlreadyExists].Value);
            }
        }
    }
}
