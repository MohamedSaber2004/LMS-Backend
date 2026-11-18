using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerProfile.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerProfile.Queries.GetMyInstructors
{
    public class GetMyInstructorsQuery : IRequest<Result<PagginatedResult<LearnerInstructorSummaryDto>>>
    {
        public int PageNumber { get; set; } = PagginatedResult<LearnerInstructorSummaryDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<LearnerInstructorSummaryDto>.DefaultPageSize;
    }

    public class GetMyInstructorsQueryHandler
        : IRequestHandler<GetMyInstructorsQuery, Result<PagginatedResult<LearnerInstructorSummaryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyInstructorsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<LearnerInstructorSummaryDto>>> Handle(
            GetMyInstructorsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var completedBookings = await _context.SessionBookings
                .AsNoTracking()
                .Where(booking => booking.LearnerId == learnerId
                    && booking.Session.Status == SessionStatus.Completed
                    && booking.Status != BookingStatus.Cancelled
                    && booking.Status != BookingStatus.Declined
                    && booking.Session.Instructor.Application != null
                    && booking.Session.Instructor.Application.Status == InstructorApplicationStatus.Approved
                    && booking.Session.Instructor.User.IsActive
                    && !booking.Session.Instructor.User.IsDeleted)
                .Select(booking => new
                {
                    booking.Session.InstructorId,
                    booking.Session.StartsAtUtc,
                    booking.Session.DurationMinutes
                })
                .ToListAsync(cancellationToken);

            var statsByInstructor = completedBookings
                .GroupBy(row => row.InstructorId)
                .Select(group => new
                {
                    InstructorId = group.Key,
                    CompletedSessionsCount = group.Count(),
                    TotalMinutes = group.Sum(row => row.DurationMinutes),
                    FirstSessionAtUtc = group.Min(row => (DateTime?)row.StartsAtUtc),
                    LastSessionAtUtc = group.Max(row => (DateTime?)row.StartsAtUtc)
                })
                .OrderByDescending(row => row.LastSessionAtUtc)
                .ToList();

            var totalCount = statsByInstructor.Count;

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<LearnerInstructorSummaryDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<LearnerInstructorSummaryDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<LearnerInstructorSummaryDto>.MaxPageSize);

            var pagedRows = statsByInstructor
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var instructorIds = pagedRows.Select(row => row.InstructorId).ToList();

            var instructors = await _context.Instructors
                .AsNoTracking()
                .Include(instructor => instructor.User)
                    .ThenInclude(user => user.Country)
                .Where(instructor => instructorIds.Contains(instructor.Id))
                .ToDictionaryAsync(instructor => instructor.Id, cancellationToken);

            var reviewStats = await _context.Set<SessionReview>()
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId
                    && instructorIds.Contains(review.InstructorId))
                .GroupBy(review => review.InstructorId)
                .Select(group => new
                {
                    InstructorId = group.Key,
                    Count = group.Count(),
                    RatingSum = group.Sum(review => review.Rating)
                })
                .ToListAsync(cancellationToken);

            var instructorRatingStats = await _context.Set<LearnerReview>()
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId
                    && instructorIds.Contains(review.InstructorId))
                .GroupBy(review => review.InstructorId)
                .Select(group => new
                {
                    InstructorId = group.Key,
                    Count = group.Count(),
                    RatingSum = group.Sum(review => review.Rating)
                })
                .ToListAsync(cancellationToken);

            var items = pagedRows
                .Where(row => instructors.ContainsKey(row.InstructorId))
                .Select(row =>
                {
                    var instructor = instructors[row.InstructorId];
                    var reviewStat = reviewStats.FirstOrDefault(stat => stat.InstructorId == row.InstructorId);
                    var myReviewsCount = reviewStat?.Count ?? 0;

                    var instructorRatingStat = instructorRatingStats.FirstOrDefault(stat => stat.InstructorId == row.InstructorId);
                    var ratingsFromInstructorCount = instructorRatingStat?.Count ?? 0;

                    return new LearnerInstructorSummaryDto
                    {
                        InstructorId = instructor.Id,
                        UserId = instructor.UserId,
                        FullName = instructor.User.FullName,
                        ProfilePictureUrl = instructor.User.ProfilePictureUrl,
                        Specialization = instructor.Specialization,
                        CountryName = instructor.User.Country?.CountryEnName,
                        CountryCode = instructor.User.Country?.Code,
                        IsNativeSpeaker = instructor.IsNativeSpeaker,
                        Languages = instructor.GetLanguagesList(),
                        HourlyRate = instructor.HourlyRate,
                        Session25MinPrice = InstructorCardFactory.ResolveSessionPrice(instructor.HourlyRate, 25),
                        Session50MinPrice = InstructorCardFactory.ResolveSessionPrice(instructor.HourlyRate, 50),
                        RatingAverage = instructor.RatingAverage,
                        TotalReviews = instructor.TotalReviews,
                        Stats = new LearnerInstructorStatsDto
                        {
                            CompletedSessionsCount = row.CompletedSessionsCount,
                            TotalMinutes = row.TotalMinutes,
                            FirstSessionAtUtc = row.FirstSessionAtUtc,
                            LastSessionAtUtc = row.LastSessionAtUtc,
                            MyReviewsCount = myReviewsCount,
                            MyAverageRating = myReviewsCount == 0
                                ? 0m
                                : Math.Round(reviewStat!.RatingSum / (decimal)myReviewsCount, 2),
                            RatingsFromInstructorCount = ratingsFromInstructorCount,
                            AverageRatingFromInstructor = ratingsFromInstructorCount == 0
                                ? 0m
                                : Math.Round(instructorRatingStat!.RatingSum / (decimal)ratingsFromInstructorCount, 2)
                        }
                    };
                })
                .ToArray();

            return Result<PagginatedResult<LearnerInstructorSummaryDto>>.Success(
                PagginatedResult<LearnerInstructorSummaryDto>.Create(items, totalCount, pageNumber, pageSize),
                _localizer[LocalizationKeys.LearnerProfile.InstructorsRetrieved].Value);
        }
    }
}
