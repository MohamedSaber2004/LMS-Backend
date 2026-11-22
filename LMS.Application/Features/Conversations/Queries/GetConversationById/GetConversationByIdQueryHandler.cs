using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Queries.GetConversationById
{
    public class GetConversationByIdQueryHandler : IRequestHandler<GetConversationByIdQuery, Result<ConversationDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IChatConnectionRegistry _connections;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetConversationByIdQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IChatConnectionRegistry connections,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _connections = connections;
            _localizer = localizer;
        }

        public async Task<Result<ConversationDto>> Handle(
            GetConversationByIdQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == request.ConversationId
                                   && participant.UserId == userId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new NotFoundException(LocalizationKeys.Conversations.NotFound);
            }

            var conversation = await ConversationDtoBuilder.BuildSingleAsync(
                    _context, _connections, userId, request.ConversationId,
                    RequestTimeZoneContext.Current, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Conversations.NotFound);

            return Result<ConversationDto>.Success(
                conversation,
                _localizer[LocalizationKeys.Conversations.Retrieved].Value);
        }
    }
}
