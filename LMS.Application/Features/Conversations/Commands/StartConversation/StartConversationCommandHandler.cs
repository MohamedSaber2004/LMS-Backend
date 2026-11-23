using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace LMS.Application.Features.Conversations.Commands.StartConversation
{
    public class StartConversationCommandHandler : IRequestHandler<StartConversationCommand, Result<ConversationDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IChatConnectionRegistry _connections;
        private readonly IChatRealtimeNotifier _notifier;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ILogger<StartConversationCommandHandler> _logger;

        public StartConversationCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IChatConnectionRegistry connections,
            IChatRealtimeNotifier notifier,
            IStringLocalizer<Messages> localizer,
            ILogger<StartConversationCommandHandler> logger)
        {
            _context = context;
            _currentUser = currentUser;
            _connections = connections;
            _notifier = notifier;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<Result<ConversationDto>> Handle(
            StartConversationCommand request,
            CancellationToken cancellationToken)
        {
            var senderUserId = _currentUser.UserId;
            if (senderUserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var directKey = Conversation.BuildDirectKey(senderUserId, request.CounterpartUserId);

            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(item => item.DirectKey == directKey, cancellationToken);

            var started = false;

            if (conversation is null)
            {
                conversation = await _context.Conversations
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(item => item.DirectKey == directKey, cancellationToken);
            }

            if (conversation is null)
            {
                conversation = Conversation.CreateDirect(senderUserId, request.CounterpartUserId);

                await _context.Conversations.AddAsync(conversation, cancellationToken);
                await _context.ConversationParticipants.AddRangeAsync(
                    new[]
                    {
                        ConversationParticipant.Create(conversation.Id, senderUserId),
                        ConversationParticipant.Create(conversation.Id, request.CounterpartUserId)
                    },
                    cancellationToken);

                started = true;
            }
            else
            {
                if (conversation.IsDeleted)
                {
                    conversation.Active();
                    started = true;
                }

                var participants = await _context.ConversationParticipants
                    .IgnoreQueryFilters()
                    .Where(participant => participant.ConversationId == conversation.Id)
                    .ToListAsync(cancellationToken);

                foreach (var requiredUserId in new[] { senderUserId, request.CounterpartUserId })
                {
                    var participant = participants.FirstOrDefault(item => item.UserId == requiredUserId);

                    if (participant is null)
                    {
                        await _context.ConversationParticipants.AddAsync(
                            ConversationParticipant.Create(conversation.Id, requiredUserId),
                            cancellationToken);
                    }
                    else if (participant.IsDeleted)
                    {
                        participant.Active();
                    }
                }
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                var existing = await _context.Conversations.AsNoTracking()
                    .FirstOrDefaultAsync(item => item.DirectKey == directKey, cancellationToken);

                if (existing is null)
                {
                    throw;
                }

                conversation = existing;
                started = false;
            }

            var conversationDto = await ConversationDtoBuilder.BuildSingleAsync(
                    _context, _connections, senderUserId, conversation.Id,
                    RequestTimeZoneContext.Current, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Conversations.NotFound);

            if (started)
            {
                foreach (var participantUserId in new[] { senderUserId, request.CounterpartUserId }.Distinct())
                {
                    var participantDto = participantUserId == senderUserId
                        ? conversationDto
                        : await ConversationDtoBuilder.BuildSingleAsync(
                            _context, _connections, participantUserId, conversation.Id,
                            RequestTimeZoneContext.Current, CancellationToken.None);

                    if (participantDto is null)
                    {
                        _logger.LogWarning(
                            "Failed to build conversation start payload {ConversationId} for user {UserId}",
                            conversation.Id,
                            participantUserId);
                        continue;
                    }

                    try
                    {
                        await _notifier.ConversationStartedAsync(
                            participantUserId, participantDto, CancellationToken.None);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogWarning(
                            exception,
                            "Failed to notify conversation start {ConversationId} to user {UserId}",
                            participantDto.Id,
                            participantUserId);
                    }
                }
            }

            return Result<ConversationDto>.Success(
                conversationDto,
                _localizer[LocalizationKeys.Conversations.StartedSuccess].Value);
        }
    }
}
