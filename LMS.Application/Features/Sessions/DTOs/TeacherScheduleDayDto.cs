namespace LMS.Application.Features.Sessions.DTOs
{
    public class TeacherScheduleDayDto
    {
        public DateOnly Date { get; set; }

        public IReadOnlyCollection<TeacherScheduleWindowDto> Windows { get; set; } = Array.Empty<TeacherScheduleWindowDto>();
    }
}
