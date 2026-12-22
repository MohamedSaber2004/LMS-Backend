using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Queries.GetTeacherScheduleSegments
{
    public class GetTeacherScheduleSegmentsQueryHandler
        : IRequestHandler<GetTeacherScheduleSegmentsQuery, Result<TeacherScheduleDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public GetTeacherScheduleSegmentsQueryHandler(
            ILmsDbContext context,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _scheduling = options.Value;
            _localizer = localizer;
        }

        public async Task<Result<TeacherScheduleDto>> Handle(
            GetTeacherScheduleSegmentsQuery request,
            CancellationToken cancellationToken)
        {
            var isOnVacation = await _context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.Id == request.InstructorId)
                .Select(instructor => instructor.VacationMode)
                .FirstOrDefaultAsync(cancellationToken);

            if (isOnVacation)
            {
                var emptyDays = new List<TeacherScheduleDayDto>();
                for (var date = request.From; date <= request.To; date = date.AddDays(1))
                {
                    emptyDays.Add(new TeacherScheduleDayDto { Date = date });
                }

                return Result<TeacherScheduleDto>.Success(
                    new TeacherScheduleDto
                    {
                        From = request.From,
                        To = request.To,
                        IsOnVacation = true,
                        Days = emptyDays
                    },
                    _localizer[LocalizationKeys.Sessions.TeacherScheduleRetrieved].Value);
            }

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

            var sessions = new List<BusySession>();

            if (instances.Count > 0)
            {
                var horizonStartUtc = instances.Min(instance => instance.StartsAtUtc);
                var horizonEndUtc = instances.Max(instance => instance.EndsAtUtc);

                var busy = await _context.Sessions
                    .AsNoTracking()
                    .Where(session => session.InstructorId == request.InstructorId
                        && session.Status == SessionStatus.Confirmed
                        && session.StartsAtUtc < horizonEndUtc
                        && session.EndsAtUtc > horizonStartUtc)
                    .OrderBy(session => session.StartsAtUtc)
                    .Select(session => new
                    {
                        session.StartsAtUtc,
                        session.EndsAtUtc,
                        session.DurationMinutes
                    })
                    .ToListAsync(cancellationToken);

                sessions = busy
                    .Select(session => new BusySession(
                        session.StartsAtUtc,
                        session.EndsAtUtc,
                        session.DurationMinutes))
                    .ToList();
            }

            var days = new List<TeacherScheduleDayDto>();

            for (var date = request.From; date <= request.To; date = date.AddDays(1))
            {
                days.Add(new TeacherScheduleDayDto
                {
                    Date = date,
                    Windows = instances
                        .Where(instance => instance.Date == date)
                        .Select(instance => new TeacherScheduleWindowDto
                        {
                            AvailabilityInstanceId = instance.Id,
                            Segments = SplitIntoPieces(
                                instance.StartsAtUtc,
                                instance.EndsAtUtc,
                                sessions)
                        })
                        .ToArray()
                });
            }

            var response = new TeacherScheduleDto
            {
                From = request.From,
                To = request.To,
                IsOnVacation = false,
                Days = days
            };

            return Result<TeacherScheduleDto>.Success(
                response,
                _localizer[LocalizationKeys.Sessions.TeacherScheduleRetrieved].Value);
        }

        private IReadOnlyCollection<TeacherScheduleSegmentDto> SplitIntoPieces(
            DateTime windowStartsAtUtc,
            DateTime windowEndsAtUtc,
            IReadOnlyCollection<BusySession> sessions)
        {
            var bookedBlocks = sessions
                .Where(session => session.StartsAtUtc < windowEndsAtUtc && session.EndsAtUtc > windowStartsAtUtc)
                .Select(session => (
                    Start: session.StartsAtUtc > windowStartsAtUtc ? session.StartsAtUtc : windowStartsAtUtc,
                    End: BookedBlockEnd(session, windowEndsAtUtc)))
                .Where(block => block.Start < block.End)
                .OrderBy(block => block.Start)
                .ToList();

            var segments = new List<TeacherScheduleSegmentDto>();
            var cursor = windowStartsAtUtc;

            foreach (var (start, end) in bookedBlocks)
            {
                if (start > cursor)
                {
                    segments.Add(new TeacherScheduleSegmentDto
                    {
                        StartsAtUtc = DateTime.SpecifyKind(cursor, DateTimeKind.Utc),
                        EndsAtUtc = DateTime.SpecifyKind(start, DateTimeKind.Utc),
                        IsBooked = false
                    });
                }

                var last = segments.Count > 0 ? segments[segments.Count - 1] : null;

                if (last is not null && last.IsBooked && last.EndsAtUtc >= start)
                {
                    if (end > last.EndsAtUtc)
                    {
                        last.EndsAtUtc = end;
                    }
                }
                else
                {
                    segments.Add(new TeacherScheduleSegmentDto
                    {
                        StartsAtUtc = DateTime.SpecifyKind(start, DateTimeKind.Utc),
                        EndsAtUtc = DateTime.SpecifyKind(end, DateTimeKind.Utc),
                        IsBooked = true
                    });
                }

                if (end > cursor)
                {
                    cursor = end;
                }
            }

            if (cursor < windowEndsAtUtc)
            {
                segments.Add(new TeacherScheduleSegmentDto
                {
                    StartsAtUtc = DateTime.SpecifyKind(cursor, DateTimeKind.Utc),
                    EndsAtUtc = DateTime.SpecifyKind(windowEndsAtUtc, DateTimeKind.Utc),
                    IsBooked = false
                });
            }

            return segments;
        }

        private DateTime BookedBlockEnd(BusySession session, DateTime windowEndsAtUtc)
        {
            var blockEnd = session.EndsAtUtc.AddMinutes(
                _scheduling.BreakMinutesFor(session.DurationMinutes));

            return blockEnd < windowEndsAtUtc ? blockEnd : windowEndsAtUtc;
        }

        private readonly record struct BusySession(
            DateTime StartsAtUtc,
            DateTime EndsAtUtc,
            int DurationMinutes);
    }
}
