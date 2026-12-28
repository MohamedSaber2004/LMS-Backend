using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Packages.Commands.EnableAutoRenew
{
    public class EnableAutoRenewCommand : IRequest<Result<PackageAutoRenewStatusDto>>
    {
        public Guid PackageId { get; set; }
    }

    public class EnableAutoRenewCommandHandler : IRequestHandler<EnableAutoRenewCommand, Result<PackageAutoRenewStatusDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public EnableAutoRenewCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PackageAutoRenewStatusDto>> Handle(
            EnableAutoRenewCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var package = await _context.LearnerPackages
                .FirstOrDefaultAsync(lp => lp.Id == request.PackageId && lp.LearnerId == learnerId, cancellationToken)
                ?? throw new NotFoundException($"Package '{request.PackageId}' was not found.");

            var nowUtc = DateTime.UtcNow;
            if (package.IsExpired || package.ExpiresAtUtc <= nowUtc)
            {
                return Result<PackageAutoRenewStatusDto>.Failure("Cannot enable auto-renew for an expired package.", 400);
            }

            var renewalAmount = package.TotalPrice;
            if (package.PackageTierId.HasValue)
            {
                var tierPrice = await _context.PackageTiers
                    .AsNoTracking()
                    .Where(t => t.Id == package.PackageTierId.Value)
                    .Select(t => (decimal?)t.TotalPrice)
                    .FirstOrDefaultAsync(cancellationToken);

                if (tierPrice.HasValue)
                {
                    renewalAmount = tierPrice.Value;
                }
            }

            package.EnableAutoRenew(renewalAmount);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new PackageAutoRenewStatusDto
            {
                PackageId = package.Id,
                AutoRenewEnabled = package.AutoRenewEnabled,
                NextRenewalAtUtc = package.NextRenewalAtUtc,
                NextRenewalAmountSnapshot = package.NextRenewalAmountSnapshot,
                AutoRenewCancelledAtUtc = package.AutoRenewCancelledAtUtc,
                ExpiresAtUtc = package.ExpiresAtUtc
            };

            return Result<PackageAutoRenewStatusDto>.Success(dto, "Auto-renew enabled successfully.");
        }
    }
}
