using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Banners.Commands.ToggleBannerStatus
{
    public class ToggleBannerStatusCommandHandler : IRequestHandler<ToggleBannerStatusCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ToggleBannerStatusCommandHandler(ILmsDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<bool>> Handle(ToggleBannerStatusCommand request, CancellationToken cancellationToken)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

            if (banner == null)
            {
                return Result<bool>.Failure("Banner", "Banner not found", StatusCodes.Status404NotFound);
            }

            banner.ToggleStatus(_currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(banner.IsActive, $"Banner status updated to {(banner.IsActive ? "active" : "inactive")}");
        }
    }
}
