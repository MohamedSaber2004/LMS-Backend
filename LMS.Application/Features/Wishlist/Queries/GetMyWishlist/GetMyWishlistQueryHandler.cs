using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wishlist.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Wishlist.Queries.GetMyWishlist
{
    public class GetMyWishlistQueryHandler
        : IRequestHandler<GetMyWishlistQuery, Result<IReadOnlyCollection<WishlistInstructorDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyWishlistQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<WishlistInstructorDto>>> Handle(
            GetMyWishlistQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var items = await _context.WishlistItems
                .AsNoTracking()
                .Where(item => item.LearnerId == learnerId)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => new WishlistInstructorDto
                {
                    InstructorId = item.InstructorId,
                    FullName = item.Instructor.User.FullName,
                    ProfilePictureUrl = item.Instructor.User.ProfilePictureUrl,
                    Specialization = item.Instructor.Specialization,
                    HourlyRate = item.Instructor.HourlyRate,
                    RatingAverage = item.Instructor.RatingAverage,
                    TotalReviews = item.Instructor.TotalReviews,
                    AddedAt = item.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<WishlistInstructorDto>>.Success(
                items,
                _localizer[LocalizationKeys.Wishlist.Retrieved].Value);
        }
    }
}
