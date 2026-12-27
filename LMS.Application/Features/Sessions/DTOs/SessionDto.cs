using System.Text.Json.Serialization;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Sessions.DTOs
{
    public class SessionDto
    {
        public Guid Id { get; set; }

        public Guid InstructorId { get; set; }

        public string InstructorFullName { get; set; } = string.Empty;

        public string? InstructorProfilePictureUrl { get; set; }

        public string? Title { get; set; }

        public SessionType Type { get; set; }

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public SessionStatus Status { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public bool IsTrial { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaidAtUtc { get; set; }

        public int SeatCapacity { get; set; }

        public int SeatsBooked { get; set; }

        public int RemainingSeats => Math.Max(0, SeatCapacity - SeatsBooked);

        public bool IsSoldOut => Type == SessionType.Group && SeatsBooked >= SeatCapacity;

        public DateTime? CancelledAt { get; set; }

        public string? CancelReason { get; set; }

        public Guid? MyBookingId { get; set; }

        public BookingStatus? MyBookingStatus { get; set; }

        public bool MyBookingIsPaid { get; set; }

        public bool? IsRated { get; set; }

        public LiveSessionInfoDto? Live { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AttendanceSummaryDto? AttendanceSummary { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyCollection<SessionParticipantDto>? Students { get; set; }
    }

    public class AttendanceSummaryDto
    {
        public int TotalBooked { get; set; }
        public int AttendedCount { get; set; }
        public int LateCount { get; set; }
        public int AbsentCount { get; set; }
    }

    public class LiveSessionInfoDto
    {
        public Guid RoomId { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool CanJoinNow { get; set; }
        public DateTime JoinOpensAtUtc { get; set; }
        public DateTime? StartedAtUtc { get; set; }
        public DateTime? EndedAtUtc { get; set; }
    }
}
