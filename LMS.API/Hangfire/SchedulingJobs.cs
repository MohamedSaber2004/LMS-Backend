using LMS.Application.Common.Interfaces;

namespace LMS.API.Hangfire
{
    public class SchedulingJobs
    {
        private readonly IAvailabilityMaterializationService _materialization;
        private readonly ISessionLifecycleService _sessionLifecycle;
        private readonly ILogger<SchedulingJobs> _logger;

        public SchedulingJobs(
            IAvailabilityMaterializationService materialization,
            ISessionLifecycleService sessionLifecycle,
            ILogger<SchedulingJobs> logger)
        {
            _materialization = materialization;
            _sessionLifecycle = sessionLifecycle;
            _logger = logger;
        }

        public async Task MaterializeAvailabilityAsync()
        {
            var written = await _materialization.MaterializeAllAsync(CancellationToken.None);
        }

        public async Task ExpireElapsedSessionsAsync()
        {
            var closed = await _sessionLifecycle.ExpireElapsedSessionsAsync(CancellationToken.None);

            if (closed > 0)
            {
                _logger.LogInformation("Session lifecycle closed {Closed} elapsed session(s).", closed);
            }

            var lifted = await _sessionLifecycle.LiftExpiredBansAsync(CancellationToken.None);

            if (lifted > 0)
            {
                _logger.LogInformation("Ban lifecycle lifted {Lifted} expired instructor ban(s).", lifted);
            }

            var expiredReschedules = await _sessionLifecycle.ExpireStaleRescheduleRequestsAsync(CancellationToken.None);

            if (expiredReschedules > 0)
            {
                _logger.LogInformation(
                    "Reschedule lifecycle expired {Expired} stale reschedule request(s).",
                    expiredReschedules);
            }
        }

        public async Task CleanupOrphanedLiveRoomsAsync()
        {
            var cleaned = await _sessionLifecycle.CleanupOrphanedLiveRoomsAsync(CancellationToken.None);

            if (cleaned > 0)
            {
                _logger.LogInformation("Live class lifecycle cleaned {Cleaned} orphaned/ended live room(s).", cleaned);
            }
        }
    }
}
