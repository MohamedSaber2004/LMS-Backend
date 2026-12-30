using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Queries.PreviewWithdrawal
{
    public class PreviewWithdrawalQuery : IRequest<Result<WithdrawalPreviewDto>>
    {
        public Guid PayoutMethodId { get; set; }
        public decimal Amount { get; set; }
    }

    public class PreviewWithdrawalQueryHandler : IRequestHandler<PreviewWithdrawalQuery, Result<WithdrawalPreviewDto>>
    {
        private readonly ILmsDbContext _context;

        public PreviewWithdrawalQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<WithdrawalPreviewDto>> Handle(
            PreviewWithdrawalQuery request,
            CancellationToken cancellationToken)
        {
            if (request.Amount <= 0)
            {
                return Result<WithdrawalPreviewDto>.Failure("Withdrawal amount must be greater than zero.", 400);
            }

            var method = await _context.PayoutMethods
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == request.PayoutMethodId && m.IsActive, cancellationToken);

            if (method == null)
            {
                return Result<WithdrawalPreviewDto>.Failure("Payout method not found or is inactive.", 400);
            }

            if (method.MinAmount.HasValue && request.Amount < method.MinAmount.Value)
            {
                return Result<WithdrawalPreviewDto>.Failure($"Amount must be at least {method.MinAmount.Value:N2}.", 400);
            }

            if (method.MaxAmount.HasValue && request.Amount > method.MaxAmount.Value)
            {
                return Result<WithdrawalPreviewDto>.Failure($"Amount cannot exceed {method.MaxAmount.Value:N2}.", 400);
            }

            var feeAmount = method.CalculateFee(request.Amount);
            var dto = new WithdrawalPreviewDto
            {
                PayoutMethodId = method.Id,
                PayoutMethodName = method.Name,
                RequestedAmount = request.Amount,
                FeeType = method.FeeType,
                FeeValue = method.FeeValue,
                FeeAmount = feeAmount,
                NetAmount = request.Amount - feeAmount,
                MinAmount = method.MinAmount,
                MaxAmount = method.MaxAmount,
                EstimatedArrival = method.EstimatedArrival
            };

            return Result<WithdrawalPreviewDto>.Success(dto, "Withdrawal preview calculated.");
        }
    }
}
