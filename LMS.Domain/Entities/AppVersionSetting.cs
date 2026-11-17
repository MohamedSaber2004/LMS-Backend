using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class AppVersionSetting : BaseEntity<Guid>
    {
        public const string DefaultVersion = "1.0.0";

        public AppPlatform Platform { get; private set; }

        public string LatestVersion { get; private set; } = string.Empty;

        public string MinimumVersion { get; private set; } = string.Empty;

        public static AppVersionSetting Create(
            AppPlatform platform,
            string latestVersion,
            string minimumVersion)
        {
            return new AppVersionSetting
            {
                Platform = platform,
                LatestVersion = latestVersion,
                MinimumVersion = minimumVersion
            };
        }

        public void Update(string latestVersion, string minimumVersion)
        {
            LatestVersion = latestVersion;
            MinimumVersion = minimumVersion;
        }
    }
}
