using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Queries.GetAdminRefundRequestById
{
    public class GetAdminRefundRequestByIdQuery : IRequest<Result<RefundRequestDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetAdminRefundRequestByIdQueryHandler
        : IRequestHandler<GetAdminRefundRequestByIdQuery, Result<RefundRequestDto>>
    {
        private readonly ILmsDbContext _context;

        public GetAdminRefundRequestByIdQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<RefundRequestDto>> Handle(
            GetAdminRefundRequestByIdQuery request,
            CancellationToken cancellationToken)
        {
            var dto = await _context.RefundRequests
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(r => r.Id == request.Id)
                .Select(r => new RefundRequestDto
                {
                    Id = r.Id,
                    LearnerId = r.LearnerId,
                    LearnerName = r.Learner.User.FullName,
                    LearnerPackageId = r.LearnerPackageId,
                    PackageName = r.LearnerPackage.PackageName,
                    PackageTotalSessions = r.LearnerPackage.TotalSessions,
                    PackageRemainingSessions = r.LearnerPackage.RemainingSessions,
                    PackageTotalPrice = r.LearnerPackage.TotalPrice,
                    RequestedAmount = r.RequestedAmount,
                    ApprovedAmount = r.ApprovedAmount,
                    Status = r.Status,
                    EligibilityType = r.EligibilityType,
                    LearnerReason = r.LearnerReason,
                    RefundTransactionReference = r.RefundTransactionReference,
                    AdminDecisionNotes = r.AdminDecisionNotes,
                    ReviewedByUserId = r.ReviewedByUserId,
                    ReviewedAtUtc = r.ReviewedAtUtc,
                    CreatedAt = r.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Refund request '{request.Id}' was not found.");

            return Result<RefundRequestDto>.Success(dto);
        }
    }
}
