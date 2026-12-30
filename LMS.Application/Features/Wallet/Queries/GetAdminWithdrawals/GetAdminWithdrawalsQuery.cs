using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Queries.GetAdminWithdrawals
{
    public class AdminWithdrawalRequestDto
    {
        public Guid Id { get; set; }
        public Guid InstructorId { get; set; }
        public string? InstructorName { get; set; }
        public Guid WalletId { get; set; }
        public Guid PayoutMethodId { get; set; }
        public string PayoutMethodName { get; set; } = null!;
        public string AccountDetails { get; set; } = null!;
        public decimal RequestedAmount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal NetAmount { get; set; }
        public WithdrawalRequestStatus Status { get; set; }
        public string? Note { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? FailureOrRejectionReason { get; set; }
        public Guid? ReviewedByUserId { get; set; }
        public DateTime? ExecutedAtUtc { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GetAdminWithdrawalsQuery : IRequest<Result<List<AdminWithdrawalRequestDto>>>
    {
        public WithdrawalRequestStatus? Status { get; set; }
    }

    public class GetAdminWithdrawalsQueryHandler : IRequestHandler<GetAdminWithdrawalsQuery, Result<List<AdminWithdrawalRequestDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetAdminWithdrawalsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<AdminWithdrawalRequestDto>>> Handle(
            GetAdminWithdrawalsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.WithdrawalRequests
                .AsNoTracking()
                .Include(w => w.Instructor)
                    .ThenInclude(i => i.User)
                .Include(w => w.PayoutMethod)
                .AsQueryable();

            if (request.Status.HasValue)
            {
                query = query.Where(w => w.Status == request.Status.Value);
            }

            var items = await query
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new AdminWithdrawalRequestDto
                {
                    Id = w.Id,
                    InstructorId = w.InstructorId,
                    InstructorName = w.Instructor.User != null ? w.Instructor.User.FullName : null,
                    WalletId = w.WalletId,
                    PayoutMethodId = w.PayoutMethodId,
                    PayoutMethodName = w.PayoutMethod.Name,
                    AccountDetails = w.AccountDetails,
                    RequestedAmount = w.RequestedAmount,
                    FeeAmount = w.FeeAmount,
                    NetAmount = w.NetAmount,
                    Status = w.Status,
                    Note = w.Note,
                    ReferenceNumber = w.ReferenceNumber,
                    FailureOrRejectionReason = w.FailureOrRejectionReason,
                    ReviewedByUserId = w.ReviewedByUserId,
                    ExecutedAtUtc = w.ExecutedAtUtc,
                    CreatedAt = w.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<List<AdminWithdrawalRequestDto>>.Success(items);
        }
    }
}
