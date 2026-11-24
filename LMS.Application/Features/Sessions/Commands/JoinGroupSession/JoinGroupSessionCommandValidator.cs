using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.JoinGroupSession
{
    public class JoinGroupSessionCommandValidator : AbstractValidator<JoinGroupSessionCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public JoinGroupSessionCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
            _scheduling = options.Value;

            RuleFor(command => command.SessionId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Sessions.SessionIdRequired].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            JoinGroupSessionCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUser.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUser.UserId);

            if (command.SessionId == Guid.Empty)
            {
                return;
            }

            var session = await _context.Sessions.AsNoTracking()
                .Include(item => item.Bookings)
                .FirstOrDefaultAsync(item => item.Id == command.SessionId, cancellationToken);

            if (session is null)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.SessionNotFound].Value);
                return;
            }

            if (session.Type != SessionType.Group)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.GroupSeatsClosedByType, session.Type].Value);
                return;
            }

            if (session.Status != SessionStatus.Confirmed)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.GroupSeatsClosedByStatus, session.Status].Value);
                return;
            }

            if (session.StartsAtUtc - DateTime.UtcNow <= TimeSpan.FromHours(_scheduling.GroupJoinCutoffHours))
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[
                        LocalizationKeys.Sessions.GroupSlotCutoffPassed,
                        _scheduling.GroupJoinCutoffHours].Value);
                return;
            }

            var holdsSeat = session.Bookings.Any(booking => booking.LearnerId == learnerId
                && booking.Status == BookingStatus.Confirmed);

            if (holdsSeat)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.GroupSeatAlreadyHeld].Value);
                return;
            }

            if (!session.HasSeatAvailable())
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.GroupSeatsFull, session.SeatCapacity].Value);
                return;
            }

            if (!await SessionsValidation.InstructorIsBookableAsync(
                    _context, session.InstructorId, cancellationToken))
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.InstructorNotBookable].Value);
                return;
            }

            if (await SessionsValidation.HasLearnerOverlapAsync(
                    _context, learnerId, session.StartsAtUtc, session.EndsAtUtc, session.Id, cancellationToken))
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.LearnerBusy].Value);
                return;
            }

            var blocker = await SessionsValidation.FindLearnerBreakBlockerAsync(
                _context,
                learnerId,
                session.StartsAtUtc,
                session.EndsAtUtc,
                session.DurationMinutes,
                _scheduling,
                session.Id,
                cancellationToken);

            if (blocker is not null)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[
                        LocalizationKeys.Sessions.LearnerBreakTooShort,
                        _scheduling.BreakMinutesBetween(session.DurationMinutes, blocker.Value.DurationMinutes)].Value);
                return;
            }

            var requiredSessions = session.Credits;

            var package = await _context.LearnerPackages
                .AsNoTracking()
                .Where(lp => lp.LearnerId == learnerId
                    && lp.IsActive
                    && lp.Type == SessionType.Group
                    && lp.RemainingSessions >= requiredSessions)
                .OrderBy(lp => lp.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (package is null)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[LocalizationKeys.Sessions.InsufficientPackageHours].Value);
                return;
            }

            var packageHourlyRate = Math.Round(package.TotalPrice / package.TotalHours, 2);

            if (packageHourlyRate < session.HourlyRateSnapshot)
            {
                context.AddFailure(
                    nameof(JoinGroupSessionCommand.SessionId),
                    _localizer[
                        LocalizationKeys.Sessions.PackageDoesNotCoverInstructorRate,
                        packageHourlyRate,
                        session.HourlyRateSnapshot].Value);
            }
        }
    }
}
