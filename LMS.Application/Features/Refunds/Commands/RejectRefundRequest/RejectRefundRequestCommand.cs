using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Commands.RejectRefundRequest
{
    public class RejectRefundRequestCommand : IRequest<Result<RefundRequestDto>>
    {
        public Guid RefundRequestId { get; set; }
        public string AdminDecisionNotes { get; set; } = string.Empty;
    }

    public class RejectRefundRequestCommandValidator : AbstractValidator<RejectRefundRequestCommand>
    {
        public RejectRefundRequestCommandValidator()
        {
            RuleFor(x => x.RefundRequestId)
                .NotEmpty().WithMessage("RefundRequestId is required.");

            RuleFor(x => x.AdminDecisionNotes)
                .NotEmpty().WithMessage("AdminDecisionNotes is required when rejecting a refund request.")
                .MaximumLength(1000).WithMessage("AdminDecisionNotes cannot exceed 1000 characters.");
        }
    }

    public class RejectRefundRequestCommandHandler : IRequestHandler<RejectRefundRequestCommand, Result<RefundRequestDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public RejectRefundRequestCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<RefundRequestDto>> Handle(
            RejectRefundRequestCommand request,
            CancellationToken cancellationToken)
        {
            var refundRequest = await _context.RefundRequests
                .Include(r => r.LearnerPackage)
                .Include(r => r.Learner)
                    .ThenInclude(l => l.User)
                .FirstOrDefaultAsync(r => r.Id == request.RefundRequestId, cancellationToken)
                ?? throw new NotFoundException($"Refund request '{request.RefundRequestId}' was not found.");

            if (refundRequest.Status != RefundRequestStatus.PendingReview)
            {
                return Result<RefundRequestDto>.Failure("Only pending refund requests can be rejected.", 400);
            }

            refundRequest.Reject(
                _currentUserService.UserId,
                request.AdminDecisionNotes,
                DateTime.UtcNow);

            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RefundRequestDto
            {
                Id = refundRequest.Id,
                LearnerId = refundRequest.LearnerId,
                LearnerName = refundRequest.Learner?.User?.FullName,
                LearnerPackageId = refundRequest.LearnerPackageId,
                PackageName = refundRequest.LearnerPackage?.PackageName,
                PackageTotalSessions = refundRequest.LearnerPackage?.TotalSessions ?? 0,
                PackageRemainingSessions = refundRequest.LearnerPackage?.RemainingSessions ?? 0,
                PackageTotalPrice = refundRequest.LearnerPackage?.TotalPrice ?? 0m,
                RequestedAmount = refundRequest.RequestedAmount,
                ApprovedAmount = refundRequest.ApprovedAmount,
                Status = refundRequest.Status,
                EligibilityType = refundRequest.EligibilityType,
                LearnerReason = refundRequest.LearnerReason,
                RefundTransactionReference = refundRequest.RefundTransactionReference,
                AdminDecisionNotes = refundRequest.AdminDecisionNotes,
                ReviewedByUserId = refundRequest.ReviewedByUserId,
                ReviewedAtUtc = refundRequest.ReviewedAtUtc,
                CreatedAt = refundRequest.CreatedAt
            };

            return Result<RefundRequestDto>.Success(dto, "Refund request rejected.");
        }
    }
}
