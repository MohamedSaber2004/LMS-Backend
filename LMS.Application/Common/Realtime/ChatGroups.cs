namespace LMS.Application.Common.Realtime
{
    public static class ChatGroups
    {
        public static string User(Guid userId) => $"user:{userId:N}";

        public static string Conversation(Guid conversationId) => $"conversation:{conversationId:N}";
    }
}
