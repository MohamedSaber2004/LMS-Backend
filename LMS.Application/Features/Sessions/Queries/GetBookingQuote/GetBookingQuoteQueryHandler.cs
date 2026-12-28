using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Queries.GetBookingQuote
{
    public class GetBookingQuoteQueryHandler
        : IRequestHandler<GetBookingQuoteQuery, Result<BookingQuoteDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly SchedulingOptions _scheduling;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetBookingQuoteQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _scheduling = options.Value;
            _localizer = localizer;
        }

        public async Task<Result<BookingQuoteDto>> Handle(
            GetBookingQuoteQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var instructor = await _context.Instructors
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var startsAtUtc = DateTime.SpecifyKind(request.StartsAtUtc, DateTimeKind.Utc);
            var endsAtUtc = startsAtUtc.AddMinutes(request.DurationMinutes);

            var requiredCredits = SessionsValidation.ResolveSessionCredits(request.DurationMinutes);
            var requiredHours = SessionsValidation.ResolveSessionHours(request.DurationMinutes);

            var isFreeTrial = request.Type == SessionType.OneToOne
                && await SessionsValidation.HasFreeTrialAsync(_context, learnerId, cancellationToken);

            var quote = new BookingQuoteDto
            {
                IsFreeTrial = isFreeTrial,
                RequiredCredits = isFreeTrial ? 0 : requiredCredits,
                RequiredHours = requiredHours,
                EstimatedPrice = 0m,
                BalanceBefore = 0,
                BalanceAfter = 0,
                CanBook = true,
                StartsAtLocal = new DateTimeOffset(startsAtUtc, TimeSpan.Zero),
                EndsAtLocal = new DateTimeOffset(endsAtUtc, TimeSpan.Zero)
            };

            var pick = await SessionsValidation.ResolveRequestedWindowAsync(
                _context,
                request.InstructorId,
                learnerId,
                startsAtUtc,
                request.DurationMinutes,
                _scheduling,
                cancellationToken);

            if (pick.Status != BookingSlotStatus.Bookable)
            {
                quote.CanBook = false;
                quote.BlockingReason = _localizer[LocalizationKeys.Sessions.SlotNotFound].Value;
            }

            if (isFreeTrial)
            {
                return Result<BookingQuoteDto>.Success(quote);
            }

            var package = await _context.LearnerPackages
                .AsNoTracking()
                .Where(lp => lp.LearnerId == learnerId
                    && lp.IsActive
                    && lp.Type == request.Type
                    && lp.RemainingSessions >= requiredCredits)
                .OrderBy(lp => lp.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (package == null)
            {
                quote.CanBook = false;
                quote.BlockingReason ??= _localizer[LocalizationKeys.Sessions.InsufficientPackageHours].Value;
                quote.EstimatedPrice = instructor.HourlyRate * requiredHours;
                return Result<BookingQuoteDto>.Success(quote);
            }

            var effectiveHourlyRate = instructor.HourlyRate;

            if (package.PackageTierId.HasValue)
            {
                var isAssignedToTier = await _context.PackageTierInstructors
                    .AsNoTracking()
                    .AnyAsync(pti => pti.PackageTierId == package.PackageTierId.Value
                        && pti.InstructorId == request.InstructorId, cancellationToken);

                if (!isAssignedToTier)
                {
                    quote.CanBook = false;
                    quote.BlockingReason ??= "The selected instructor is not assigned to your active package.";
                }

                effectiveHourlyRate = package.HourlyRateSnapshot;
            }

            quote.SelectedPackageId = package.Id;
            quote.SelectedPackageName = package.PackageName;
            quote.BalanceBefore = package.RemainingSessions;
            quote.BalanceAfter = Math.Max(0, package.RemainingSessions - requiredCredits);
            quote.EstimatedPrice = effectiveHourlyRate * requiredHours;

            return Result<BookingQuoteDto>.Success(quote);
        }
    }
}
