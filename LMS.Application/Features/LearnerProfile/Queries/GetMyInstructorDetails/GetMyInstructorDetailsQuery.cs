using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerProfile.DTOs;
using LMS.Application.Features.Sessions;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerProfile.Queries.GetMyInstructorDetails
{
    public class GetMyInstructorDetailsQuery : IRequest<Result<LearnerInstructorDetailsDto>>
    {
        public Guid InstructorId { get; set; }
    }

    public class GetMyInstructorDetailsQueryHandler
        : IRequestHandler<GetMyInstructorDetailsQuery, Result<LearnerInstructorDetailsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyInstructorDetailsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<LearnerInstructorDetailsDto>> Handle(
            GetMyInstructorDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(i => i.Application)
                .Include(i => i.User)
                    .ThenInclude(u => u.Country)
                .Include(i => i.Certificates)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId
                    && i.Application != null
                    && i.Application.Status == InstructorApplicationStatus.Approved
                    && i.User.IsActive
                    && !i.User.IsDeleted,
                    cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var completedSessionsDb = await _context.Sessions
                .AsNoTracking()
                .CountAsync(s => s.InstructorId == instructor.Id && s.Status == SessionStatus.Completed, cancellationToken);

            var totalStudents = await _context.SessionBookings
                .AsNoTracking()
                .Where(b => b.Session.InstructorId == instructor.Id && b.Session.Status == SessionStatus.Completed)
                .Select(b => b.LearnerId)
                .Distinct()
                .CountAsync(cancellationToken);

            var isWishlisted = await _context.Set<WishlistItem>()
                .AsNoTracking()
                .AnyAsync(w => w.LearnerId == learnerId && w.InstructorId == instructor.Id, cancellationToken);

            var hasFreeTrialAvailable = await SessionsValidation.HasFreeTrialAsync(
                _context, learnerId, cancellationToken);

            var availabilitySlots = await _context.InstructorAvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.InstructorId == instructor.Id)
                .ToListAsync(cancellationToken);

            var card = InstructorCardFactory.Build(
                instructor,
                completedSessionsDb,
                totalStudents,
                isWishlisted,
                hasFreeTrialAvailable,
                availabilitySlots);

            var reviews = await _context.Set<SessionReview>()
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId && review.InstructorId == instructor.Id)
                .OrderByDescending(review => review.CreatedAt)
                .Select(review => new
                {
                    review.Id,
                    review.Rating,
                    review.Comment,
                    review.CreatedAt,
                    review.SessionId,
                    SessionTitle = review.Session.Title,
                    SessionStartsAtUtc = review.Session.StartsAtUtc,
                    SessionDurationMinutes = review.Session.DurationMinutes
                })
                .ToListAsync(cancellationToken);

            var bookings = await _context.SessionBookings
                .AsNoTracking()
                .Include(booking => booking.Session)
                .Where(booking => booking.LearnerId == learnerId
                    && booking.Session.InstructorId == instructor.Id)
                .OrderByDescending(booking => booking.Session.StartsAtUtc)
                .ToListAsync(cancellationToken);

            var ratingsFromInstructorRows = await _context.Set<LearnerReview>()
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId && review.InstructorId == instructor.Id)
                .OrderByDescending(review => review.CreatedAt)
                .Select(review => new
                {
                    review.Id,
                    review.Rating,
                    review.Comment,
                    review.CreatedAt,
                    review.SessionId,
                    SessionTitle = review.Session.Title,
                    SessionStartsAtUtc = review.Session.StartsAtUtc,
                    SessionDurationMinutes = review.Session.DurationMinutes
                })
                .ToListAsync(cancellationToken);

            var ratingsFromInstructor = ratingsFromInstructorRows
                .Select(rating => new InstructorRatingOfLearnerDto
                {
                    Id = rating.Id,
                    Rating = rating.Rating,
                    Comment = rating.Comment,
                    CreatedAt = rating.CreatedAt,
                    SessionId = rating.SessionId,
                    SessionTitle = rating.SessionTitle,
                    SessionStartsAtUtc = rating.SessionStartsAtUtc,
                    SessionDurationMinutes = rating.SessionDurationMinutes
                })
                .ToArray();

            var reviewIdsBySession = reviews.ToDictionary(review => review.SessionId, review => review.Id);

            var myReviews = reviews
                .Select(review => new MyReviewItemDto
                {
                    Id = review.Id,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt,
                    SessionId = review.SessionId,
                    SessionTitle = review.SessionTitle,
                    SessionStartsAtUtc = review.SessionStartsAtUtc,
                    SessionDurationMinutes = review.SessionDurationMinutes,
                    InstructorId = instructor.Id,
                    InstructorName = instructor.User.FullName,
                    InstructorProfilePictureUrl = instructor.User.ProfilePictureUrl
                })
                .ToArray();

            var mySessions = bookings
                .Select(booking => new MySessionWithInstructorDto
                {
                    SessionId = booking.SessionId,
                    BookingId = booking.Id,
                    Title = booking.Session.Title,
                    Type = booking.Session.Type,
                    StartsAtUtc = booking.Session.StartsAtUtc,
                    EndsAtUtc = booking.Session.EndsAtUtc,
                    DurationMinutes = booking.Session.DurationMinutes,
                    Status = booking.Session.Status,
                    Price = booking.Session.Price,
                    IsTrial = booking.Session.IsTrial,
                    BookingStatus = booking.Status,
                    IsReviewed = reviewIdsBySession.ContainsKey(booking.SessionId),
                    ReviewId = reviewIdsBySession.TryGetValue(booking.SessionId, out var reviewId) ? reviewId : null,
                    CanReview = booking.Session.Status == SessionStatus.Completed
                        && booking.Status != BookingStatus.Cancelled
                        && booking.Status != BookingStatus.Declined
                        && !reviewIdsBySession.ContainsKey(booking.SessionId)
                })
                .ToArray();

            var completedSessions = bookings
                .Where(booking => booking.Session.Status == SessionStatus.Completed
                    && booking.Status != BookingStatus.Cancelled
                    && booking.Status != BookingStatus.Declined)
                .ToList();

            var stats = new LearnerInstructorStatsDto
            {
                CompletedSessionsCount = completedSessions.Count,
                TotalMinutes = completedSessions.Sum(booking => booking.Session.DurationMinutes),
                FirstSessionAtUtc = completedSessions.Count == 0
                    ? null
                    : completedSessions.Min(booking => booking.Session.StartsAtUtc),
                LastSessionAtUtc = completedSessions.Count == 0
                    ? null
                    : completedSessions.Max(booking => booking.Session.StartsAtUtc),
                MyReviewsCount = myReviews.Length,
                MyAverageRating = myReviews.Length == 0
                    ? 0m
                    : Math.Round((decimal)myReviews.Average(review => review.Rating), 2),
                RatingsFromInstructorCount = ratingsFromInstructor.Length,
                AverageRatingFromInstructor = ratingsFromInstructor.Length == 0
                    ? 0m
                    : Math.Round((decimal)ratingsFromInstructor.Average(rating => rating.Rating), 2)
            };

            var dto = new LearnerInstructorDetailsDto
            {
                Instructor = card,
                Stats = stats,
                MyReviews = myReviews,
                RatingsFromInstructor = ratingsFromInstructor,
                MySessions = mySessions
            };

            return Result<LearnerInstructorDetailsDto>.Success(
                dto,
                _localizer[LocalizationKeys.LearnerProfile.InstructorDetailsRetrieved].Value);
        }
    }
}
