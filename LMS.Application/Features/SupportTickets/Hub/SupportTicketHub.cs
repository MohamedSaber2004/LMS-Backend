using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LMS.Application.Features.SupportTickets.Hub
{
    [Authorize]
    public class SupportTicketHub : Microsoft.AspNetCore.SignalR.Hub
    {
        public async Task JoinTicketGroup(Guid ticketId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket_{ticketId}");
        }

        public async Task LeaveTicketGroup(Guid ticketId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ticket_{ticketId}");
        }

        public async Task JoinSupportStaffGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "support_staff");
        }

        public async Task LeaveSupportStaffGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "support_staff");
        }
    }
}
