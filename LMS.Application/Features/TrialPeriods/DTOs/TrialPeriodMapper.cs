using LMS.Domain.Entities;

namespace LMS.Application.Features.TrialPeriods.DTOs
{
    public static class TrialPeriodMapper
    {
        public static TrialPeriodDto Map(TrialPeriod period, DateTime nowUtc)
        {
            return new TrialPeriodDto
            {
                Id = period.Id,
                Name = period.Name,
                StartsAtUtc = period.StartsAtUtc,
                EndsAtUtc = period.EndsAtUtc,
                SessionsPerLearner = period.SessionsPerLearner,
                IsActive = period.IsActive,
                IsCurrent = period.Covers(nowUtc)
            };
        }
    }
}
