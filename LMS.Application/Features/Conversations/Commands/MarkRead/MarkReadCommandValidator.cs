using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Commands.MarkRead
{
    public class MarkReadCommandValidator : AbstractValidator<MarkReadCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public MarkReadCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;

            RuleFor(command => command.ConversationId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Conversations.ConversationIdRequired].Value);

            RuleFor(command => command.LastReadSeq)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Conversations.LastReadSeqInvalid].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateMembershipAsync);
        }

        private async Task ValidateMembershipAsync(
            MarkReadCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            if (command.ConversationId == Guid.Empty)
            {
                return;
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == command.ConversationId
                                   && participant.UserId == _currentUser.UserId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }
        }
    }
}
