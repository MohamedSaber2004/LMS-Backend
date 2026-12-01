using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class UserFcmToken : BaseEntity<Guid>
    {
        public Guid UserId { get; private set; }
        public virtual ApplicationUser User { get; private set; } = null!;

        public string Token { get; private set; } = string.Empty;

        public FcmPlatform? Platform { get; private set; }

        public string? DeviceId { get; private set; }

        public DateTime LastSeenAtUtc { get; private set; }

        private UserFcmToken()
        {
        }

        public static UserFcmToken Create(
            Guid userId,
            string token,
            FcmPlatform? platform = null,
            string? deviceId = null,
            DateTime? nowUtc = null)
        {
            var timestamp = nowUtc ?? AppNow;

            return new UserFcmToken
            {
                UserId = userId,
                Token = token.Trim(),
                Platform = platform,
                DeviceId = Normalize(deviceId, 128),
                LastSeenAtUtc = timestamp
            };
        }

        public void ReassignOrTouch(
            Guid userId,
            FcmPlatform? platform = null,
            string? deviceId = null,
            DateTime? nowUtc = null)
        {
            UserId = userId;
            Platform = platform ?? Platform;
            DeviceId = Normalize(deviceId, 128) ?? DeviceId;
            LastSeenAtUtc = nowUtc ?? AppNow;
            Active();
        }

        private static string? Normalize(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
        }
    }
}
