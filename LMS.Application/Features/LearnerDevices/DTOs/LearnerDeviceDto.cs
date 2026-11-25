namespace LMS.Application.Features.LearnerDevices.DTOs
{
    public class LearnerDeviceDto
    {
        public Guid Id { get; set; }
        public Guid LearnerId { get; set; }
        public string LearnerEmail { get; set; } = string.Empty;
        public string LearnerFullName { get; set; } = string.Empty;
        public string DeviceKey { get; set; } = string.Empty;
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public bool IsMobile { get; set; }
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public bool IsActiveNow { get; set; }
    }
}
