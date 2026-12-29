using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Refunds.Queries.GetLearnerRefundRequests
{
    public class GetLearnerRefundRequestsQuery : IRequest<Result<PagginatedResult<RefundRequestDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class GetLearnerRefundRequestsQueryHandler
        : IRequestHandler<GetLearnerRefundRequestsQuery, Result<PagginatedResult<RefundRequestDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetLearnerRefundRequestsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PagginatedResult<RefundRequestDto>>> Handle(
            GetLearnerRefundRequestsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

            var query = _context.RefundRequests
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(r => r.LearnerId == learnerId)
                .OrderByDescending(r => r.CreatedAt);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RefundRequestDto
                {
                    Id = r.Id,
                    LearnerId = r.LearnerId,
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
