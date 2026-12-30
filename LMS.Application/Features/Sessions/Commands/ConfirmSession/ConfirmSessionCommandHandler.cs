using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Sessions.Commands.ConfirmSession
{
    public class ConfirmSessionCommandHandler : IRequestHandler<ConfirmSessionCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ConfirmSessionCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            ConfirmSessionCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var session = await _context.Sessions
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var hasConfirmedBooking = session.Bookings.Any(
                b => b.LearnerId == learnerId && b.Status == BookingStatus.Confirmed);
            if (!hasConfirmedBooking)
            {
                throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);
            }

            if (session.Status != SessionStatus.Completed)
            {
                throw new BadRequestException("Only completed sessions can be confirmed.");
            }

            if (session.ConfirmationStatus != SessionConfirmationStatus.Pending)
            {
                throw new BadRequestException("Session confirmation is not pending.");
            }

            session.ConfirmByLearner(_currentUserService.UserId);

            var wallet = await _context.TeacherWallets
                .Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.InstructorId == session.InstructorId, cancellationToken);

            wallet?.ReleaseSessionEarnings(session.Id);

            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Session confirmed successfully.", "Session confirmed successfully.");
        }
    }
}
