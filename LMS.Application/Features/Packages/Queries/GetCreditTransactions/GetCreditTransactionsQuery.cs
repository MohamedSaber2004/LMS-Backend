using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Packages.Queries.GetCreditTransactions
{
    public class GetCreditTransactionsQuery : IRequest<Result<PagginatedResult<PackageCreditTransactionDto>>>
    {
        public int Page { get; set; } = PagginatedResult<PackageCreditTransactionDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<PackageCreditTransactionDto>.DefaultPageSize;
        public Guid? PackageId { get; set; }
        public CreditTransactionType? Type { get; set; }
    }

    public class GetCreditTransactionsQueryHandler
        : IRequestHandler<GetCreditTransactionsQuery, Result<PagginatedResult<PackageCreditTransactionDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetCreditTransactionsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PagginatedResult<PackageCreditTransactionDto>>> Handle(
            GetCreditTransactionsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var page = request.Page < 1
                ? PagginatedResult<PackageCreditTransactionDto>.DefaultPageNumber
                : request.Page;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<PackageCreditTransactionDto>.DefaultPageSize
                : request.PageSize > PagginatedResult<PackageCreditTransactionDto>.MaxPageSize
                    ? PagginatedResult<PackageCreditTransactionDto>.MaxPageSize
                    : request.PageSize;

            var query = _context.PackageCreditTransactions
                .AsNoTracking()
                .Include(t => t.LearnerPackage)
                .Where(t => t.LearnerId == learnerId);

            if (request.PackageId.HasValue)
            {
                query = query.Where(t => t.LearnerPackageId == request.PackageId.Value);
            }

            if (request.Type.HasValue)
            {
                query = query.Where(t => t.Type == request.Type.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(t => t.OccurredAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new PackageCreditTransactionDto
                {
                    Id = t.Id,
                    LearnerPackageId = t.LearnerPackageId,
                    PackageName = t.LearnerPackage.PackageName,
                    SessionId = t.SessionId,
                    SessionBookingId = t.SessionBookingId,
                    Type = t.Type,
                    SessionsDelta = t.SessionsDelta,
                    HoursDelta = t.HoursDelta,
                    MonetaryAmountSnapshot = t.MonetaryAmountSnapshot,
                    BalanceAfterSessions = t.BalanceAfterSessions,
                    Description = t.Description,
                    OccurredAtUtc = t.OccurredAtUtc
                })
                .ToListAsync(cancellationToken);

            var pagedResult = PagginatedResult<PackageCreditTransactionDto>.Create(items, totalCount, page, pageSize);

            return Result<PagginatedResult<PackageCreditTransactionDto>>.Success(
                pagedResult,
                "Credit transactions retrieved successfully.");
        }
    }
}
