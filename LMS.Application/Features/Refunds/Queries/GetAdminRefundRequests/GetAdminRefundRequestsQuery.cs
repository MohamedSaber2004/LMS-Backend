using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Queries.GetAdminRefundRequests
{
    public class GetAdminRefundRequestsQuery : IRequest<Result<PagginatedResult<RefundRequestDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public RefundRequestStatus? Status { get; set; }
        public RefundEligibilityType? EligibilityType { get; set; }
        public Guid? LearnerId { get; set; }
    }

    public class GetAdminRefundRequestsQueryHandler
        : IRequestHandler<GetAdminRefundRequestsQuery, Result<PagginatedResult<RefundRequestDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetAdminRefundRequestsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PagginatedResult<RefundRequestDto>>> Handle(
            GetAdminRefundRequestsQuery request,
            CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

            var query = _context.RefundRequests
                .AsNoTracking()
                .IgnoreQueryFilters()
                .AsQueryable();

            if (request.Status.HasValue)
            {
                query = query.Where(r => r.Status == request.Status.Value);
            }

            if (request.EligibilityType.HasValue)
            {
                query = query.Where(r => r.EligibilityType == request.EligibilityType.Value);
            }

            if (request.LearnerId.HasValue)
            {
                query = query.Where(r => r.LearnerId == request.LearnerId.Value);
            }

            query = query.OrderByDescending(r => r.CreatedAt);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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
                .ToListAsync(cancellationToken);

            var paged = new PagginatedResult<RefundRequestDto>(items, totalCount, page, pageSize);
            return Result<PagginatedResult<RefundRequestDto>>.Success(paged);
        }
    }
}
