using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Packages.Commands.DisableAutoRenew
{
    public class DisableAutoRenewCommand : IRequest<Result<PackageAutoRenewStatusDto>>
    {
        public Guid PackageId { get; set; }
    }

    public class DisableAutoRenewCommandHandler : IRequestHandler<DisableAutoRenewCommand, Result<PackageAutoRenewStatusDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public DisableAutoRenewCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PackageAutoRenewStatusDto>> Handle(
            DisableAutoRenewCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var package = await _context.LearnerPackages
                .FirstOrDefaultAsync(lp => lp.Id == request.PackageId && lp.LearnerId == learnerId, cancellationToken)
                ?? throw new NotFoundException($"Package '{request.PackageId}' was not found.");

            package.DisableAutoRenew();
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

            return Result<PackageAutoRenewStatusDto>.Success(dto, "Auto-renew disabled successfully.");
        }
    }
}
