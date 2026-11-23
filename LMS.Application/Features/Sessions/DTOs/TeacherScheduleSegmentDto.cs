namespace LMS.Application.Features.Sessions.DTOs
{
    public class TeacherScheduleSegmentDto
    {
        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public bool IsBooked { get; set; }
    }
}
