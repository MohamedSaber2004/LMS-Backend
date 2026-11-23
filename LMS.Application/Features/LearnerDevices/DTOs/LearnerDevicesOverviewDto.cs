namespace LMS.Application.Features.LearnerDevices.DTOs
{
    public class LearnerDevicesOverviewDto
    {
        public int InactivityDays { get; set; }
        public List<LearnerDeviceDto> Devices { get; set; } = new();
    }
}
