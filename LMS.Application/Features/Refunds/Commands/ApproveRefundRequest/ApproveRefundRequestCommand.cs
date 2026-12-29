using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Commands.ApproveRefundRequest
{
    public class ApproveRefundRequestCommand : IRequest<Result<RefundRequestDto>>
    {
        public Guid RefundRequestId { get; set; }
        public decimal ApprovedAmount { get; set; }
        public string RefundTransactionReference { get; set; } = string.Empty;
        public string? AdminDecisionNotes { get; set; }
    }

    public class ApproveRefundRequestCommandValidator : AbstractValidator<ApproveRefundRequestCommand>
    {
        public ApproveRefundRequestCommandValidator()
        {
            RuleFor(x => x.RefundRequestId)
                .NotEmpty().WithMessage("RefundRequestId is required.");

            RuleFor(x => x.ApprovedAmount)
                .GreaterThan(0).WithMessage("ApprovedAmount must be greater than zero.");

            RuleFor(x => x.RefundTransactionReference)
                .NotEmpty().WithMessage("RefundTransactionReference is required.")
                .MaximumLength(200).WithMessage("RefundTransactionReference cannot exceed 200 characters.");

            RuleFor(x => x.AdminDecisionNotes)
                .MaximumLength(1000).WithMessage("AdminDecisionNotes cannot exceed 1000 characters.")
                .When(x => !string.IsNullOrEmpty(x.AdminDecisionNotes));
        }
    }

    public class ApproveRefundRequestCommandHandler : IRequestHandler<ApproveRefundRequestCommand, Result<RefundRequestDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ApproveRefundRequestCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<RefundRequestDto>> Handle(
            ApproveRefundRequestCommand request,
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
                return Result<RefundRequestDto>.Failure("Only pending refund requests can be approved.", 400);
            }

            var nowUtc = DateTime.UtcNow;
            refundRequest.Approve(
                request.ApprovedAmount,
                request.RefundTransactionReference,
                _currentUserService.UserId,
                request.AdminDecisionNotes,
                nowUtc);

            var package = refundRequest.LearnerPackage;
            var removedSessions = package.RemainingSessions;
            package.MarkExpired();

            var transaction = PackageCreditTransaction.Create(
                package.Id,
                package.LearnerId,
                CreditTransactionType.AdminAdjustment,
                -removedSessions,
                0,
                -request.ApprovedAmount,
                $"Manual refund approved (Ref: {request.RefundTransactionReference.Trim()})",
                occurredAtUtc: nowUtc);

            _context.PackageCreditTransactions.Add(transaction);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RefundRequestDto
            {
                Id = refundRequest.Id,
                LearnerId = refundRequest.LearnerId,
                LearnerName = refundRequest.Learner?.User?.FullName,
                LearnerPackageId = refundRequest.LearnerPackageId,
                PackageName = package.PackageName,
                PackageTotalSessions = package.TotalSessions,
                PackageRemainingSessions = package.RemainingSessions,
                PackageTotalPrice = package.TotalPrice,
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

            return Result<RefundRequestDto>.Success(dto, "Refund request approved and package deactivated.");
        }
    }
}
