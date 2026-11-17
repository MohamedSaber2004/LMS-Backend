using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.DeleteCourseExpert
{
    public class DeleteCourseExpertCommandValidator : AbstractValidator<DeleteCourseExpertCommand>
    {
        private readonly ILmsDbContext _context;

        public DeleteCourseExpertCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;

            RuleFor(command => command.ExpertId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertIdRequired].Value)
                .MustAsync((expertId, cancellationToken) =>
                    CoursesValidation.CourseExpertExistsAsync(_context, expertId, cancellationToken))
                .WithMessage(localizer[LocalizationKeys.Courses.ExpertNotFound].Value);
        }
    }
}
