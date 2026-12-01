namespace LMS.Application.Common.Realtime
{
    public static class NotificationGroups
    {
        public static string User(Guid userId) => $"notif:user:{userId:N}";
    }
}
