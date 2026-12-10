using System.Globalization;
using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Features.Availability;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.CreateBooking
{
    public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public CreateBookingCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
            _scheduling = options.Value;

            RuleFor(command => command.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Sessions.InstructorIdRequired].Value);

            RuleFor(command => command.StartsAtUtc)
                .NotNull()
                .WithMessage(localizer[LocalizationKeys.Sessions.StartTimeRequired].Value);

            RuleFor(command => command.Type)
                .Equal(SessionType.OneToOne)
                .WithMessage(localizer[LocalizationKeys.Sessions.SessionTypeInvalid].Value);

            RuleFor(command => command.DurationMinutes)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Sessions.DurationInvalid].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            CreateBookingCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUser.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUser.UserId);

            if (command.StartsAtUtc is null)
            {
                return;
            }

            if (!await AvailabilityValidation.InstructorExistsAsync(_context, command.InstructorId, cancellationToken))
            {
                context.AddFailure(
                    nameof(CreateBookingCommand.InstructorId),
                    _localizer[LocalizationKeys.Availability.InstructorNotFound].Value);
                return;
            }

            var startsAtUtc = command.StartsAtUtc.Value;
            var requested = startsAtUtc.ToString("HH:mm", CultureInfo.InvariantCulture);
            var date = startsAtUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var durationMinutes = SessionsValidation.ResolveDurationMinutes(command.DurationMinutes);

            var pick = await SessionsValidation.ResolveRequestedWindowAsync(
                _context,
                command.InstructorId,
                learnerId,
                startsAtUtc,
                durationMinutes,
                _scheduling,
                cancellationToken);

            if (pick.Status != BookingSlotStatus.Bookable)
            {
                context.AddFailure(
                    nameof(CreateBookingCommand.StartsAtUtc),
                    UnavailableReason(pick, requested, date, durationMinutes));
                return;
            }

            if (command.Type == SessionType.Group
                && startsAtUtc - DateTime.UtcNow <= TimeSpan.FromHours(_scheduling.GroupJoinCutoffHours))
            {
                context.AddFailure(
                    nameof(CreateBookingCommand.StartsAtUtc),
                    _localizer[LocalizationKeys.Sessions.GroupSlotCutoffPassed, _scheduling.GroupJoinCutoffHours].Value);
                return;
            }

            if (command.Type == SessionType.OneToOne
                && await SessionsValidation.HasFreeTrialAsync(_context, learnerId, cancellationToken))
            {
                return;
            }

            var requiredSessions = SessionsValidation.ResolveSessionCredits(durationMinutes);
            var requiredPackageType = command.Type;
            var package = await _context.LearnerPackages
                .AsNoTracking()
                .Where(lp => lp.LearnerId == learnerId
                    && lp.IsActive
                    && lp.Type == requiredPackageType
                    && lp.RemainingSessions >= requiredSessions)
                .OrderBy(lp => lp.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (package is null)
            {
                context.AddFailure(
                    nameof(CreateBookingCommand.DurationMinutes),
                    _localizer[LocalizationKeys.Sessions.InsufficientPackageHours].Value);
                return;
            }

            var instructorHourlyRate = await _context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.Id == command.InstructorId)
                .Select(instructor => instructor.HourlyRate)
                .FirstOrDefaultAsync(cancellationToken);

            var packageHourlyRate = package.TotalPrice / package.TotalHours;

            if (packageHourlyRate < instructorHourlyRate)
            {
                context.AddFailure(
                    nameof(CreateBookingCommand.InstructorId),
                    _localizer[
                        LocalizationKeys.Sessions.PackageDoesNotCoverInstructorRate,
                        packageHourlyRate,
                        instructorHourlyRate].Value);
            }
        }

        private string UnavailableReason(
            BookingSlotPick pick,
            string requested,
            string date,
            int durationMinutes)
        {
            return pick.Status switch
            {
                BookingSlotStatus.InstructorNotBookable
                    => _localizer[LocalizationKeys.Sessions.InstructorNotBookable].Value,

                BookingSlotStatus.NoWindowsOnDate
                    => _localizer[LocalizationKeys.Sessions.NoAvailabilityOnDate, date].Value,

                BookingSlotStatus.StartTimeElapsed
                    => _localizer[LocalizationKeys.Sessions.StartTimeElapsed, requested, date].Value,

                BookingSlotStatus.TimeOutsideAvailability
                    => _localizer[
                        LocalizationKeys.Sessions.TimeOutsideAvailability,
                        requested,
                        date,
                        UtcTime(pick.FirstWindowStartsAtUtc),
                        UtcTime(pick.LastWindowEndsAtUtc),
                        durationMinutes,
                        _scheduling.BreakMinutesFor(durationMinutes)].Value,

                _ => _localizer[
                    LocalizationKeys.Sessions.RequestedTimeBlocked,
                    requested,
                    date,
                    _localizer[BlockerKey(pick.Blocker), pick.BreakGapMinutes].Value.TrimEnd('.')].Value
            };
        }

        private static string UtcTime(DateTime instantUtc)
            => instantUtc.ToString("HH:mm", CultureInfo.InvariantCulture);

        private static string BlockerKey(BookingBlocker blocker) => blocker switch
        {
            BookingBlocker.InstructorConflict => LocalizationKeys.Sessions.InstructorBusy,
            BookingBlocker.InstructorBreak => LocalizationKeys.Sessions.InstructorBreakTooShort,
            BookingBlocker.LearnerConflict => LocalizationKeys.Sessions.LearnerBusy,
            _ => LocalizationKeys.Sessions.LearnerBreakTooShort
        };
    }
}
