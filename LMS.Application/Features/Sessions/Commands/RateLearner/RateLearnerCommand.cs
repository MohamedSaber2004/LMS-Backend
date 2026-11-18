using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Commands.RateLearner
{
    public class RateLearnerCommand : IRequest<Result<string>>
    {
        public Guid SessionId { get; set; }

        /// <summary>
        /// Required for group sessions; for one-to-one sessions the single attendee is used.
        /// </summary>
        public Guid? LearnerId { get; set; }

        public int Rating { get; set; } // 1 to 5
        public string? Comment { get; set; }
    }

    public class RateLearnerCommandValidator : AbstractValidator<RateLearnerCommand>
    {
        public RateLearnerCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Reviews.SessionIdRequired].Value);

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage(localizer[LocalizationKeys.Reviews.RatingRangeInvalid].Value);

            RuleFor(x => x.Comment)
                .MaximumLength(1000)
                .WithMessage(localizer[LocalizationKeys.Reviews.CommentTooLong].Value);
        }
    }

    public class RateLearnerCommandHandler : IRequestHandler<RateLearnerCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public RateLearnerCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            RateLearnerCommand request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);

            var session = await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId && s.InstructorId == instructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            if (session.Status != SessionStatus.Completed)
            {
                throw new BadRequestException(LocalizationKeys.Reviews.CannotRateLearnerIncomplete);
            }

            var attendeeIds = session.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Declined)
                .Select(b => b.LearnerId)
                .Distinct()
                .ToList();

            var learnerId = request.LearnerId.GetValueOrDefault();
            if (learnerId != Guid.Empty)
            {
                if (!attendeeIds.Contains(learnerId))
                {
                    throw new BadRequestException(LocalizationKeys.Reviews.LearnerNotInSession);
                }
            }
            else
            {
                if (session.Type != SessionType.OneToOne)
                {
                    throw new BadRequestException(LocalizationKeys.Reviews.LearnerIdRequired);
                }

                learnerId = attendeeIds.FirstOrDefault();
                if (learnerId == Guid.Empty)
                {
                    throw new BadRequestException(LocalizationKeys.Reviews.LearnerNotInSession);
                }
            }

            var alreadyRated = await _context.Set<LearnerReview>()
                .AnyAsync(r => r.SessionId == session.Id && r.LearnerId == learnerId, cancellationToken);

            if (alreadyRated)
            {
                throw new BadRequestException(LocalizationKeys.Reviews.LearnerAlreadyRated);
            }

            var review = LearnerReview.Create(
                session.Id,
                learnerId,
                instructorId,
                request.Rating,
                request.Comment);

            await _context.Set<LearnerReview>().AddAsync(review, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.Reviews.LearnerRatingSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
