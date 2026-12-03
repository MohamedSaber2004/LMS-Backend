using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetTeacherScheduleSegments
{
    public class GetTeacherScheduleSegmentsQueryValidator : AbstractValidator<GetTeacherScheduleSegmentsQuery>
    {
        private const int MaxRangeDays = 92;

        public GetTeacherScheduleSegmentsQueryValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            RuleFor(query => query.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Sessions.InstructorIdRequired].Value);

            RuleFor(query => query)
                .Must(query => query.From != default && query.To != default)
                .WithMessage(localizer[LocalizationKeys.Sessions.DateRangeRequired].Value);

            RuleFor(query => query.To)
                .GreaterThanOrEqualTo(query => query.From)
                .WithMessage(localizer[LocalizationKeys.Sessions.DateRangeInvalid].Value);

            RuleFor(query => query)
                .Must(query => (query.To.DayNumber - query.From.DayNumber) + 1 <= MaxRangeDays)
                .WithMessage(localizer[LocalizationKeys.Sessions.DateRangeTooLarge, MaxRangeDays].Value);

            RuleFor(query => query.InstructorId)
                .MustAsync((instructorId, cancellationToken) => instructorId != Guid.Empty
                    ? context.Instructors.AnyAsync(
                        instructor => instructor.Id == instructorId
                            && instructor.User.IsActive
                            && instructor.Application != null
                            && instructor.Application.Status == InstructorApplicationStatus.Approved,
                        cancellationToken)
                    : Task.FromResult(false))
                .WithMessage(localizer[LocalizationKeys.Sessions.InstructorNotBookable].Value);
        }
    }
}
