using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Commands.CreateRefundRequest
{
    public class CreateRefundRequestCommand : IRequest<Result<RefundRequestDto>>
    {
        public Guid LearnerPackageId { get; set; }
        public decimal? RequestedAmount { get; set; }
        public string LearnerReason { get; set; } = string.Empty;
    }

    public class CreateRefundRequestCommandValidator : AbstractValidator<CreateRefundRequestCommand>
    {
        public CreateRefundRequestCommandValidator()
        {
            RuleFor(x => x.LearnerPackageId)
                .NotEmpty().WithMessage("LearnerPackageId is required.");

            RuleFor(x => x.LearnerReason)
                .NotEmpty().WithMessage("LearnerReason is required.")
                .MaximumLength(1000).WithMessage("LearnerReason cannot exceed 1000 characters.");

            RuleFor(x => x.RequestedAmount)
                .GreaterThan(0).WithMessage("RequestedAmount must be greater than zero.")
                .When(x => x.RequestedAmount.HasValue);
        }
    }

    public class CreateRefundRequestCommandHandler : IRequestHandler<CreateRefundRequestCommand, Result<RefundRequestDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public CreateRefundRequestCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<RefundRequestDto>> Handle(
            CreateRefundRequestCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var package = await _context.LearnerPackages
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    lp => lp.Id == request.LearnerPackageId && lp.LearnerId == learnerId,
                    cancellationToken)
                ?? throw new NotFoundException($"Package '{request.LearnerPackageId}' was not found.");

            var hasPendingRequest = await _context.RefundRequests
                .AnyAsync(
                    r => r.LearnerPackageId == request.LearnerPackageId
                        && r.Status == RefundRequestStatus.PendingReview,
                    cancellationToken);

            if (hasPendingRequest)
            {
                return Result<RefundRequestDto>.Failure(
                    "A pending refund request already exists for this package.", 409);
            }

            var nowUtc = DateTime.UtcNow;
            var within14Days = (nowUtc - package.CreatedAt).TotalDays <= 14;

            RefundEligibilityType eligibilityType;
            if (package.RemainingSessions == package.TotalSessions && within14Days)
            {
                eligibilityType = RefundEligibilityType.FullWithin14Days;
            }
            else if (package.RemainingSessions < package.TotalSessions)
            {
                eligibilityType = RefundEligibilityType.PartialReviewRequired;
            }
            else
            {
                eligibilityType = RefundEligibilityType.OutsideWindowReviewRequired;
            }

            var requestedAmount = request.RequestedAmount
                ?? (package.TotalSessions > 0
                    ? Math.Round(package.TotalPrice * ((decimal)package.RemainingSessions / package.TotalSessions), 2)
                    : 0m);

            var refundRequest = RefundRequest.Create(
                learnerId,
                package.Id,
                requestedAmount,
                eligibilityType,
                request.LearnerReason);

            _context.RefundRequests.Add(refundRequest);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RefundRequestDto
            {
                Id = refundRequest.Id,
                LearnerId = refundRequest.LearnerId,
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

            return Result<RefundRequestDto>.Success(dto, "Refund request submitted successfully.");
        }
    }
}
