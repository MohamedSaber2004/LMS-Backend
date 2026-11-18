using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Sessions;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorDetailsForLearner
{
    public class GetInstructorDetailsForLearnerQuery : IRequest<Result<InstructorCardDto>>
    {
        public Guid InstructorId { get; set; }
    }

    public class GetInstructorDetailsForLearnerQueryHandler : IRequestHandler<GetInstructorDetailsForLearnerQuery, Result<InstructorCardDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ICurrentUserService _currentUserService;

        public GetInstructorDetailsForLearnerQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _localizer = localizer;
            _currentUserService = currentUserService;
        }

        public async Task<Result<InstructorCardDto>> Handle(
            GetInstructorDetailsForLearnerQuery request,
            CancellationToken cancellationToken)
        {
            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(i => i.Application)
                .Include(i => i.User)
                    .ThenInclude(u => u.Country)
                .Include(i => i.Certificates)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId
                    && i.Application != null
                    && i.Application.Status == InstructorApplicationStatus.Approved
                    && i.User.IsActive
                    && !i.User.IsDeleted,
                    cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var completedSessionsDb = await _context.Sessions
                .AsNoTracking()
                .CountAsync(s => s.InstructorId == instructor.Id && s.Status == SessionStatus.Completed, cancellationToken);

            var totalStudents = await _context.SessionBookings
                .AsNoTracking()
                .Where(b => b.Session.InstructorId == instructor.Id && b.Session.Status == SessionStatus.Completed)
                .Select(b => b.LearnerId)
                .Distinct()
                .CountAsync(cancellationToken);

            var availabilitySlots = await _context.InstructorAvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.InstructorId == instructor.Id)
                .ToListAsync(cancellationToken);

            var isWishlisted = false;
            var hasFreeTrialAvailable = false;
            if (_currentUserService.UserId != Guid.Empty)
            {
                var learnerId = await _context.Learners
                    .AsNoTracking()
                    .Where(l => l.UserId == _currentUserService.UserId)
                    .Select(l => (Guid?)l.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (learnerId.HasValue)
                {
                    isWishlisted = await _context.Set<WishlistItem>()
                        .AsNoTracking()
                        .AnyAsync(w => w.LearnerId == learnerId.Value && w.InstructorId == instructor.Id, cancellationToken);

                    hasFreeTrialAvailable = await SessionsValidation.HasFreeTrialAsync(
                        _context, learnerId.Value, cancellationToken);
                }
            }

            var dto = InstructorCardFactory.Build(
                instructor,
                completedSessionsDb,
                totalStudents,
                isWishlisted,
                hasFreeTrialAvailable,
                availabilitySlots);

            return Result<InstructorCardDto>.Success(
                dto,
                _localizer[LocalizationKeys.Onboarding.InstructorDetailsRetrieved].Value);
        }
    }
}

