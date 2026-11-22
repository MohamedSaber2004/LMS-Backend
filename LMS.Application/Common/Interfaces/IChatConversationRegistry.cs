namespace LMS.Application.Common.Interfaces
{
    public interface IChatConversationRegistry
    {
        void Join(Guid conversationId, Guid userId, string connectionId);
        void Leave(Guid conversationId, string connectionId);
        void LeaveAll(string connectionId);
    }
}
