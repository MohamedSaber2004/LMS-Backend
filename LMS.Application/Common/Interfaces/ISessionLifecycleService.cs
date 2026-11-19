namespace LMS.Application.Common.Interfaces
{
    public interface ISessionLifecycleService
    {
        Task<int> ExpireElapsedSessionsAsync(CancellationToken cancellationToken = default);
        Task FinalizeSessionAsync(Guid sessionId, DateTime endedAtUtc, CancellationToken cancellationToken = default);
        Task<int> CleanupOrphanedLiveRoomsAsync(CancellationToken cancellationToken = default);
        Task<int> LiftExpiredBansAsync(CancellationToken cancellationToken = default);
        Task<int> ExpireStaleRescheduleRequestsAsync(CancellationToken cancellationToken = default);
    }
}
