namespace LMS.Application.Features.Sessions.DTOs
{
    public class TeacherScheduleDto
    {
        public TeacherScheduleDto() { }

        public DateOnly From { get; set; }

        public DateOnly To { get; set; }

        public bool IsOnVacation { get; set; }

        public IReadOnlyCollection<TeacherScheduleDayDto> Days { get; set; } = Array.Empty<TeacherScheduleDayDto>();
    }
}
