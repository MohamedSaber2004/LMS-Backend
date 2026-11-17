namespace LMS.Application.Features.AppVersions.DTOs
{
    public class AppVersionDto
    {
        public string LatestVersion { get; set; } = string.Empty;

        public string MinimumVersion { get; set; } = string.Empty;

        public DateTime? UpdatedAt { get; set; }
    }

    public class AppVersionsDto
    {
        public AppVersionDto Android { get; set; } = new();

        public AppVersionDto Ios { get; set; } = new();
    }
}
