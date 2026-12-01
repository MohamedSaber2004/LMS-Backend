using LMS.Application.Common.Models;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Notifications.DTOs
{
    public class NotificationRealtimePayloadDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateNotificationResponseDto
    {
        public Guid NotificationId { get; set; }
        public int RecipientCount { get; set; }
    }

    public class AdminNotificationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public NotificationAudience Audience { get; set; }
        public int RecipientCount { get; set; }
        public Guid? SentByUserId { get; set; }
        public string? SentByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminNotificationDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public NotificationAudience Audience { get; set; }
        public int RecipientCount { get; set; }
        public int ReadCount { get; set; }
        public int UnreadCount { get; set; }
        public Guid? SentByUserId { get; set; }
        public string? SentByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class MyNotificationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class NotificationActionDto
    {
        public string Method { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class MyNotificationsResponseDto
    {
        public int UnreadCount { get; set; }
        public PagginatedResult<MyNotificationDto> Items { get; set; } =
            PagginatedResult<MyNotificationDto>.Create(Array.Empty<MyNotificationDto>(), 0);
        public IReadOnlyDictionary<string, NotificationActionDto> Actions { get; set; } =
            new Dictionary<string, NotificationActionDto>();
    }

    public class MarkNotificationReadResponseDto
    {
        public Guid NotificationId { get; set; }
        public bool IsRead { get; set; }
        public DateTime ReadAt { get; set; }
    }

    public class MarkAllNotificationsReadResponseDto
    {
        public int MarkedCount { get; set; }
    }
}
