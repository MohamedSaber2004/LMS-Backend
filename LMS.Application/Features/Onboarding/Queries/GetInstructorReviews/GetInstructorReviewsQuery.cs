using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorReviews
{
    public class GetInstructorReviewsQuery : IRequest<Result<PagginatedResult<InstructorReviewDto>>>
    {
        public Guid InstructorId { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<InstructorReviewDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<InstructorReviewDto>.DefaultPageSize;
    }

    public class GetInstructorReviewsQueryHandler
        : IRequestHandler<GetInstructorReviewsQuery, Result<PagginatedResult<InstructorReviewDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorReviewsQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<InstructorReviewDto>>> Handle(
            GetInstructorReviewsQuery request,
            CancellationToken cancellationToken)
        {
            var instructorExists = await _context.Instructors
                .AsNoTracking()
                .AnyAsync(instructor => instructor.Id == request.InstructorId
                    && instructor.Application != null
                    && instructor.Application.Status == InstructorApplicationStatus.Approved
                    && instructor.User.IsActive
                    && !instructor.User.IsDeleted,
                    cancellationToken);

            if (!instructorExists)
            {
                throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);
            }

            var query = _context.Set<SessionReview>()
                .AsNoTracking()
                .Where(review => review.InstructorId == request.InstructorId);

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<InstructorReviewDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<InstructorReviewDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<InstructorReviewDto>.MaxPageSize);

            var rows = await query
                .OrderByDescending(review => review.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(review => new
                {
                    review.Rating,
                    review.Comment,
                    review.CreatedAt,
                    review.Learner.User.FullName,
                    LearnerCountryCode = review.Learner.User.Country != null
                        ? review.Learner.User.Country.Code
                        : null
                })
                .ToListAsync(cancellationToken);

            var items = rows
                .Select(row => new InstructorReviewDto
                {
                    Rating = row.Rating,
                    Comment = row.Comment,
                    CreatedAt = row.CreatedAt,
                    LearnerFirstName = ResolveFirstName(row.FullName),
                    LearnerCountryCode = row.LearnerCountryCode
                })
                .ToArray();

            var result = PagginatedResult<InstructorReviewDto>.Create(items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<InstructorReviewDto>>.Success(
                result,
                _localizer[LocalizationKeys.Onboarding.InstructorReviewsRetrieved].Value);
        }

        private static string ResolveFirstName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return string.Empty;
            }

            var trimmed = fullName.Trim();
            var spaceIndex = trimmed.IndexOf(' ');

            return spaceIndex < 0 ? trimmed : trimmed[..spaceIndex];
        }
    }
}
