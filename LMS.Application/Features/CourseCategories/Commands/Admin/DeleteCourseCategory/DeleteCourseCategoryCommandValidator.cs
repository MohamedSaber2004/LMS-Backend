using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.DeleteCourseCategory
{
    public class DeleteCourseCategoryCommandValidator : AbstractValidator<DeleteCourseCategoryCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteCourseCategoryCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.CourseCategories.CategoryIdRequired].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateUnusedAsync);
        }

        private async Task ValidateUnusedAsync(
            DeleteCourseCategoryCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (command.Id == Guid.Empty)
            {
                return;
            }

            var courseCount = await _context.Courses
                .CountAsync(course => course.CategoryId == command.Id, cancellationToken);

            if (courseCount > 0)
            {
                context.AddFailure(
                    nameof(DeleteCourseCategoryCommand.Id),
                    _localizer[LocalizationKeys.CourseCategories.CategoryInUse, courseCount].Value);
            }
        }
    }
}
