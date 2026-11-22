namespace LMS.Application.Common.Interfaces
{
    public interface IChatConnectionRegistry
    {
        void Add(Guid userId, string connectionId);
        void Remove(string connectionId);
        bool IsOnline(Guid userId);
    }
}
