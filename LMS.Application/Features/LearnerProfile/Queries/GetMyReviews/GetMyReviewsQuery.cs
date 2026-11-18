using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerProfile.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerProfile.Queries.GetMyReviews
{
    public class GetMyReviewsQuery : IRequest<Result<PagginatedResult<MyReviewItemDto>>>
    {
        public Guid? InstructorId { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<MyReviewItemDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<MyReviewItemDto>.DefaultPageSize;
    }

    public class GetMyReviewsQueryHandler
        : IRequestHandler<GetMyReviewsQuery, Result<PagginatedResult<MyReviewItemDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyReviewsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<MyReviewItemDto>>> Handle(
            GetMyReviewsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var query = _context.Set<SessionReview>()
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId);

            if (request.InstructorId.HasValue && request.InstructorId.Value != Guid.Empty)
            {
                query = query.Where(review => review.InstructorId == request.InstructorId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<MyReviewItemDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<MyReviewItemDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<MyReviewItemDto>.MaxPageSize);

            var rows = await query
                .OrderByDescending(review => review.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(review => new
                {
                    review.Id,
                    review.Rating,
                    review.Comment,
                    review.CreatedAt,
                    review.SessionId,
                    SessionTitle = review.Session.Title,
                    SessionStartsAtUtc = review.Session.StartsAtUtc,
                    SessionDurationMinutes = review.Session.DurationMinutes,
                    review.InstructorId,
                    InstructorName = review.Instructor.User.FullName,
                    InstructorProfilePictureUrl = review.Instructor.User.ProfilePictureUrl
                })
                .ToListAsync(cancellationToken);

            var items = rows
                .Select(row => new MyReviewItemDto
                {
                    Id = row.Id,
                    Rating = row.Rating,
                    Comment = row.Comment,
                    CreatedAt = row.CreatedAt,
                    SessionId = row.SessionId,
                    SessionTitle = row.SessionTitle,
                    SessionStartsAtUtc = row.SessionStartsAtUtc,
                    SessionDurationMinutes = row.SessionDurationMinutes,
                    InstructorId = row.InstructorId,
                    InstructorName = row.InstructorName,
                    InstructorProfilePictureUrl = row.InstructorProfilePictureUrl
                })
                .ToArray();

            return Result<PagginatedResult<MyReviewItemDto>>.Success(
                PagginatedResult<MyReviewItemDto>.Create(items, totalCount, pageNumber, pageSize),
                _localizer[LocalizationKeys.LearnerProfile.ReviewsRetrieved].Value);
        }
    }
}
