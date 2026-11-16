namespace LMS.Application.Features.InstructorBanPolicy.DTOs
{
    public class InstructorBanPolicyDto
    {
        public bool AutoBanEnabled { get; set; }
        public int DurationHours { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
