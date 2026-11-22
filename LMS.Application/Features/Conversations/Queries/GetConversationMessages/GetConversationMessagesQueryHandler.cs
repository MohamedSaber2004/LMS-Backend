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

namespace LMS.Application.Features.Conversations.Queries.GetConversationMessages
{
    public class GetConversationMessagesQueryHandler
        : IRequestHandler<GetConversationMessagesQuery, Result<ConversationMessagePageDto>>
    {
        private const int DefaultPageNumber = 1;
        private const int DefaultPageSize = 30;
        private const int MaxPageSize = 50;

        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetConversationMessagesQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
        }

        public async Task<Result<ConversationMessagePageDto>> Handle(
            GetConversationMessagesQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var pageNumber = request.PageNumber < 1 ? DefaultPageNumber : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? DefaultPageSize
                : Math.Min(request.PageSize, MaxPageSize);

            var rows = await _context.ConversationMessages.AsNoTracking()
                .Where(message => message.ConversationId == request.ConversationId)
                .OrderByDescending(message => message.CreatedAt)
                .ThenByDescending(message => message.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize + 1)
                .ToListAsync(cancellationToken);

            var hasMore = rows.Count > pageSize;
            var pageRows = rows.Take(pageSize).ToList();

            var items = pageRows
                .OrderBy(message => message.CreatedAt)
                .ThenBy(message => message.Id)
                .Select(message => ConversationDtoBuilder.MapMessage(
                    message, RequestTimeZoneContext.Current))
                .ToList();

            var page = new ConversationMessagePageDto
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                HasMore = hasMore
            };

            return Result<ConversationMessagePageDto>.Success(
                page,
                _localizer[LocalizationKeys.Conversations.MessagesRetrieved].Value);
        }
    }
}
