using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Wishlist.Commands.AddToWishlist
{
    public class AddToWishlistCommandValidator : AbstractValidator<AddToWishlistCommand>
    {
        public AddToWishlistCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Wishlist.InstructorNotFound].Value)
                .CustomAsync(async (instructorId, validationContext, cancellationToken) =>
                {
                    var instructorExists = await context.Instructors
                        .AnyAsync(instructor => instructor.Id == instructorId, cancellationToken);

                    if (!instructorExists)
                    {
                        validationContext.AddFailure(
                            localizer[LocalizationKeys.Wishlist.InstructorNotFound].Value);
                    }
                });

            RuleFor(command => command)
                .CustomAsync(async (command, validationContext, cancellationToken) =>
                {
                    var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                        context, currentUserService.UserId, cancellationToken);

                    if (learnerId is null)
                    {
                        throw new ForbiddenException(
                            LocalizationKeys.ExceptionMessages.LearnerProfileMissing, currentUserService.UserId);
                    }

                    var alreadyAdded = await context.WishlistItems
                        .AnyAsync(item => item.LearnerId == learnerId.Value
                            && item.InstructorId == command.InstructorId, cancellationToken);

                    if (alreadyAdded)
                    {
                        validationContext.AddFailure(
                            localizer[LocalizationKeys.Wishlist.AlreadyExists].Value);
                    }
                });
        }
    }
}
