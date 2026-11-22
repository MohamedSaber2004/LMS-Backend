using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Realtime;
using LMS.Application.Common.Security;
using LMS.Application.Features.Conversations.Commands.MarkRead;
using LMS.Application.Features.Conversations.Commands.SendMessage;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Features.Conversations.Queries.GetConversationAccess;
using LMS.Application.Features.Conversations.Queries.GetConversationById;
using LMS.Application.Features.Conversations.Queries.GetConversationMessages;
using LMS.Application.Features.Conversations.Queries.GetMyConversations;
using LMS.Application.Features.Conversations.Queries.GetUnreadCount;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace LMS.Application.Features.Conversations.Hubs
{
    [Authorize]
    public class ConversationsHub : Hub
    {
        private readonly IMediator _mediator;
        private readonly IChatConnectionRegistry _connections;
        private readonly IChatConversationRegistry _conversations;
        private readonly SignalRUserContext _userContext;
        private readonly ICurrentLanguageService _language;
        private readonly ILogger<ConversationsHub> _logger;

        public ConversationsHub(
            IMediator mediator,
            IChatConnectionRegistry connections,
            IChatConversationRegistry conversations,
            SignalRUserContext userContext,
            ICurrentLanguageService language,
            ILogger<ConversationsHub> logger)
        {
            _mediator = mediator;
            _connections = connections;
            _conversations = conversations;
            _userContext = userContext;
            _language = language;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            if (!UserTypeGuard.CanUseChat(Context.User))
            {
                Context.Abort();
                return;
            }

            CaptureUser();

            if (_userContext.UserId == Guid.Empty)
            {
                Context.Abort();
                return;
            }

            _connections.Add(_userContext.UserId, Context.ConnectionId);

            await Groups.AddToGroupAsync(Context.ConnectionId, ChatGroups.User(_userContext.UserId));
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _connections.Remove(Context.ConnectionId);
            _conversations.LeaveAll(Context.ConnectionId);

            await base.OnDisconnectedAsync(exception);
        }

        public Task<ApiResponse<PagginatedResult<ConversationDto>>> GetConversations(
            int pageNumber = PagginatedResult<ConversationDto>.DefaultPageNumber,
            int pageSize = PagginatedResult<ConversationDto>.DefaultPageSize)
        {
            CaptureUser();

            return ExecuteAsync(
                () => _mediator.Send(
                    new GetMyConversationsQuery { PageNumber = pageNumber, PageSize = pageSize },
                    Context.ConnectionAborted),
                ResolveTimeZone());
        }

        public Task<ApiResponse<ConversationDto>> GetConversation(Guid conversationId)
        {
            CaptureUser();

            return ExecuteAsync(
                () => _mediator.Send(
                    new GetConversationByIdQuery { ConversationId = conversationId },
                    Context.ConnectionAborted),
                ResolveTimeZone());
        }

        public Task<ApiResponse<ConversationMessagePageDto>> GetMessages(
            Guid conversationId,
            long? beforeSeq = null,
            int pageSize = 30)
        {
            CaptureUser();

            return ExecuteAsync(
                () => _mediator.Send(
                    new GetConversationMessagesQuery
                    {
                        ConversationId = conversationId,
                        BeforeSeq = beforeSeq,
                        PageSize = pageSize
                    },
                    Context.ConnectionAborted),
                ResolveTimeZone());
        }

        public Task<ApiResponse<UnreadCountDto>> GetUnreadCount()
        {
            CaptureUser();

            return ExecuteAsync(() => _mediator.Send(
                new GetUnreadCountQuery(),
                Context.ConnectionAborted));
        }

        public async Task<ApiResponse<ConversationAccessDto>> JoinConversation(Guid conversationId)
        {
            CaptureUser();

            var result = await ExecuteResultAsync(() => _mediator.Send(
                new GetConversationAccessQuery { ConversationId = conversationId },
                Context.ConnectionAborted));

            if (result.Succeeded && result.Data is not null)
            {
                await Groups.AddToGroupAsync(
                    Context.ConnectionId, ChatGroups.Conversation(conversationId));
                _conversations.Join(conversationId, _userContext.UserId, Context.ConnectionId);
            }

            return result.ToApiResponse();
        }

        public Task<ApiResponse<ConversationMessageDto>> SendMessage(
            Guid conversationId,
            string? body = null,
            MediaKind? mediaKind = null,
            string? attachmentUrl = null,
            string? attachmentName = null)
        {
            CaptureUser();

            return ExecuteAsync(() => _mediator.Send(
                new SendMessageCommand
                {
                    ConversationId = conversationId,
                    Body = body,
                    MediaKind = mediaKind,
                    AttachmentUrl = attachmentUrl,
                    AttachmentName = attachmentName
                },
                Context.ConnectionAborted));
        }

        public Task<ApiResponse<ReadChangedDto>> MarkRead(Guid conversationId, long lastReadSeq)
        {
            CaptureUser();

            return ExecuteAsync(() => _mediator.Send(
                new MarkReadCommand
                {
                    ConversationId = conversationId,
                    LastReadSeq = lastReadSeq
                },
                Context.ConnectionAborted));
        }

        public async Task<ApiResponse> LeaveConversation(Guid conversationId)
        {
            CaptureUser();

            _conversations.Leave(conversationId, Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId, ChatGroups.Conversation(conversationId));

            return ApiResponse.Ok();
        }

        private void CaptureUser() => _userContext.Set(Context.User);

        private TimeZoneInfo? ResolveTimeZone()
            => RequestTimeZoneContext.Resolve(Context.GetHttpContext()?.Request)
               ?? RequestTimeZoneContext.Current;

        private async Task<ApiResponse<T>> ExecuteAsync<T>(
            Func<Task<Result<T>>> action,
            TimeZoneInfo? zone = null)
        {
            var result = await ExecuteResultAsync(action, zone);
            return result.ToApiResponse();
        }

        private async Task<Result<T>> ExecuteResultAsync<T>(
            Func<Task<Result<T>>> action,
            TimeZoneInfo? zone = null)
        {
            var previousZone = RequestTimeZoneContext.Current;
            RequestTimeZoneContext.Current = zone;

            try
            {
                return await action();
            }
            catch (OperationCanceledException)
            {
                return HubResultMapper.Timeout<T>(_language.LanguageCode);
            }
            catch (Exception exception)
            {
                if (exception is not ILocalizedException
                    && exception is not FluentValidation.ValidationException)
                {
                    _logger.LogError(
                        exception,
                        "Chat hub invocation failed for connection {ConnectionId}",
                        Context.ConnectionId);
                }

                return HubResultMapper.ToResult<T>(exception, _language.LanguageCode);
            }
            finally
            {
                RequestTimeZoneContext.Current = previousZone;
            }
        }
    }
}
