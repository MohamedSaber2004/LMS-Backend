using LMS.Domain.Enums;

namespace LMS.Application.Features.Sessions.DTOs
{
    public class SessionAttendanceSheetDto
    {
        public Guid SessionId { get; set; }

        public SessionType Type { get; set; }

        public SessionStatus Status { get; set; }

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public int DurationMinutes { get; set; }

        public int SeatCapacity { get; set; }

        public int SeatsBooked { get; set; }

        public Guid InstructorId { get; set; }

        public string InstructorFullName { get; set; } = string.Empty;

        public string InstructorEmail { get; set; } = string.Empty;

        public HostAttendanceDto InstructorAttendance { get; set; } = new();

        public int PresentCount { get; set; }

        public int LateCount { get; set; }

        public int AbsentCount { get; set; }

        public int ExcusedCount { get; set; }

        public int UnrecordedCount { get; set; }

        public IReadOnlyCollection<SessionParticipantDto> Rows { get; set; } = Array.Empty<SessionParticipantDto>();
    }

    public class HostAttendanceDto
    {
        public bool WasPresent { get; set; }

        public DateTime? JoinedAtUtc { get; set; }

        public DateTime? LeftAtUtc { get; set; }

        public int? DurationMinutes { get; set; }
    }
}
