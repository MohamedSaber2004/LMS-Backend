using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;

namespace LMS.Application.Features.AboutUs.Commands.UpsertAboutUs
{
    public class UpsertAboutUsCommand : IRequest<Result<AboutUsDetailsDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Vision { get; set; }
        public string? Mission { get; set; }
        public string? ImageUrl { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public List<string>? MetaKeywords { get; set; }
        public string? OgImageUrl { get; set; }
    }
}
