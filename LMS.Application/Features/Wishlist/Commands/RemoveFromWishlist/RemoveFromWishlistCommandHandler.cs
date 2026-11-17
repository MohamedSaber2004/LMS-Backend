using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Wishlist.Commands.RemoveFromWishlist
{
    public class RemoveFromWishlistCommandHandler
        : IRequestHandler<RemoveFromWishlistCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public RemoveFromWishlistCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            RemoveFromWishlistCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var item = await _context.WishlistItems
                .FirstOrDefaultAsync(
                    wishlist => wishlist.LearnerId == learnerId
                        && wishlist.InstructorId == request.InstructorId,
                    cancellationToken)
                ?? throw new NotFoundException(
                    LocalizationKeys.Wishlist.NotInWishlist, _localizer[LocalizationKeys.Wishlist.NotInWishlist].Value);

            item.MarkAsDeleted(_currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.Wishlist.RemovedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
