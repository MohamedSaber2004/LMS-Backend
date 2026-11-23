using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Common.Services
{
    public static class LearnerDevicePolicyResolver
    {
        public static async Task<LearnerDevicePolicy> ResolveAsync(
            ILmsDbContext context,
            CancellationToken cancellationToken)
        {
            var policy = await context.LearnerDevicePolicies
                .AsNoTracking()
                .OrderBy(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            return policy ?? LearnerDevicePolicy.Create(
                inactivityDays: LearnerDevicePolicy.DefaultInactivityDays);
        }
    }
}
