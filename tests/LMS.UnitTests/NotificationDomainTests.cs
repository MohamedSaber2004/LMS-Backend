using LMS.Application.Common.Realtime;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Xunit;

namespace LMS.UnitTests
{
    public class NotificationDomainTests
    {
        [Fact]
        public void Notification_Create_TrimsTitleAndBody()
        {
            var senderId = Guid.NewGuid();
            var notification = Notification.Create(
                "  Hello  ",
                "  World body  ",
                NotificationAudience.Learners,
                senderId);

            Assert.NotEqual(Guid.Empty, notification.Id);
            Assert.Equal("Hello", notification.Title);
            Assert.Equal("World body", notification.Body);
            Assert.Equal(NotificationAudience.Learners, notification.Audience);
            Assert.Equal(senderId, notification.SentByUserId);
        }

        [Fact]
        public void NotificationRecipient_MarkAsRead_IsIdempotent()
        {
            var notificationId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var recipient = NotificationRecipient.Create(notificationId, userId);

            var firstReadAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
            var secondReadAt = new DateTime(2026, 12, 1, 11, 0, 0, DateTimeKind.Utc);

            Assert.False(recipient.IsRead);
            Assert.Null(recipient.ReadAt);

            var firstChanged = recipient.MarkAsRead(firstReadAt);
            var secondChanged = recipient.MarkAsRead(secondReadAt);

            Assert.True(firstChanged);
            Assert.False(secondChanged);
            Assert.True(recipient.IsRead);
            Assert.Equal(firstReadAt, recipient.ReadAt);
        }

        [Fact]
        public void NotificationGroups_User_FormatsExpectedGroupName()
        {
            var userId = Guid.Parse("11111111-2222-3333-4444-555555555555");
            Assert.Equal("notif:user:11111111222233334444555555555555", NotificationGroups.User(userId));
        }

        [Fact]
        public void UserFcmToken_CreateAndReassign_UpdatesUserAndReactivates()
        {
            var firstUserId = Guid.NewGuid();
            var secondUserId = Guid.NewGuid();
            var createdAt = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
            var touchedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

            var token = UserFcmToken.Create(
                firstUserId,
                "  fcm-token-abc  ",
                FcmPlatform.Android,
                "device-1",
                createdAt);

            Assert.Equal(firstUserId, token.UserId);
            Assert.Equal("fcm-token-abc", token.Token);
            Assert.Equal(FcmPlatform.Android, token.Platform);
            Assert.Equal("device-1", token.DeviceId);
            Assert.Equal(createdAt, token.LastSeenAtUtc);

            token.MarkAsDeleted("test");
            Assert.True(token.IsDeleted);

            token.ReassignOrTouch(secondUserId, FcmPlatform.Ios, null, touchedAt);

            Assert.Equal(secondUserId, token.UserId);
            Assert.Equal(FcmPlatform.Ios, token.Platform);
            Assert.Equal("device-1", token.DeviceId);
            Assert.Equal(touchedAt, token.LastSeenAtUtc);
            Assert.False(token.IsDeleted);
            Assert.True(token.IsActive);
        }
    }
}
