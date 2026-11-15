using LMS.API.Services;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Queries.GetBookableSlots
{
    public class GetBookableSlotsQueryHandler
        : IRequestHandler<GetBookableSlotsQuery, Result<IReadOnlyCollection<BookableSlotDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public GetBookableSlotsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _scheduling = options.Value;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<BookableSlotDto>>> Handle(
            GetBookableSlotsQuery request,
            CancellationToken cancellationToken)
        {
            var durationMinutes = SessionsValidation.ResolveDurationMinutes(request.DurationMinutes);

            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                _context, _currentUserService.UserId, cancellationToken);

            var instances = await _context.AvailabilityInstances
                .AsNoTracking()
                .Where(instance => instance.InstructorId == request.InstructorId
                    && instance.IsOpen
                    && instance.Date >= request.From
                    && instance.Date <= request.To)
                .OrderBy(instance => instance.Date)
                .ThenBy(instance => instance.StartsAtUtc)
                .Select(instance => new
                {
                    instance.Id,
                    instance.Date,
                    instance.StartsAtUtc,
                    instance.EndsAtUtc
                })
                .ToListAsync(cancellationToken);

            var slots = new List<BookableSlotDto>();

            if (instances.Count > 0)
            {
                var pad = TimeSpan.FromMinutes(
                    durationMinutes + SessionsValidation.LargestBreakMinutes(_scheduling));
                var horizonStartUtc = instances.Min(instance => instance.StartsAtUtc) - pad;
                var horizonEndUtc = instances.Max(instance => instance.EndsAtUtc) + pad;

                var busyWindows = (await SessionsValidation.InstructorBusyWindowsAsync(
                    _context, request.InstructorId, horizonStartUtc, horizonEndUtc, cancellationToken)).ToList();

                if (learnerId is not null)
                {
                    busyWindows.AddRange(await SessionsValidation.LearnerBusyWindowsAsync(
                        _context, learnerId.Value, horizonStartUtc, horizonEndUtc, cancellationToken));
                }

                var earliestStartUtc = SessionsValidation.FirstBookableStartUtc(DateTime.UtcNow);

                foreach (var instance in instances)
                {
                    var pieces = SessionsValidation.BookableStartPieces(
                        instance.StartsAtUtc,
                        instance.EndsAtUtc,
                        durationMinutes,
                        _scheduling,
                        busyWindows,
                        earliestStartUtc);

                    foreach (var piece in pieces)
                    {
                        slots.Add(new BookableSlotDto
                        {
                            AvailabilityInstanceId = instance.Id,
                            Date = instance.Date,
                            StartsAtUtc = piece.StartsAtUtc,
                            EndsAtUtc = piece.EndsAtUtc.AddMinutes(durationMinutes)
                        });
                    }
                }
            }

            TimeZoneInfo? clientZone = null;
            if (!string.IsNullOrWhiteSpace(request.TimeZoneId))
            {
                TimezoneHelper.TryResolve(request.TimeZoneId, out clientZone);
            }

            var resultSlots = slots.Select(slot =>
            {
                if (clientZone != null)
                {
                    slot.TimeZoneId = clientZone.Id;
                    slot.LocalStartsAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(slot.StartsAtUtc, DateTimeKind.Utc), clientZone);
                    slot.LocalEndsAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(slot.EndsAtUtc, DateTimeKind.Utc), clientZone);
                    slot.LocalDate = DateOnly.FromDateTime(slot.LocalStartsAt.Value);
                }
                return slot;
            }).ToList();

            return Result<IReadOnlyCollection<BookableSlotDto>>.Success(
                resultSlots,
                _localizer[LocalizationKeys.Sessions.SlotsRetrieved].Value);
        }
    }
}
