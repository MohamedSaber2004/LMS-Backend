using System;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Sessions
{
    public static class SessionMapper
    {
        public static SessionDto ToDto(
            Session session,
            string instructorFullName,
            SessionBooking? myBooking = null,
            int joinLeadMinutes = 15,
            bool? isRated = null,
            string? instructorProfilePictureUrl = null,
            IReadOnlyCollection<SessionParticipantDto>? students = null,
            decimal? priceOverride = null) => new()
        {
            Id = session.Id,
            InstructorId = session.InstructorId,
            InstructorFullName = instructorFullName,
            InstructorProfilePictureUrl = instructorProfilePictureUrl,
            Title = session.Title,
            Type = session.Type,
            StartsAtUtc = session.StartsAtUtc,
            EndsAtUtc = session.EndsAtUtc,
            Status = session.Status,
            Price = priceOverride ?? session.Price,
            DurationMinutes = session.DurationMinutes,
            IsTrial = session.IsTrial,
            IsPaid = session.IsPaid,
            PaidAtUtc = session.PaidAtUtc,
            SeatCapacity = session.SeatCapacity,
            SeatsBooked = session.SeatsBooked,
            CancelledAt = session.CancelledAt,
            CancelReason = session.CancelReason,
            MyBookingId = myBooking?.Id,
            MyBookingStatus = myBooking?.Status,
            MyBookingIsPaid = myBooking?.IsPaid ?? false,
            IsRated = isRated,
            Live = session.LiveRoom == null ? null : new LiveSessionInfoDto
            {
                RoomId = session.LiveRoom.Id,
                Status = session.LiveRoom.Status.ToString(),
                JoinOpensAtUtc = session.StartsAtUtc.AddMinutes(-joinLeadMinutes),
                CanJoinNow = session.Status == SessionStatus.Confirmed &&
                             session.LiveRoom.Status != LiveRoomStatus.Ended &&
                             DateTime.UtcNow >= session.StartsAtUtc.AddMinutes(-joinLeadMinutes) &&
                             DateTime.UtcNow <= session.EndsAtUtc,
                StartedAtUtc = session.LiveRoom.StartedAtUtc,
                EndedAtUtc = session.LiveRoom.EndedAtUtc
            },
            AttendanceSummary = session.Attendances != null && session.Attendances.Count > 0
                ? new AttendanceSummaryDto
                {
                    TotalBooked = session.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
                    AttendedCount = session.Attendances.Count(a => a.Status == AttendanceStatus.Present),
                    LateCount = session.Attendances.Count(a => a.Status == AttendanceStatus.Late),
                    AbsentCount = session.Attendances.Count(a => a.Status == AttendanceStatus.Absent)
                }
                : null,
            Students = students
        };

        public static IReadOnlyCollection<SessionParticipantDto> ToParticipants(
            Session session,
            IReadOnlySet<Guid>? ratedLearnerIds = null) =>
            session.Bookings
                .Select(booking =>
                {
                    var attendance = session.Attendances.FirstOrDefault(a => a.LearnerId == booking.LearnerId);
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
                        AttendanceNotes = attendance?.Notes,
                        IsRated = ratedLearnerIds != null && ratedLearnerIds.Contains(booking.LearnerId)
                    };
                })
                .ToList();

        public static SessionBookingDto ToBookingDto(SessionBooking booking, string learnerFullName) => new()
        {
            Id = booking.Id,
            SessionId = booking.SessionId,
            LearnerId = booking.LearnerId,
            LearnerFullName = learnerFullName,
            Status = booking.Status,
            CancelledAt = booking.CancelledAt,
            CancelReason = booking.CancelReason
        };

        public static RescheduleRequestDto ToRescheduleDto(RescheduleRequest request) => new()
        {
            Id = request.Id,
            SessionId = request.SessionId,
            RequestedByUserId = request.RequestedByUserId,
            RequestedByType = request.RequestedByType,
            FromUtc = request.FromUtc,
            ToUtc = request.ToUtc,
            Status = request.Status,
            CreatedAt = request.CreatedAt
        };
    }
}
