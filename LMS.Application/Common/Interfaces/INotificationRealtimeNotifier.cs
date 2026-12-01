using LMS.Application.Features.Notifications.DTOs;

namespace LMS.Application.Common.Interfaces
{
    public interface INotificationRealtimeNotifier
    {
        Task NotifyUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            NotificationRealtimePayloadDto payload,
            CancellationToken cancellationToken = default);
    }
}
