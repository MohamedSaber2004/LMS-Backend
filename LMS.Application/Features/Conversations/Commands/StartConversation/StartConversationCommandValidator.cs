using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Commands.StartConversation
{
    public class StartConversationCommandValidator : AbstractValidator<StartConversationCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public StartConversationCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;

            RuleFor(command => command.CounterpartUserId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Conversations.CounterpartRequired].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            StartConversationCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            if (command.CounterpartUserId == Guid.Empty)
            {
                return;
            }

            var senderUserId = _currentUser.UserId;

            if (senderUserId == command.CounterpartUserId)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[LocalizationKeys.Conversations.SelfConversation].Value);
                return;
            }

            var counterpart = await _context.ApplicationUsers.AsNoTracking()
                .Where(user => user.Id == command.CounterpartUserId)
                .Select(user => new { user.IsActive, user.IsDeleted })
                .FirstOrDefaultAsync(cancellationToken);

            if (counterpart is null || counterpart.IsDeleted)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[LocalizationKeys.Conversations.CounterpartNotFound].Value);
                return;
            }

            var senderIsInstructor = await _context.Instructors.AsNoTracking()
                .AnyAsync(instructor => instructor.UserId == senderUserId, cancellationToken);
            var senderIsLearner = await _context.Learners.AsNoTracking()
                .AnyAsync(learner => learner.UserId == senderUserId, cancellationToken);

            if (!senderIsInstructor && !senderIsLearner)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[LocalizationKeys.Conversations.SenderNotEligible].Value);
                return;
            }

            var counterpartInstructor = await _context.Instructors.AsNoTracking()
                .Where(instructor => instructor.UserId == command.CounterpartUserId)
                .Select(instructor => new { instructor.BannedUntil })
                .FirstOrDefaultAsync(cancellationToken);
            var counterpartIsLearner = await _context.Learners.AsNoTracking()
                .AnyAsync(learner => learner.UserId == command.CounterpartUserId, cancellationToken);

            var now = DateTime.UtcNow;
            var counterpartBannedUntil = counterpartInstructor?.BannedUntil;

            if (counterpartBannedUntil.HasValue
                && counterpartBannedUntil.Value > now
                && senderIsLearner)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[
                        LocalizationKeys.Conversations.CounterpartInstructorBanned,
                        DateTimeHelper.FormatUtc(counterpartBannedUntil.Value)].Value);
                return;
            }

            if (!counterpart.IsActive)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[LocalizationKeys.Conversations.CounterpartNotFound].Value);
                return;
            }

            var counterpartInstructorAvailable = counterpartInstructor is not null
                && (counterpartBannedUntil is null || counterpartBannedUntil <= now);

            var allowed = (senderIsLearner && counterpartInstructorAvailable)
                || (senderIsInstructor && counterpartIsLearner);

            if (!allowed)
            {
                context.AddFailure(
                    nameof(StartConversationCommand.CounterpartUserId),
                    _localizer[LocalizationKeys.Conversations.ChatNotAllowedBetweenRoles].Value);
            }
        }
    }
}
