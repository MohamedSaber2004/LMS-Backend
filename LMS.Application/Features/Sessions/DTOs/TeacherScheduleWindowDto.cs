namespace LMS.Application.Features.Sessions.DTOs
{
    public class TeacherScheduleWindowDto
    {
        public Guid AvailabilityInstanceId { get; set; }

        public IReadOnlyCollection<TeacherScheduleSegmentDto> Segments { get; set; } = Array.Empty<TeacherScheduleSegmentDto>();
    }
}
