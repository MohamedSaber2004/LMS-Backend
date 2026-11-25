using LMS.Application.Features.Banners.DTOs;
using LMS.Domain.Entities;

namespace LMS.Application.Features.Banners.Mappings
{
    public static class BannerMappingExtensions
    {
        public static BannerDto ToDto(this Banner banner)
        {
            return new BannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                ImageName = banner.ImageName,
                IsActive = banner.IsActive,
                CreatedAt = banner.CreatedAt,
                UpdatedAt = banner.UpdatedAt
            };
        }
    }
}
