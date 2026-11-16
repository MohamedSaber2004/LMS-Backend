using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Common.Services
{
    public static class InstructorBanPolicyResolver
    {
        public static async Task<InstructorBanPolicy> ResolveAsync(
            ILmsDbContext context,
            CancellationToken cancellationToken)
        {
            var policy = await context.InstructorBanPolicies
                .AsNoTracking()
                .OrderBy(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            return policy ?? InstructorBanPolicy.Create(
                autoBanEnabled: true,
                durationHours: InstructorBanPolicy.DefaultDurationHours);
        }
    }
}
