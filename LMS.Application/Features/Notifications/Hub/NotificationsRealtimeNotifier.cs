using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Realtime;
using LMS.Application.Features.Notifications.DTOs;
using Microsoft.AspNetCore.SignalR;

namespace LMS.Application.Features.Notifications.Hub
{
    public class NotificationsRealtimeNotifier : INotificationRealtimeNotifier
    {
        public const string NotificationReceivedEvent = "NotificationReceived";
        private const int GroupBatchSize = 500;

        private readonly IHubContext<NotificationsHub> _hubContext;

        public NotificationsRealtimeNotifier(IHubContext<NotificationsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            NotificationRealtimePayloadDto payload,
            CancellationToken cancellationToken = default)
        {
            if (userIds.Count == 0)
            {
                return;
            }

            var groupNames = userIds
                .Where(id => id != Guid.Empty)
                .Distinct()
                .Select(NotificationGroups.User)
                .ToList();

            foreach (var batch in groupNames.Chunk(GroupBatchSize))
            {
                await _hubContext.Clients
                    .Groups(batch)
                    .SendAsync(NotificationReceivedEvent, payload, cancellationToken);
            }
        }
    }
}
