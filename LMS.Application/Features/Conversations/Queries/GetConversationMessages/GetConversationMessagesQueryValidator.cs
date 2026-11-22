using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Queries.GetConversationMessages
{
    public class GetConversationMessagesQueryValidator : AbstractValidator<GetConversationMessagesQuery>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetConversationMessagesQueryValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;

            RuleFor(query => query.ConversationId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Conversations.ConversationIdRequired].Value);

            RuleFor(query => query.BeforeSeq)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Conversations.BeforeSeqInvalid].Value)
                .When(query => query.BeforeSeq.HasValue);

            RuleFor(query => query)
                .CustomAsync(ValidateMembershipAsync);
        }

        private async Task ValidateMembershipAsync(
            GetConversationMessagesQuery query,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            if (query.ConversationId == Guid.Empty)
            {
                return;
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == query.ConversationId
                                   && participant.UserId == _currentUser.UserId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new NotFoundException(LocalizationKeys.Conversations.NotFound);
            }
        }
    }
}
