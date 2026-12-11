using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.AboutUs.Queries.GetAboutUsDetails
{
    public class GetAboutUsDetailsQueryHandler : IRequestHandler<GetAboutUsDetailsQuery, Result<AboutUsDetailsDto>>
    {
        private readonly ILmsDbContext _context;

        public GetAboutUsDetailsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AboutUsDetailsDto>> Handle(
            GetAboutUsDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var details = await _context.AboutUs
                .AsNoTracking()
                .Select(a => new AboutUsDetailsDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    ShortDescription = a.ShortDescription,
                    Content = a.Content,
                    Vision = a.Vision,
                    Mission = a.Mission,
                    ImageUrl = a.ImageUrl,
                    MetaTitle = a.MetaTitle,
                    MetaDescription = a.MetaDescription,
                    MetaKeywords = a.MetaKeywords,
                    OgImageUrl = a.OgImageUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (details is null)
            {
                return Result<AboutUsDetailsDto>.Failure("About Us content not found.", 404);
            }

            return Result<AboutUsDetailsDto>.Success(details);
        }
    }
}
