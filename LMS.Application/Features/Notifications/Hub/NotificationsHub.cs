using LMS.Application.Common.Realtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LMS.Application.Features.Notifications.Hub
{
    [Authorize]
    public class NotificationsHub : Microsoft.AspNetCore.SignalR.Hub
    {
        private readonly SignalRUserContext _userContext;

        public NotificationsHub(SignalRUserContext userContext)
        {
            _userContext = userContext;
        }

        public override async Task OnConnectedAsync()
        {
            _userContext.Set(Context.User);

            if (_userContext.UserId == Guid.Empty)
            {
                Context.Abort();
                return;
            }

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                NotificationGroups.User(_userContext.UserId),
                Context.ConnectionAborted);

            await base.OnConnectedAsync();
        }
    }
}
