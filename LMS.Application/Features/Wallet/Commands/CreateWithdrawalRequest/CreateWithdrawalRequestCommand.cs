using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Commands.CreateWithdrawalRequest
{
    public class CreateWithdrawalRequestCommand : IRequest<Result<WithdrawalRequestDto>>
    {
        public Guid PayoutMethodId { get; set; }
        public decimal Amount { get; set; }
        public string AccountDetails { get; set; } = null!;
        public string? Note { get; set; }
    }

    public class CreateWithdrawalRequestCommandHandler : IRequestHandler<CreateWithdrawalRequestCommand, Result<WithdrawalRequestDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public CreateWithdrawalRequestCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<WithdrawalRequestDto>> Handle(
            CreateWithdrawalRequestCommand request,
            CancellationToken cancellationToken)
        {
            if (request.Amount <= 0)
            {
                return Result<WithdrawalRequestDto>.Failure("Withdrawal amount must be greater than zero.", 400);
            }

            if (string.IsNullOrWhiteSpace(request.AccountDetails))
            {
                return Result<WithdrawalRequestDto>.Failure("Account details are required.", 400);
            }

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.UserId == _currentUserService.UserId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var method = await _context.PayoutMethods
                .FirstOrDefaultAsync(m => m.Id == request.PayoutMethodId && m.IsActive, cancellationToken);

            if (method == null)
            {
                return Result<WithdrawalRequestDto>.Failure("Payout method not found or is inactive.", 400);
            }

            if (method.MinAmount.HasValue && request.Amount < method.MinAmount.Value)
            {
                return Result<WithdrawalRequestDto>.Failure($"Amount must be at least {method.MinAmount.Value:N2}.", 400);
            }

            if (method.MaxAmount.HasValue && request.Amount > method.MaxAmount.Value)
            {
                return Result<WithdrawalRequestDto>.Failure($"Amount cannot exceed {method.MaxAmount.Value:N2}.", 400);
            }

            var wallet = await _context.TeacherWallets
                .FirstOrDefaultAsync(w => w.InstructorId == instructor.Id, cancellationToken);

            if (wallet == null)
            {
                wallet = TeacherWallet.Create(instructor.Id);
                await _context.TeacherWallets.AddAsync(wallet, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            if (request.Amount > wallet.AvailableBalance)
            {
                return Result<WithdrawalRequestDto>.Failure("Withdrawal amount exceeds available balance.", 400);
            }

            var feeAmount = method.CalculateFee(request.Amount);

            wallet.ReserveForWithdrawal(request.Amount, request.Note);

            var withdrawalRequest = WithdrawalRequest.Create(
                instructor.Id,
                wallet.Id,
                method.Id,
                request.AccountDetails,
                request.Amount,
                feeAmount,
                request.Note);

            await _context.WithdrawalRequests.AddAsync(withdrawalRequest, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new WithdrawalRequestDto
            {
                Id = withdrawalRequest.Id,
                InstructorId = withdrawalRequest.InstructorId,
                WalletId = withdrawalRequest.WalletId,
                PayoutMethodId = withdrawalRequest.PayoutMethodId,
                PayoutMethodName = method.Name,
                AccountDetails = withdrawalRequest.AccountDetails,
                RequestedAmount = withdrawalRequest.RequestedAmount,
                FeeAmount = withdrawalRequest.FeeAmount,
                NetAmount = withdrawalRequest.NetAmount,
                Status = withdrawalRequest.Status,
                Note = withdrawalRequest.Note,
                ReferenceNumber = withdrawalRequest.ReferenceNumber,
                FailureOrRejectionReason = withdrawalRequest.FailureOrRejectionReason,
                ReviewedByUserId = withdrawalRequest.ReviewedByUserId,
                ExecutedAtUtc = withdrawalRequest.ExecutedAtUtc,
                CreatedAt = withdrawalRequest.CreatedAt
            };

            return Result<WithdrawalRequestDto>.Success(dto, "Withdrawal request created.");
        }
    }
}
