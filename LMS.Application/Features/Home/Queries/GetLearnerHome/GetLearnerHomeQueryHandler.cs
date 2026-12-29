using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.Home.DTOs;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Sessions;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Home.Queries.GetLearnerHome
{
    public class GetLearnerHomeQueryHandler
        : IRequestHandler<GetLearnerHomeQuery, Result<LearnerHomeDto>>
    {
        private const int UpcomingSessionsLimit = 5;
        private const int AttentionItemsLimit = 5;
        private const int ContinueWatchingLimit = 5;
        private const int MyCoursesScanLimit = 50;
        private const int DiscoverInstructorsLimit = 8;
        private const int GroupSessionsLimit = 5;
        private const int CoursesLimit = 5;

        private readonly ILmsDbContext _context;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public GetLearnerHomeQueryHandler(
            ILmsDbContext context,
            IServiceScopeFactory scopeFactory,
            ICurrentUserService currentUserService,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _scopeFactory = scopeFactory;
            _currentUserService = currentUserService;
            _localizer = localizer;
            _scheduling = options.Value;
        }

        public async Task<Result<LearnerHomeDto>> Handle(
            GetLearnerHomeQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var learner = userId == Guid.Empty
                ? null
                : await _context.Learners
                    .AsNoTracking()
                    .Where(item => item.UserId == userId)
                    .Select(item => new
                    {
                        item.Id,
                        item.HourlyRate,
                        item.User.FullName,
                        item.User.ProfilePictureUrl
                    })
                    .FirstOrDefaultAsync(cancellationToken);

            if (learner is null)
            {
                throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, userId);
            }

            var maxPrice = request.MaxPrice ?? learner.HourlyRate;

            var attentionTask = RunInNewScopeAsync(
                context => LoadAttentionAsync(context, learner.Id, userId, cancellationToken));

            var balanceTask = RunInNewScopeAsync(
                context => LoadBalanceAsync(context, learner.Id, cancellationToken));

            var sessionsTask = RunInNewScopeAsync(
                context => LoadSessionsAsync(context, learner.Id, cancellationToken));

            var learningTask = RunInNewScopeAsync(
                context => LoadLearningAsync(context, learner.Id, cancellationToken));

            var instructorsTask = RunInNewScopeAsync(
                context => LoadInstructorsAsync(context, learner.Id, maxPrice, cancellationToken));

            await Task.WhenAll(attentionTask, balanceTask, sessionsTask, learningTask, instructorsTask);

            var sessions = sessionsTask.Result;
            var learning = learningTask.Result;

            var upcoming = sessions.Upcoming
                .OrderBy(session => session.StartsAtUtc)
                .ToArray();

            var aboutUs = await _context.AboutUs
                .AsNoTracking()
                .Select(a => new AboutUsSummaryDto
                {
                    Title = a.Title,
                    ShortDescription = a.ShortDescription,
                    ImageUrl = a.ImageUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            var home = new LearnerHomeDto
            {
                Header = new LearnerHomeHeaderDto
                {
                    FullName = learner.FullName,
                    ProfilePictureUrl = learner.ProfilePictureUrl
                },
                Balance = balanceTask.Result,
                NextSession = upcoming.FirstOrDefault(),
                LaterSessions = upcoming
                    .Skip(1)
                    .Take(UpcomingSessionsLimit - 1)
                    .ToArray(),
                Attention = attentionTask.Result,
                ContinueWatching = learning.ContinueWatching,
                AboutUs = aboutUs,
                Discover = new LearnerHomeDiscoverDto
                {
                    MaxPrice = maxPrice,
                    Instructors = instructorsTask.Result
                },
                GroupSessions = sessions.GroupSessions,
                Courses = new LearnerHomeCoursesDto
                {
                    Categories = learning.Categories,
                    Items = learning.Courses
                }
            };

            return Result<LearnerHomeDto>.Success(
                home,
                _localizer[LocalizationKeys.Home.Retrieved].Value);
        }

        private async Task<T> RunInNewScopeAsync<T>(Func<ILmsDbContext, Task<T>> branch)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ILmsDbContext>();

            return await branch(context);
        }

        private async Task<LearnerHomeAttentionDto> LoadAttentionAsync(
            ILmsDbContext context,
            Guid learnerId,
            Guid userId,
            CancellationToken cancellationToken)
        {
            var pendingQuery = context.RescheduleRequests
                .AsNoTracking()
                .Where(reschedule => reschedule.Status == RescheduleRequestStatus.Pending
                    && reschedule.Session.Bookings.Any(booking => booking.LearnerId == learnerId
                        && booking.Status == BookingStatus.Confirmed));

            var sessionsToRateQuery = SessionsToRateQuery(context, learnerId);

            var pendingCount = await pendingQuery.CountAsync(cancellationToken);

            var pendingRequests = await pendingQuery
                .OrderByDescending(reschedule => reschedule.CreatedAt)
                .Take(AttentionItemsLimit)
                .Select(reschedule => new LearnerRescheduleRequestDto
                {
                    Id = reschedule.Id,
                    SessionId = reschedule.SessionId,
                    SessionTitle = reschedule.Session.Title,
                    InstructorName = reschedule.Session.Instructor.User.FullName,
                    InstructorProfilePictureUrl = reschedule.Session.Instructor.User.ProfilePictureUrl,
                    CurrentStartsAtUtc = reschedule.Session.StartsAtUtc,
                    CurrentEndsAtUtc = reschedule.Session.EndsAtUtc,
                    ProposedStartsAtUtc = reschedule.FromUtc,
                    ProposedEndsAtUtc = reschedule.ToUtc,
                    Status = reschedule.Status,
                    RequestedByType = reschedule.RequestedByType,
                    IsRequestedByMe = reschedule.RequestedByUserId == userId,
                    CreatedAt = reschedule.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var sessionsToRateCount = await sessionsToRateQuery.CountAsync(cancellationToken);

            var sessionsToRateBookings = await sessionsToRateQuery
                .Include(booking => booking.Session)
                    .ThenInclude(session => session.Instructor)
                        .ThenInclude(instructor => instructor.User)
                .Include(booking => booking.Session)
                    .ThenInclude(session => session.LiveRoom)
                .OrderByDescending(booking => booking.Session.EndsAtUtc)
                .Take(AttentionItemsLimit)
                .ToListAsync(cancellationToken);

            var sessionsToRate = sessionsToRateBookings
                .Select(booking => SessionMapper.ToDto(
                    booking.Session,
                    booking.Session.Instructor?.User?.FullName ?? string.Empty,
                    booking,
                    isRated: false,
                    instructorProfilePictureUrl: booking.Session.Instructor?.User?.ProfilePictureUrl))
                .ToArray();

            return new LearnerHomeAttentionDto
            {
                Count = pendingCount + sessionsToRateCount,
                PendingRescheduleRequests = pendingRequests,
                SessionsToRate = sessionsToRate
            };
        }

        private async Task<LearnerHomeBalanceDto> LoadBalanceAsync(
            ILmsDbContext context,
            Guid learnerId,
            CancellationToken cancellationToken)
        {
            var defaultInstructorName = _localizer[LocalizationKeys.Packages.AllInstructors].Value;
            var nowUtc = DateTime.UtcNow;

            var packages = await context.LearnerPackages
                .AsNoTracking()
                .Where(package => package.LearnerId == learnerId)
                .OrderByDescending(package => package.CreatedAt)
                .Select(package => new LearnerPackageDto
                {
                    Id = package.Id,
                    InstructorId = package.InstructorId,
                    InstructorFullName = package.Instructor != null && package.Instructor.User != null
                        ? package.Instructor.User.FullName
                        : defaultInstructorName,
                    PackageName = package.PackageName,
                    TotalHours = package.TotalHours,
                    RemainingHours = package.RemainingHours,
                    HourlyRateSnapshot = package.HourlyRateSnapshot,
                    TotalPrice = package.TotalPrice,
                    IsActive = package.IsActive && !package.IsExpired && package.ExpiresAtUtc > nowUtc,
                    ExpiresAtUtc = package.ExpiresAtUtc,
                    IsExpired = package.IsExpired || package.ExpiresAtUtc <= nowUtc,
                    AutoRenewEnabled = package.AutoRenewEnabled,
                    CreatedAt = package.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var trialPeriod = await SessionsValidation.ResolveCurrentTrialPeriodAsync(
                context, DateTime.UtcNow, cancellationToken);

            var remainingFreeTrials = await SessionsValidation.RemainingFreeTrialsAsync(
                context, learnerId, trialPeriod, cancellationToken);

            var activePackages = packages
                .Where(package => package.IsActive && package.RemainingHours > 0)
                .ToList();

            var wallet = new LearnerSessionsWalletDto
            {
                TotalSessions = activePackages.Sum(package => package.TotalHours),
                RemainingSessions = activePackages.Sum(package => package.RemainingHours),
                ActivePlanName = activePackages.FirstOrDefault()?.PackageName,
                HasFreeTrialAvailable = remainingFreeTrials > 0,
                RemainingFreeTrials = remainingFreeTrials,
                FreeTrialEndsAtUtc = remainingFreeTrials > 0 ? trialPeriod?.EndsAtUtc : null,
                Packages = packages
            };

            var subscriptions = await context.LearnerSubscriptions
                .AsNoTracking()
                .Include(subscription => subscription.Category)
                .Include(subscription => subscription.Plan)
                    .ThenInclude(plan => plan.Category)
                .Where(subscription => subscription.LearnerId == learnerId)
                .OrderByDescending(subscription => subscription.CreatedAt)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            var activeSubscription = subscriptions
                .Select(subscription => LearnerSubscriptionMapper.Map(
                    subscription,
                    subscription.Plan!,
                    subscription.CategoryId.HasValue
                        ? subscription.Category?.Name
                        : subscription.Plan!.Category?.Name,
                    now))
                .FirstOrDefault(subscription => subscription.IsActiveNow);

            return new LearnerHomeBalanceDto
            {
                Wallet = wallet,
                ActiveSubscription = activeSubscription
            };
        }

        private async Task<LearnerHomeSessions> LoadSessionsAsync(
            ILmsDbContext context,
            Guid learnerId,
            CancellationToken cancellationToken)
        {
            var upcomingQuery = SessionTabFilter.ApplyToBookings(
                context.SessionBookings
                    .AsNoTracking()
                    .Include(booking => booking.Session)
                        .ThenInclude(session => session.Instructor)
                            .ThenInclude(instructor => instructor.User)
                    .Include(booking => booking.Session)
                        .ThenInclude(session => session.LiveRoom)
                    .Where(booking => booking.LearnerId == learnerId),
                SessionTab.Upcoming);

            var bookings = await upcomingQuery
                .OrderBy(booking => booking.Session.StartsAtUtc)
                .Take(UpcomingSessionsLimit)
                .ToListAsync(cancellationToken);

            var sessionIds = bookings.Select(booking => booking.SessionId).ToList();

            var ratedSessionIds = (await context.SessionReviews
                .AsNoTracking()
                .Where(review => review.LearnerId == learnerId
                    && sessionIds.Contains(review.SessionId))
                .Select(review => review.SessionId)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            var upcoming = bookings
                .Select(booking => SessionMapper.ToDto(
                    booking.Session,
                    booking.Session.Instructor?.User?.FullName ?? string.Empty,
                    booking,
                    isRated: ratedSessionIds.Contains(booking.SessionId),
                    instructorProfilePictureUrl: booking.Session.Instructor?.User?.ProfilePictureUrl))
                .ToArray();

            var joinClosesAt = DateTime.UtcNow.AddHours(_scheduling.GroupJoinCutoffHours);

            var groupSessions = await context.Sessions
                .AsNoTracking()
                .Include(session => session.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(session => session.LiveRoom)
                .Include(session => session.Bookings)
                .Where(session => session.Type == SessionType.Group
                    && session.Status == SessionStatus.Confirmed
                    && session.StartsAtUtc > joinClosesAt
                    && session.SeatsBooked < session.SeatCapacity)
                .OrderBy(session => session.StartsAtUtc)
                .Take(GroupSessionsLimit)
                .ToListAsync(cancellationToken);

            var groupItems = groupSessions
                .Select(session => SessionMapper.ToDto(
                    session,
                    session.Instructor?.User?.FullName ?? string.Empty,
                    session.Bookings.FirstOrDefault(booking => booking.LearnerId == learnerId
                        && booking.Status == BookingStatus.Confirmed),
                    instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl))
                .ToArray();

            return new LearnerHomeSessions(upcoming, groupItems);
        }

        private async Task<LearnerHomeLearning> LoadLearningAsync(
            ILmsDbContext context,
            Guid learnerId,
            CancellationToken cancellationToken)
        {
            var enrollments = await context.CourseEnrollments
                .AsNoTracking()
                .Where(enrollment => enrollment.LearnerId == learnerId)
                .OrderByDescending(enrollment => enrollment.CreatedAt)
                .Take(MyCoursesScanLimit)
                .Select(enrollment => new
                {
                    enrollment.CourseId,
                    enrollment.CreatedAt,
                    enrollment.PricePaid,
                    enrollment.Course.CategoryId,
                    CategoryName = enrollment.Course.Category != null
                        ? enrollment.Course.Category.Name
                        : null,
                    enrollment.Course.Title,
                    enrollment.Course.Description,
                    enrollment.Course.CoverUrl,
                    enrollment.Course.Level,
                    LessonCount = enrollment.Course.Lessons.Count(lesson => lesson.IsActive)
                })
                .ToListAsync(cancellationToken);

            var courseIds = enrollments.Select(enrollment => enrollment.CourseId).ToArray();

            var progressRows = await context.LessonProgress
                .AsNoTracking()
                .Where(progress => progress.LearnerId == learnerId
                    && courseIds.Contains(progress.Lesson.CourseId))
                .Select(progress => new
                {
                    CourseId = progress.Lesson.CourseId,
                    progress.LessonId,
                    LessonTitle = progress.Lesson.Title,
                    progress.IsCompleted,
                    progress.LastWatchedSeconds,
                    progress.CreatedAt,
                    progress.UpdatedAt
                })
                .ToListAsync(cancellationToken);

            var continueWatching = new List<MyCourseDto>(ContinueWatchingLimit);

            foreach (var enrollment in enrollments)
            {
                var rows = progressRows
                    .Where(row => row.CourseId == enrollment.CourseId)
                    .ToList();

                var last = rows
                    .OrderByDescending(row => row.UpdatedAt ?? row.CreatedAt)
                    .FirstOrDefault();

                if (last is null
                    || rows.Count(row => row.IsCompleted) >= enrollment.LessonCount)
                {
                    continue;
                }

                continueWatching.Add(new MyCourseDto
                {
                    CourseId = enrollment.CourseId,
                    CategoryId = enrollment.CategoryId,
                    CategoryName = enrollment.CategoryName,
                    Title = enrollment.Title,
                    Description = enrollment.Description,
                    CoverUrl = enrollment.CoverUrl,
                    Level = enrollment.Level,
                    LessonCount = enrollment.LessonCount,
                    CompletedLessonCount = rows.Count(row => row.IsCompleted),
                    LastLessonId = last.LessonId,
                    LastLessonTitle = last.LessonTitle,
                    LastWatchedSeconds = last.LastWatchedSeconds,
                    LastLessonIsCompleted = last.IsCompleted,
                    EnrolledAtUtc = enrollment.CreatedAt,
                    PricePaid = enrollment.PricePaid
                });

                if (continueWatching.Count == ContinueWatchingLimit)
                {
                    break;
                }
            }

            var categories = await context.CourseCategories
                .AsNoTracking()
                .Where(category => category.IsActive)
                .OrderBy(category => category.Order)
                .ThenBy(category => category.Name)
                .Select(category => new CourseCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Order = category.Order,
                    IsActive = category.IsActive,
                    CourseCount = category.Courses.Count(course => course.IsActive
                        && course.Lessons.Any(lesson => lesson.IsActive))
                })
                .ToListAsync(cancellationToken);

            var courses = await context.Courses
                .AsNoTracking()
                .Where(course => course.IsActive && course.Lessons.Any(lesson => lesson.IsActive))
                .OrderBy(course => course.Order)
                .ThenBy(course => course.CreatedAt)
                .Take(CoursesLimit)
                .Select(course => new CourseListItemDto
                {
                    Id = course.Id,
                    CategoryId = course.CategoryId,
                    CategoryName = course.Category != null ? course.Category.Name : null,
                    Title = course.Title,
                    Description = course.Description,
                    CoverUrl = course.CoverUrl,
                    Level = course.Level,
                    Order = course.Order,
                    Price = course.Price,
                    IsFreeTrialEnabled = course.IsFreeTrialEnabled,
                    IsActive = course.IsActive,
                    LessonCount = course.Lessons.Count(lesson => lesson.IsActive)
                })
                .ToListAsync(cancellationToken);

            return new LearnerHomeLearning(
                continueWatching.ToArray(),
                categories.ToArray(),
                courses.ToArray());
        }

        private async Task<InstructorCardDto[]> LoadInstructorsAsync(
            ILmsDbContext context,
            Guid learnerId,
            decimal? maxPrice,
            CancellationToken cancellationToken)
        {
            var query = context.Instructors
                .AsNoTracking()
                .Include(instructor => instructor.Application)
                .Include(instructor => instructor.User)
                    .ThenInclude(user => user.Country)
                .Include(instructor => instructor.Certificates)
                .Where(instructor => instructor.Application != null
                    && instructor.Application.Status == InstructorApplicationStatus.Approved
                    && instructor.User.IsActive
                    && !instructor.User.IsDeleted);

            if (maxPrice.HasValue)
            {
                query = query.Where(instructor => instructor.HourlyRate <= maxPrice.Value);
            }

            var instructors = await query
                .OrderByDescending(instructor => instructor.RatingAverage)
                .ThenByDescending(instructor => instructor.Sessions.Count(session =>
                    session.Status == SessionStatus.Completed))
                .ThenByDescending(instructor => instructor.TotalReviews)
                .ThenBy(instructor => instructor.Id)
                .Take(DiscoverInstructorsLimit)
                .ToListAsync(cancellationToken);

            var instructorIds = instructors.Select(instructor => instructor.Id).ToList();

            var completedSessionsDict = await context.Sessions
                .AsNoTracking()
                .Where(session => instructorIds.Contains(session.InstructorId)
                    && session.Status == SessionStatus.Completed)
                .GroupBy(session => session.InstructorId)
                .Select(group => new { InstructorId = group.Key, Count = group.Count() })
                .ToDictionaryAsync(item => item.InstructorId, item => item.Count, cancellationToken);

            var totalStudentsDict = await context.SessionBookings
                .AsNoTracking()
                .Where(booking => instructorIds.Contains(booking.Session.InstructorId)
                    && booking.Session.Status == SessionStatus.Completed)
                .GroupBy(booking => booking.Session.InstructorId)
                .Select(group => new
                {
                    InstructorId = group.Key,
                    Count = group.Select(booking => booking.LearnerId).Distinct().Count()
                })
                .ToDictionaryAsync(item => item.InstructorId, item => item.Count, cancellationToken);

            var wishlistedInstructorIds = (await context.WishlistItems
                .AsNoTracking()
                .Where(item => item.LearnerId == learnerId
                    && instructorIds.Contains(item.InstructorId))
                .Select(item => item.InstructorId)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            var hasFreeTrialAvailable = await SessionsValidation.HasFreeTrialAsync(
                context, learnerId, cancellationToken);

            var availabilitySlots = await context.InstructorAvailabilitySlots
                .AsNoTracking()
                .Where(slot => instructorIds.Contains(slot.InstructorId))
                .ToListAsync(cancellationToken);

            var availabilitySlotsByInstructor = availabilitySlots
                .GroupBy(slot => slot.InstructorId)
                .ToDictionary(group => group.Key, group => group.ToArray());

            return instructors
                .Select(instructor => InstructorCardFactory.Build(
                    instructor,
                    completedSessionsCount: completedSessionsDict.GetValueOrDefault(instructor.Id, 0),
                    totalStudentsCount: totalStudentsDict.GetValueOrDefault(instructor.Id, 0),
                    isWishlisted: wishlistedInstructorIds.Contains(instructor.Id),
                    hasFreeTrialAvailable: hasFreeTrialAvailable,
                    availabilitySlots: availabilitySlotsByInstructor.GetValueOrDefault(instructor.Id)))
                .ToArray();
        }

        private static IQueryable<SessionBooking> SessionsToRateQuery(
            ILmsDbContext context,
            Guid learnerId) =>
            context.SessionBookings
                .AsNoTracking()
                .Where(booking => booking.LearnerId == learnerId
                    && booking.Status == BookingStatus.Confirmed
                    && booking.Session.Status == SessionStatus.Completed
                    && !context.SessionReviews.Any(review =>
                        review.SessionId == booking.SessionId
                        && review.LearnerId == learnerId));

        private sealed record LearnerHomeSessions(
            SessionDto[] Upcoming,
            SessionDto[] GroupSessions);

        private sealed record LearnerHomeLearning(
            MyCourseDto[] ContinueWatching,
            CourseCategoryDto[] Categories,
            CourseListItemDto[] Courses);
    }
}
