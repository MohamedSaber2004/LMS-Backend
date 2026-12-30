using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Commands.MarkWithdrawalUnderReview
{
    public class MarkWithdrawalUnderReviewCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
    }

    public class MarkWithdrawalUnderReviewCommandHandler : IRequestHandler<MarkWithdrawalUnderReviewCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public MarkWithdrawalUnderReviewCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            MarkWithdrawalUnderReviewCommand request,
            CancellationToken cancellationToken)
        {
            var withdrawal = await _context.WithdrawalRequests
                .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Withdrawal request not found.");

            if (withdrawal.Status != WithdrawalRequestStatus.Pending)
            {
                throw new BadRequestException("Only pending withdrawal requests can be marked under review.");
            }

            withdrawal.MarkUnderReview(_currentUserService.UserId);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Withdrawal request marked as under review.");
        }
    }
}
