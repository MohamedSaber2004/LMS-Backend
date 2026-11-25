using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using MediatR;
using System.Text.Json.Serialization;

namespace LMS.Application.Features.Banners.Commands.UpdateBanner
{
    public class UpdateBannerCommand : IRequest<Result<BannerDto>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
