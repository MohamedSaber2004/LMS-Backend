using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Queries.GetTeacherWithdrawals
{
    public class GetTeacherWithdrawalsQuery : IRequest<Result<List<WithdrawalRequestDto>>>
    {
    }

    public class GetTeacherWithdrawalsQueryHandler : IRequestHandler<GetTeacherWithdrawalsQuery, Result<List<WithdrawalRequestDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetTeacherWithdrawalsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<WithdrawalRequestDto>>> Handle(
            GetTeacherWithdrawalsQuery request,
            CancellationToken cancellationToken)
        {
            var instructor = await _context.Instructors
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.UserId == _currentUserService.UserId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var items = await _context.WithdrawalRequests
                .AsNoTracking()
                .Include(w => w.PayoutMethod)
                .Where(w => w.InstructorId == instructor.Id)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new WithdrawalRequestDto
                {
                    Id = w.Id,
                    InstructorId = w.InstructorId,
                    WalletId = w.WalletId,
                    PayoutMethodId = w.PayoutMethodId,
                    PayoutMethodName = w.PayoutMethod != null ? w.PayoutMethod.Name : null,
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

            return Result<List<WithdrawalRequestDto>>.Success(items, "Withdrawal requests retrieved.");
        }
    }
}
