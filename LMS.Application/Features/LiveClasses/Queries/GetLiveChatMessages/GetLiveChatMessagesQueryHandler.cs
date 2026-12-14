using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LiveClasses.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LiveClasses.Queries.GetLiveChatMessages
{
    public class GetLiveChatMessagesQueryHandler : IRequestHandler<GetLiveChatMessagesQuery, Result<List<LiveChatMessageDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetLiveChatMessagesQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<LiveChatMessageDto>>> Handle(
            GetLiveChatMessagesQuery request,
            CancellationToken cancellationToken)
        {
            var session = await _context.Sessions
                .Include(s => s.Instructor)
                .Include(s => s.Bookings)
                    .ThenInclude(b => b.Learner)
                .Include(s => s.LiveRoom)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var currentUserId = _currentUserService.UserId;
            bool isHost = session.Instructor.UserId == currentUserId;
            bool isLearner = session.Bookings.Any(b =>
                b.Learner.UserId == currentUserId &&
                b.Status == BookingStatus.Confirmed);

            if (!isHost && !isLearner)
            {
                throw new ForbiddenException("You are not authorized to access this live class chat.");
            }

            if (session.LiveRoom is null)
            {
                return Result<List<LiveChatMessageDto>>.Success(new List<LiveChatMessageDto>());
            }

            var messages = await _context.LiveRoomChatMessages
                .AsNoTracking()
                .Where(m => m.LiveRoomId == session.LiveRoom.Id)
                .OrderBy(m => m.SentAtUtc)
                .Select(m => new LiveChatMessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.SenderName,
                    Message = m.Message,
                    MediaType = m.MediaType,
                    FileName = m.FileName,
                    SentAtUtc = m.SentAtUtc
                })
                .ToListAsync(cancellationToken);

            return Result<List<LiveChatMessageDto>>.Success(messages);
        }
    }
}
