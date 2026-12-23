using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Commands.UpsertFooter
{
    public class UpsertLandingPageFooterCommand : IRequest<Result<FooterDto>>
    {
        public string? TwitterUrl { get; set; }
        public string? SnapchatUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? CopyrightText { get; set; }
        public List<FooterHyperLinkDto>? HyperLinks { get; set; }
    }

    public class UpsertLandingPageFooterCommandHandler : IRequestHandler<UpsertLandingPageFooterCommand, Result<FooterDto>>
    {
        private readonly ILmsDbContext _context;

        public UpsertLandingPageFooterCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<FooterDto>> Handle(UpsertLandingPageFooterCommand request, CancellationToken cancellationToken)
        {
            var hyperLinks = request.HyperLinks?
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Title) && !string.IsNullOrWhiteSpace(x.Url))
                .Select(x => new FooterHyperLink { Title = x.Title.Trim(), Url = x.Url.Trim() })
                .ToList();

            var footer = await _context.LandingPageFooters.FirstOrDefaultAsync(x => x.IsActive, cancellationToken);
            if (footer == null)
            {
                footer = new LandingPageFooter
                {
                    TwitterUrl = request.TwitterUrl,
                    SnapchatUrl = request.SnapchatUrl,
                    TikTokUrl = request.TikTokUrl,
                    YouTubeUrl = request.YouTubeUrl,
                    InstagramUrl = request.InstagramUrl,
                    FacebookUrl = request.FacebookUrl,
                    CopyrightText = request.CopyrightText,
                    HyperLinks = hyperLinks ?? new List<FooterHyperLink>()
                };
                _context.LandingPageFooters.Add(footer);
            }
            else
            {
                footer.TwitterUrl = request.TwitterUrl;
                footer.SnapchatUrl = request.SnapchatUrl;
                footer.TikTokUrl = request.TikTokUrl;
                footer.YouTubeUrl = request.YouTubeUrl;
                footer.InstagramUrl = request.InstagramUrl;
                footer.FacebookUrl = request.FacebookUrl;
                footer.CopyrightText = request.CopyrightText;
                if (hyperLinks != null)
                {
                    footer.HyperLinks = hyperLinks;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<FooterDto>.Success(new FooterDto
            {
                Id = footer.Id,
                TwitterUrl = footer.TwitterUrl,
                SnapchatUrl = footer.SnapchatUrl,
                TikTokUrl = footer.TikTokUrl,
                YouTubeUrl = footer.YouTubeUrl,
                InstagramUrl = footer.InstagramUrl,
                FacebookUrl = footer.FacebookUrl,
                CopyrightText = footer.CopyrightText,
                HyperLinks = footer.HyperLinks
                    .Select(x => new FooterHyperLinkDto { Title = x.Title, Url = x.Url })
                    .ToList()
            });
        }
    }
}
