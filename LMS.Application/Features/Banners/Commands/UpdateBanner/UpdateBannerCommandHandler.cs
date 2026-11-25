using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Mappings;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Banners.Commands.UpdateBanner
{
    public class UpdateBannerCommandHandler : IRequestHandler<UpdateBannerCommand, Result<BannerDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public UpdateBannerCommandHandler(ILmsDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<BannerDto>> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

            if (banner == null)
            {
                return Result<BannerDto>.Failure("Banner", "Banner not found", StatusCodes.Status404NotFound);
            }

            banner.Update(
                request.Title.Trim(),
                request.ImageName.Trim(),
                request.IsActive,
                _currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            return Result<BannerDto>.Success(banner.ToDto(), "Banner updated successfully");
        }
    }
}
