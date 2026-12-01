using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class NotificationRecipient : BaseEntity<Guid>
    {
        public Guid NotificationId { get; private set; }
        public virtual Notification Notification { get; private set; } = null!;

        public Guid UserId { get; private set; }
        public virtual ApplicationUser User { get; private set; } = null!;

        public bool IsRead { get; private set; }

        public DateTime? ReadAt { get; private set; }

        private NotificationRecipient()
        {
        }

        public static NotificationRecipient Create(Guid notificationId, Guid userId)
        {
            return new NotificationRecipient
            {
                NotificationId = notificationId,
                UserId = userId,
                IsRead = false,
                ReadAt = null
            };
        }

        public bool MarkAsRead(DateTime? readAtUtc = null)
        {
            if (IsRead)
            {
                return false;
            }

            IsRead = true;
            ReadAt = readAtUtc ?? AppNow;
            return true;
        }
    }
}
