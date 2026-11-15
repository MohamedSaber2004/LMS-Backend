using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetSessionAttendanceSheet
{
    public class GetSessionAttendanceSheetQueryHandler
        : IRequestHandler<GetSessionAttendanceSheetQuery, Result<SessionAttendanceSheetDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetSessionAttendanceSheetQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<SessionAttendanceSheetDto>> Handle(
            GetSessionAttendanceSheetQuery request,
            CancellationToken cancellationToken)
        {
            if (!ActorOwnership.HasAdminBoardAccess(_currentUserService, AdminPermission.SessionsRead))
            {
                throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);
            }

            var session = await _context.Sessions
                .AsNoTracking()
                .Include(item => item.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(item => item.Bookings)
                    .ThenInclude(booking => booking.Learner)
                        .ThenInclude(learner => learner.User)
                .Include(item => item.Attendances)
                .FirstOrDefaultAsync(item => item.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var hostJoins = await _context.LiveRooms
                .AsNoTracking()
                .Where(room => room.SessionId == session.Id)
                .SelectMany(room => room.Participants
                    .Where(participant => participant.Role == ParticipantRole.Host),
                    (room, participant) => new
                    {
                        participant.JoinedAtUtc,
                        participant.LeftAtUtc
                    })
                .ToListAsync(cancellationToken);

            var sheet = new SessionAttendanceSheetDto
            {
                SessionId = session.Id,
                Type = session.Type,
                Status = session.Status,
                StartsAtUtc = session.StartsAtUtc,
                EndsAtUtc = session.EndsAtUtc,
                DurationMinutes = session.DurationMinutes,
                SeatCapacity = session.SeatCapacity,
                SeatsBooked = session.SeatsBooked,
                InstructorId = session.InstructorId,
                InstructorFullName = session.Instructor?.User?.FullName ?? string.Empty,
                InstructorEmail = session.Instructor?.User?.Email ?? string.Empty,
                InstructorAttendance = new HostAttendanceDto
                {
                    WasPresent = hostJoins.Count > 0,
                    JoinedAtUtc = hostJoins.Count == 0
                        ? null
                        : hostJoins.Min(join => join.JoinedAtUtc),
                    LeftAtUtc = hostJoins.Count == 0 || hostJoins.Any(join => join.LeftAtUtc == null)
                        ? null
                        : hostJoins.Max(join => join.LeftAtUtc!.Value)
                },
                Rows = session.Bookings
                    .OrderBy(booking => booking.CreatedAt)
                    .Select(booking =>
                    {
                        var attendance = session.Attendances
                            .FirstOrDefault(item => item.LearnerId == booking.LearnerId);

                        return new SessionParticipantDto
                        {
                            BookingId = booking.Id,
                            LearnerId = booking.LearnerId,
                            UserId = booking.Learner.UserId,
                            FullName = booking.Learner.User.FullName,
                            ProfilePictureUrl = booking.Learner.User.ProfilePictureUrl,
                            BookingStatus = booking.Status,
                            BookedAt = booking.CreatedAt,
                            AttendanceStatus = attendance?.Status,
                            JoinedAtUtc = attendance?.JoinedAtUtc,
                            LeftAtUtc = attendance?.LeftAtUtc,
                            DurationMinutes = attendance?.DurationMinutes,
                            AttendanceNotes = attendance?.Notes
                        };
                    })
                    .ToArray()
            };

            sheet.InstructorAttendance.DurationMinutes = sheet.InstructorAttendance.JoinedAtUtc is null
                ? null
                : (int)Math.Round(
                    ((sheet.InstructorAttendance.LeftAtUtc ?? session.EndsAtUtc)
                        - sheet.InstructorAttendance.JoinedAtUtc.Value)
                    .TotalMinutes);

            sheet.PresentCount = sheet.Rows.Count(row => row.AttendanceStatus == AttendanceStatus.Present);
            sheet.LateCount = sheet.Rows.Count(row => row.AttendanceStatus == AttendanceStatus.Late);
            sheet.AbsentCount = sheet.Rows.Count(row => row.AttendanceStatus == AttendanceStatus.Absent);
            sheet.ExcusedCount = sheet.Rows.Count(row => row.AttendanceStatus == AttendanceStatus.Excused);
            sheet.UnrecordedCount = sheet.Rows.Count(row => row.AttendanceStatus is null);

            return Result<SessionAttendanceSheetDto>.Success(
                sheet,
                _localizer[LocalizationKeys.Sessions.AttendanceSheetRetrieved].Value);
        }
    }
}
