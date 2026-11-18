using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetLearnerRescheduleRequests
{
    public class GetLearnerRescheduleRequestsQueryHandler
        : IRequestHandler<GetLearnerRescheduleRequestsQuery, Result<PagginatedResult<LearnerRescheduleRequestDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerRescheduleRequestsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<LearnerRescheduleRequestDto>>> Handle(
            GetLearnerRescheduleRequestsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var query = _context.RescheduleRequests
                .AsNoTracking()
                .Where(reschedule => reschedule.Session.Bookings.Any(booking =>
                    booking.LearnerId == learnerId
                    && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed)));

            if (request.Status.HasValue)
            {
                query = query.Where(reschedule => reschedule.Status == request.Status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(reschedule => reschedule.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(reschedule => new LearnerRescheduleRequestDto
                {
                    Id = reschedule.Id,
                    SessionId = reschedule.SessionId,
                    SessionTitle = reschedule.Session.Title,
                    InstructorName = reschedule.Session.Instructor.User.FullName,
                    InstructorProfilePictureUrl = reschedule.Session.Instructor.User.ProfilePictureUrl,
                    CurrentStartsAtUtc = reschedule.Session.StartsAtUtc,
                    CurrentEndsAtUtc = reschedule.Session.EndsAtUtc,
                    ProposedStartsAtUtc = reschedule.FromUtc,
                    ProposedEndsAtUtc = reschedule.ToUtc,
                    Status = reschedule.Status,
                    RequestedByType = reschedule.RequestedByType,
                    IsRequestedByMe = reschedule.RequestedByUserId == _currentUserService.UserId,
                    CreatedAt = reschedule.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var paged = new PagginatedResult<LearnerRescheduleRequestDto>(
                items,
                totalCount,
                request.PageNumber,
                request.PageSize);

            return Result<PagginatedResult<LearnerRescheduleRequestDto>>.Success(
                paged,
                _localizer[LocalizationKeys.Sessions.RescheduleRequestsRetrieved].Value);
        }
    }
}
