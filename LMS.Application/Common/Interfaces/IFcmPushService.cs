namespace LMS.Application.Common.Interfaces
{
    public interface IFcmPushService
    {
        Task SendToUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            string title,
            string body,
            IReadOnlyDictionary<string, string>? data = null,
            CancellationToken cancellationToken = default);
    }
}
