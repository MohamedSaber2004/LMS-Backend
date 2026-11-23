namespace LMS.Application.Features.LearnerDevices.DTOs
{
    public class LearnerDeviceDto
    {
        public Guid Id { get; set; }
        public string DeviceKey { get; set; } = string.Empty;
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public bool IsActiveNow { get; set; }
    }
}
