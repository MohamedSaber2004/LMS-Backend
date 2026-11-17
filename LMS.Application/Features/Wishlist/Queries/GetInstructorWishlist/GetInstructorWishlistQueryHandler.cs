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

namespace LMS.Application.Features.Wishlist.Queries.GetInstructorWishlist
{
    public class GetInstructorWishlistQueryHandler
        : IRequestHandler<GetInstructorWishlistQuery, Result<IReadOnlyCollection<WishlistLearnerDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorWishlistQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<WishlistLearnerDto>>> Handle(
            GetInstructorWishlistQuery request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.Forbidden, _currentUserService.UserId);

            var items = await _context.WishlistItems
                .AsNoTracking()
                .Where(item => item.InstructorId == instructorId)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => new WishlistLearnerDto
                {
                    LearnerId = item.LearnerId,
                    FullName = item.Learner.User.FullName,
                    ProfilePictureUrl = item.Learner.User.ProfilePictureUrl,
                    AddedAt = item.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<WishlistLearnerDto>>.Success(
                items,
                _localizer[LocalizationKeys.Wishlist.Retrieved].Value);
        }
    }
}
