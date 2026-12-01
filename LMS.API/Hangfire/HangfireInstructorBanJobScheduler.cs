using Hangfire;
using LMS.Application.Common.Interfaces;

namespace LMS.API.Hangfire
{
    public class HangfireInstructorBanJobScheduler : IInstructorBanJobScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HangfireInstructorBanJobScheduler> _logger;

        public HangfireInstructorBanJobScheduler(
            IBackgroundJobClient backgroundJobClient,
            IConfiguration configuration,
            ILogger<HangfireInstructorBanJobScheduler> logger)
        {
            _backgroundJobClient = backgroundJobClient;
            _configuration = configuration;
            _logger = logger;
        }

        public void ScheduleUnban(Guid instructorId, TimeSpan delay)
        {
            if (!_configuration.GetValue<bool>(HangfireExtensions.EnabledKey))
            {
                _logger.LogInformation("Hangfire is disabled. Skipping scheduled unban job for instructor {InstructorId}.", instructorId);
                return;
            }

            _backgroundJobClient.Schedule<ISessionLifecycleService>(
                service => service.LiftExpiredBansAsync(CancellationToken.None),
                delay);

            _logger.LogInformation(
                "Scheduled Hangfire unban job for instructor {InstructorId} in {DelayHours} hours.",
                instructorId,
                delay.TotalHours);
        }
    }

    public class NoOpInstructorBanJobScheduler : IInstructorBanJobScheduler
    {
        public void ScheduleUnban(Guid instructorId, TimeSpan delay) { }
    }
}
