using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Mappings;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LMS.Application.Features.Banners.Commands.AddBanner
{
    public class AddBannerCommandHandler : IRequestHandler<AddBannerCommand, Result<BannerDto>>
    {
        private readonly ILmsDbContext _context;

        public AddBannerCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<BannerDto>> Handle(AddBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = Banner.Create(
                request.Title.Trim(),
                request.ImageName.Trim(),
                request.IsActive);

            await _context.Banners.AddAsync(banner, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<BannerDto>.Success(banner.ToDto(), "Banner created successfully", StatusCodes.Status201Created);
        }
    }
}
