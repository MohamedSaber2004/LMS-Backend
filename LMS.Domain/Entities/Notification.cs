using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Notification : BaseEntity<Guid>
    {
        public string Title { get; private set; } = string.Empty;

        public string Body { get; private set; } = string.Empty;

        public NotificationAudience Audience { get; private set; }

        public Guid? SentByUserId { get; private set; }
        public virtual ApplicationUser? SentByUser { get; private set; }

        public virtual ICollection<NotificationRecipient> Recipients { get; private set; } = new List<NotificationRecipient>();

        private Notification()
        {
        }

        public static Notification Create(
            string title,
            string body,
            NotificationAudience audience,
            Guid? sentByUserId)
        {
            return new Notification
            {
                Title = title.Trim(),
                Body = body.Trim(),
                Audience = audience,
                SentByUserId = sentByUserId
            };
        }
    }
}
