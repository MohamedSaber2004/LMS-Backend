using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Commands.UpsertHero
{
    public class UpsertLandingPageHeroCommand : IRequest<Result<HeroDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class UpsertLandingPageHeroCommandHandler : IRequestHandler<UpsertLandingPageHeroCommand, Result<HeroDto>>
    {
        private readonly ILmsDbContext _context;

        public UpsertLandingPageHeroCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<HeroDto>> Handle(UpsertLandingPageHeroCommand request, CancellationToken cancellationToken)
        {
            var hero = await _context.LandingPageHeroes.FirstOrDefaultAsync(x => x.IsActive, cancellationToken);
            if (hero == null)
            {
                hero = new LandingPageHero
                {
                    Title = request.Title,
                    Description = request.Description,
                    ImageUrl = request.ImageUrl
                };
                _context.LandingPageHeroes.Add(hero);
            }
            else
            {
                hero.Title = request.Title;
                hero.Description = request.Description;
                hero.ImageUrl = request.ImageUrl;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<HeroDto>.Success(new HeroDto
            {
                Id = hero.Id,
                Title = hero.Title,
                Description = hero.Description,
                ImageUrl = hero.ImageUrl
            });
        }
    }
}
