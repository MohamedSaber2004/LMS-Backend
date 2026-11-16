using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Common.Helpers
{
    public static class SessionEarnings
    {
        public static async Task HoldAsync(
            ILmsDbContext context,
            Session session,
            Guid bookingId,
            decimal grossAmount,
            decimal commissionRate,
            CancellationToken cancellationToken)
        {
            if (grossAmount <= 0)
            {
                return;
            }

            var wallet = await context.TeacherWallets
                .Include(item => item.Transactions)
                .FirstOrDefaultAsync(
                    item => item.InstructorId == session.InstructorId, cancellationToken);

            if (wallet == null)
            {
                wallet = TeacherWallet.Create(session.InstructorId);
                await context.TeacherWallets.AddAsync(wallet, cancellationToken);
            }

            wallet.HoldSessionEarnings(
                session.Id,
                bookingId,
                grossAmount,
                commissionRate,
                $"Held earnings for session on {session.StartsAtUtc:yyyy-MM-dd HH:mm} UTC");
        }
    }
}
