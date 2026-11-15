using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.AddCourseCategory
{
    public class AddCourseCategoryCommandValidator : AbstractValidator<AddCourseCategoryCommand>
    {
        private const int NameMaxLength = 150;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddCourseCategoryCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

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
            AddCourseCategoryCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var name = command.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            if (await _context.CourseCategories
                    .AnyAsync(category => category.Name == name, cancellationToken))
            {
                context.AddFailure(
                    nameof(AddCourseCategoryCommand.Name),
                    _localizer[LocalizationKeys.CourseCategories.NameAlreadyExists].Value);
            }
        }
    }
}
