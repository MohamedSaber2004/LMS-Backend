using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using MediatR;

namespace LMS.Application.Features.Banners.Commands.AddBanner
{
    public class AddBannerCommand : IRequest<Result<BannerDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
