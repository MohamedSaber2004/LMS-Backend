using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LiveClasses.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LiveClasses.Commands.SendLiveChatMessage
{
    public class SendLiveChatMessageCommandHandler : IRequestHandler<SendLiveChatMessageCommand, Result<LiveChatMessageDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public SendLiveChatMessageCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<LiveChatMessageDto>> Handle(
            SendLiveChatMessageCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message) && string.IsNullOrWhiteSpace(request.FileName))
            {
                throw new BadRequestException("Message or fileName is required.");
            }

            var session = await _context.Sessions
                .Include(s => s.Instructor)
                    .ThenInclude(i => i.User)
                .Include(s => s.Bookings)
                    .ThenInclude(b => b.Learner)
                        .ThenInclude(l => l.User)
                .Include(s => s.LiveRoom)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var currentUserId = _currentUserService.UserId;

            bool isHost = session.Instructor.UserId == currentUserId;
            var learnerBooking = session.Bookings.FirstOrDefault(b =>
                b.Learner.UserId == currentUserId &&
                b.Status == BookingStatus.Confirmed);

            if (!isHost && learnerBooking is null)
            {
                throw new ForbiddenException("You are not authorized to send messages in this live class.");
            }

            if (session.LiveRoom is null)
            {
                throw new BadRequestException("Live room has not been started yet.");
            }

            string senderName = isHost
                ? session.Instructor.User.FullName
                : learnerBooking!.Learner.User.FullName;

            var chatMessage = LiveRoomChatMessage.Create(
                session.LiveRoom.Id,
                currentUserId,
                senderName,
                request.Message?.Trim(),
                request.MediaType,
                request.FileName?.Trim());

            _context.LiveRoomChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new LiveChatMessageDto
            {
                Id = chatMessage.Id,
                SenderId = chatMessage.SenderId,
                SenderName = chatMessage.SenderName,
                Message = chatMessage.Message,
                MediaType = chatMessage.MediaType,
                FileName = chatMessage.FileName,
                SentAtUtc = chatMessage.SentAtUtc
            };

            return Result<LiveChatMessageDto>.Success(dto);
        }
    }
}
