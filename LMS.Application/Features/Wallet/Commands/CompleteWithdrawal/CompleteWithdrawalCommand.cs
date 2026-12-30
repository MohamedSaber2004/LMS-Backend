using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Commands.CompleteWithdrawal
{
    public class CompleteWithdrawalCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
        public string ReferenceNumber { get; set; } = null!;
        public decimal? FeeAmount { get; set; }
        public DateTime? ExecutedAtUtc { get; set; }
    }

    public class CompleteWithdrawalCommandValidator : AbstractValidator<CompleteWithdrawalCommand>
    {
        public CompleteWithdrawalCommandValidator()
        {
            RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(150);
            RuleFor(x => x.FeeAmount).GreaterThanOrEqualTo(0).When(x => x.FeeAmount.HasValue);
        }
    }

    public class CompleteWithdrawalCommandHandler : IRequestHandler<CompleteWithdrawalCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public CompleteWithdrawalCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            CompleteWithdrawalCommand request,
            CancellationToken cancellationToken)
        {
            var withdrawal = await _context.WithdrawalRequests
                .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Withdrawal request not found.");

            if (withdrawal.Status != WithdrawalRequestStatus.Pending &&
                withdrawal.Status != WithdrawalRequestStatus.UnderReview)
            {
                throw new BadRequestException("Only pending or under-review withdrawal requests can be completed.");
            }

            if (request.FeeAmount.HasValue && request.FeeAmount.Value > withdrawal.RequestedAmount)
            {
                throw new BadRequestException("Fee amount cannot exceed requested amount.");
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

            withdrawal.MarkCompleted(
                _currentUserService.UserId,
                request.ReferenceNumber,
                request.FeeAmount,
                request.ExecutedAtUtc);

            wallet.ReleaseReservedWithdrawal(withdrawal.RequestedAmount, heldTx);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Withdrawal request completed successfully.");
        }
    }
}
