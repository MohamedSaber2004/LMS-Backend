using System.Security.Claims;

namespace LMS.Application.Common.Realtime
{
    public sealed class SignalRUserContext
    {
        public ClaimsPrincipal? User { get; private set; }
        public Guid UserId { get; private set; }
        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

        public void Set(ClaimsPrincipal? user)
        {
            User = user;

            var userIdValue = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            UserId = Guid.TryParse(userIdValue, out var userId) ? userId : Guid.Empty;
        }
    }
}
