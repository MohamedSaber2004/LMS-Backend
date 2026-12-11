using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.AboutUs.Queries.GetAboutUsSummary
{
    public class GetAboutUsSummaryQueryHandler : IRequestHandler<GetAboutUsSummaryQuery, Result<AboutUsSummaryDto>>
    {
        private readonly ILmsDbContext _context;

        public GetAboutUsSummaryQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AboutUsSummaryDto>> Handle(
            GetAboutUsSummaryQuery request,
            CancellationToken cancellationToken)
        {
            var summary = await _context.AboutUs
                .AsNoTracking()
                .Select(a => new AboutUsSummaryDto
                {
                    Title = a.Title,
                    ShortDescription = a.ShortDescription,
                    ImageUrl = a.ImageUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (summary is null)
            {
                return Result<AboutUsSummaryDto>.Failure("About Us content not found.", 404);
            }

            return Result<AboutUsSummaryDto>.Success(summary);
        }
    }
}
