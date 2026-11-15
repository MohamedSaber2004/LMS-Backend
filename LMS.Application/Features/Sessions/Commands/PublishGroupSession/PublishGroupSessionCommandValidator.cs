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
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.PublishGroupSession
{
    public class PublishGroupSessionCommandValidator : AbstractValidator<PublishGroupSessionCommand>
    {
        public const int MinSeats = 2;
        public const int MaxSeats = 50;

        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public PublishGroupSessionCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
            _scheduling = options.Value;

            RuleFor(command => command.Title)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Sessions.GroupTitleRequired].Value)
                .MaximumLength(200)
                .WithMessage(localizer[LocalizationKeys.Sessions.GroupTitleTooLong].Value);

            RuleFor(command => command.Date)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Sessions.DateRequired].Value);

            RuleFor(command => command.StartTime)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotNull()
                .WithMessage(localizer[LocalizationKeys.Sessions.StartTimeRequired].Value)
                .GreaterThanOrEqualTo(TimeSpan.Zero)
                .LessThan(TimeSpan.FromHours(24))
                .WithMessage(localizer[LocalizationKeys.Sessions.StartTimeInvalid].Value);

            RuleFor(command => command.DurationMinutes)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Sessions.DurationInvalid].Value);

            RuleFor(command => command.SeatCapacity)
                .InclusiveBetween(MinSeats, MaxSeats)
                .WithMessage(localizer[LocalizationKeys.Sessions.GroupSeatCapacityInvalid, MinSeats, MaxSeats].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            PublishGroupSessionCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUser.UserId, cancellationToken)
                ?? throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);

            if (command.Date == default || command.StartTime is null || string.IsNullOrWhiteSpace(command.Title))
            {
                return;
            }

            var zone = await AvailabilityValidation.ResolveInstructorZoneAsync(
                _context, instructorId, cancellationToken);

            if (zone is null)
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.Date),
                    _localizer[LocalizationKeys.Availability.TimezoneUnresolved].Value);
                return;
            }

            if (command.Date < TimezoneHelper.LocalToday(zone))
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.Date),
                    _localizer[LocalizationKeys.Availability.DateInPast].Value);
                return;
            }

            var durationMinutes = SessionsValidation.ResolveDurationMinutes(command.DurationMinutes);
            var requested = command.StartTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            var date = command.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (!TimezoneHelper.TryToUtc(command.Date, command.StartTime.Value, zone, out var startsAtUtc))
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.StartTime),
                    _localizer[LocalizationKeys.Sessions.StartTimeNotInTimeZone, requested, date].Value);
                return;
            }

            var endsAtUtc = startsAtUtc.AddMinutes(durationMinutes);

            if (startsAtUtc <= DateTime.UtcNow)
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.StartTime),
                    _localizer[LocalizationKeys.Sessions.StartTimeElapsed, requested, date].Value);
                return;
            }

            if (await SessionsValidation.HasInstructorOverlapAsync(
                    _context, instructorId, startsAtUtc, endsAtUtc, null, cancellationToken))
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.StartTime),
                    _localizer[LocalizationKeys.Sessions.InstructorBusy].Value);
                return;
            }

            var blocker = await SessionsValidation.FindInstructorBreakBlockerAsync(
                _context,
                instructorId,
                startsAtUtc,
                endsAtUtc,
                durationMinutes,
                _scheduling,
                null,
                cancellationToken);

            if (blocker is not null)
            {
                context.AddFailure(
                    nameof(PublishGroupSessionCommand.StartTime),
                    _localizer[
                        LocalizationKeys.Sessions.InstructorBreakTooShort,
                        _scheduling.BreakMinutesBetween(durationMinutes, blocker.Value.DurationMinutes)].Value);
            }
        }
    }
}
