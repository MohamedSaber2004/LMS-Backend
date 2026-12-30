using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Commands.RejectWithdrawal
{
    public class RejectWithdrawalCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
        public string Reason { get; set; } = null!;
    }

    public class RejectWithdrawalCommandValidator : AbstractValidator<RejectWithdrawalCommand>
    {
        public RejectWithdrawalCommandValidator()
        {
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }

    public class RejectWithdrawalCommandHandler : IRequestHandler<RejectWithdrawalCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public RejectWithdrawalCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            RejectWithdrawalCommand request,
            CancellationToken cancellationToken)
        {
            var withdrawal = await _context.WithdrawalRequests
                .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Withdrawal request not found.");

            if (withdrawal.Status != WithdrawalRequestStatus.Pending &&
                withdrawal.Status != WithdrawalRequestStatus.UnderReview)
            {
                throw new BadRequestException("Only pending or under-review withdrawal requests can be rejected.");
            }

            var wallet = await _context.TeacherWallets
                .Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.Id == withdrawal.WalletId, cancellationToken)
                ?? throw new NotFoundException("Teacher wallet not found.");

            var heldTx = wallet.Transactions.FirstOrDefault(t =>
                t.WalletId == withdrawal.WalletId &&
                t.Type == WalletTransactionType.PayoutWithdrawal &&
                t.Status == WalletTransactionStatus.Held &&
                t.GrossAmount == withdrawal.RequestedAmount)
                ?? throw new BadRequestException("Matching held withdrawal transaction not found on wallet.");

            withdrawal.MarkRejected(_currentUserService.UserId, request.Reason);
            wallet.RefundReservedWithdrawal(withdrawal.RequestedAmount, heldTx);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Withdrawal request rejected and amount refunded to available balance.");
        }
    }
}
