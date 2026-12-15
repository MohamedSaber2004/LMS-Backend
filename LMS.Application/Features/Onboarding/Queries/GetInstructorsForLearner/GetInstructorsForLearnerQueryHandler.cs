using LMS.API.Services;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Sessions;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorsForLearner
{
    public class GetInstructorsForLearnerQueryHandler
        : IRequestHandler<GetInstructorsForLearnerQuery, Result<PagginatedResult<InstructorCardDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ICurrentUserService _currentUserService;

        public GetInstructorsForLearnerQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _localizer = localizer;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PagginatedResult<InstructorCardDto>>> Handle(
            GetInstructorsForLearnerQuery request,
            CancellationToken cancellationToken)
        {
            var learner = _currentUserService.UserId == Guid.Empty
                ? null
                : await _context.Learners
                    .AsNoTracking()
                    .Where(l => l.UserId == _currentUserService.UserId)
                    .Select(l => new { l.Id, l.HourlyRate })
                    .FirstOrDefaultAsync(cancellationToken);

            var query = _context.Instructors
                .AsNoTracking()
                .Include(instructor => instructor.Application)
                .Include(instructor => instructor.User)
                    .ThenInclude(user => user.Country)
                .Include(instructor => instructor.Certificates)
                .Where(instructor => instructor.Application != null
                    && instructor.Application.Status == InstructorApplicationStatus.Approved
                    && instructor.User.IsActive
                    && !instructor.User.IsDeleted);

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(instructor => instructor.HourlyRate <= request.MaxPrice.Value);
            }
            else if (learner?.HourlyRate.HasValue == true)
            {
                query = query.Where(instructor => instructor.HourlyRate <= learner.HourlyRate.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(instructor => instructor.HourlyRate >= request.MinPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(instructor =>
                    instructor.User.FullName.ToLower().Contains(search) ||
                    (instructor.User.Email != null && instructor.User.Email.ToLower().Contains(search)) ||
                    instructor.Specialization.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Specialization))
            {
                var specialization = request.Specialization.Trim();
                query = query.Where(instructor => instructor.Specialization.Contains(specialization));
            }

            if (request.CountryId.HasValue)
            {
                query = query.Where(instructor => instructor.User.CountryId == request.CountryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Language))
            {
                var lang = request.Language.Trim();
                query = query.Where(instructor => instructor.Languages.Contains(lang));
            }

            if (request.IsNativeSpeaker.HasValue)
            {
                query = query.Where(instructor => instructor.IsNativeSpeaker == request.IsNativeSpeaker.Value);
            }

            if (request.Ranking != RankingFilter.All)
            {
                query = ApplyRelevanceOrder(query);

                if (request.Ranking == RankingFilter.Top5)
                {
                    query = query.Take(5);
                }
                else if (request.Ranking == RankingFilter.Top10)
                {
                    query = query.Take(10);
                }
            }

            if (request.Day.HasValue)
            {
                var day = request.Day.Value;

                var after = request.After ?? new TimeSpan(0, 23, 59, 59, 999);
                var before = request.Before ?? TimeSpan.Zero;

                query = query.Where(instructor => instructor.AvailabilitySlots.Any(slot =>
                    slot.Day == day
                    && slot.StartTime <= after
                    && slot.EndTime >= before));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<InstructorCardDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<InstructorCardDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<InstructorCardDto>.MaxPageSize);

            var instructors = await ApplySort(query, request.Sort)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var instructorIds = instructors.Select(i => i.Id).ToList();

            var completedSessionsDict = await _context.Sessions
                .AsNoTracking()
                .Where(s => instructorIds.Contains(s.InstructorId) && s.Status == SessionStatus.Completed)
                .GroupBy(s => s.InstructorId)
                .Select(g => new { InstructorId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.InstructorId, x => x.Count, cancellationToken);

            var totalStudentsDict = await _context.SessionBookings
                .AsNoTracking()
                .Where(b => instructorIds.Contains(b.Session.InstructorId) && b.Session.Status == SessionStatus.Completed)
                .GroupBy(b => b.Session.InstructorId)
                .Select(g => new { InstructorId = g.Key, Count = g.Select(b => b.LearnerId).Distinct().Count() })
                .ToDictionaryAsync(x => x.InstructorId, x => x.Count, cancellationToken);

            var wishlistedInstructorIds = new HashSet<Guid>();
            if (learner != null)
            {
                var wishlisted = await _context.Set<WishlistItem>()
                    .AsNoTracking()
                    .Where(w => w.LearnerId == learner.Id && instructorIds.Contains(w.InstructorId))
                    .Select(w => w.InstructorId)
                    .ToListAsync(cancellationToken);

                wishlistedInstructorIds = new HashSet<Guid>(wishlisted);
            }

            var hasFreeTrialAvailable = learner != null
                && await SessionsValidation.HasFreeTrialAsync(_context, learner.Id, cancellationToken);

            var availabilitySlots = await _context.InstructorAvailabilitySlots
                .AsNoTracking()
                .Where(slot => instructorIds.Contains(slot.InstructorId))
                .ToListAsync(cancellationToken);

            var availabilitySlotsByInstructor = availabilitySlots
                .Where(slot => !request.Day.HasValue || slot.Day == request.Day.Value)
                .GroupBy(slot => slot.InstructorId)
                .ToDictionary(group => group.Key, group => group.ToArray());

            var items = instructors
                .Select(instructor => MapToCard(
                    instructor,
                    completedSessionsCount: Math.Max(instructor.CompletedSessionsCount, completedSessionsDict.GetValueOrDefault(instructor.Id, 0)),
                    totalStudentsCount: totalStudentsDict.GetValueOrDefault(instructor.Id, 0),
                    isWishlisted: wishlistedInstructorIds.Contains(instructor.Id),
                    hasFreeTrialAvailable: hasFreeTrialAvailable,
                    availabilitySlots: availabilitySlotsByInstructor.GetValueOrDefault(instructor.Id)))
                .ToArray();

            var result = PagginatedResult<InstructorCardDto>.Create(items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<InstructorCardDto>>.Success(
                result,
                _localizer[LocalizationKeys.Onboarding.InstructorsRetrieved].Value);
        }

        private static IQueryable<Instructor> ApplyRelevanceOrder(IQueryable<Instructor> query)
        {
            return query
                .OrderByDescending(i => i.RatingAverage)
                .ThenByDescending(i => i.Sessions.Count(s => s.Status == SessionStatus.Completed))
                .ThenByDescending(i => i.TotalReviews)
                .ThenBy(i => i.Id);
        }

        private static IQueryable<Instructor> ApplySort(IQueryable<Instructor> query, InstructorSort sort)
        {
            return sort switch
            {
                InstructorSort.PriceLowToHigh => query
                    .OrderBy(i => i.HourlyRate)
                    .ThenByDescending(i => i.RatingAverage)
                    .ThenBy(i => i.Id),
                InstructorSort.PriceHighToLow => query
                    .OrderByDescending(i => i.HourlyRate)
                    .ThenByDescending(i => i.RatingAverage)
                    .ThenBy(i => i.Id),
                InstructorSort.Rating => query
                    .OrderByDescending(i => i.RatingAverage)
                    .ThenByDescending(i => i.TotalReviews)
                    .ThenBy(i => i.Id),
                _ => ApplyRelevanceOrder(query)
            };
        }

        private static InstructorCardDto MapToCard(
            Instructor instructor,
            int completedSessionsCount,
            int totalStudentsCount,
            bool isWishlisted,
            bool hasFreeTrialAvailable,
            IEnumerable<InstructorAvailabilitySlot>? availabilitySlots)
        {
            var certificates = instructor.Certificates
                .Where(certificate => certificate.Type != InstructorCertificateType.IntroVideo)
                .OrderByDescending(certificate => certificate.CreatedAt)
                .Select(certificate => new InstructorCertificateItemDto
                {
                    Id = certificate.Id,
                    FilePath = certificate.FilePath,
                    OriginalFileName = certificate.OriginalFileName,
                    Type = certificate.Type,
                    UploadedAt = certificate.CreatedAt
                })
                .ToArray();

            var introVideo = instructor.Certificates
                .Where(certificate => certificate.Type == InstructorCertificateType.IntroVideo)
                .OrderByDescending(certificate => certificate.CreatedAt)
                .Select(certificate => certificate.FilePath)
                .FirstOrDefault();

            return new InstructorCardDto(
                instructor.Id,
                instructor.UserId,
                instructor.User.FullName,
                instructor.Specialization,
                instructor.Bio,
                instructor.YearsOfExperience,
                instructor.Education,
                instructor.LinkedInUrl,
                Math.Round(instructor.HourlyRate, 2, MidpointRounding.AwayFromZero),
                instructor.User.Country?.CountryEnName,
                introVideo,
                certificates,
                instructor.Application?.ReviewedAt ?? instructor.CreatedAt,
                instructor.IsNativeSpeaker,
                instructor.GetLanguagesList(),
                instructor.RatingAverage,
                instructor.TotalReviews,
                completedSessionsCount,
                instructor.User.ProfilePictureUrl,
                instructor.User.Country?.Code,
                totalStudentsCount,
                isWishlisted,
                session25MinPrice: ResolveSessionPrice(instructor.HourlyRate, 25),
                session50MinPrice: ResolveSessionPrice(instructor.HourlyRate, 50),
                hasFreeTrialAvailable: hasFreeTrialAvailable,
                availabilitySlots: InstructorCardFactory.ResolveAvailabilitySlots(availabilitySlots));
        }

        private static decimal ResolveSessionPrice(decimal hourlyRate, int durationMinutes)
            => Math.Round(hourlyRate * SessionsValidation.ResolveSessionHours(durationMinutes), 2, MidpointRounding.AwayFromZero);
    }
}
