using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using AboutUsEntity = LMS.Domain.Entities.AboutUs;

namespace LMS.Application.Features.AboutUs.Commands.UpsertAboutUs
{
    public class UpsertAboutUsCommandHandler : IRequestHandler<UpsertAboutUsCommand, Result<AboutUsDetailsDto>>
    {
        private readonly ILmsDbContext _context;

        public UpsertAboutUsCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AboutUsDetailsDto>> Handle(
            UpsertAboutUsCommand request,
            CancellationToken cancellationToken)
        {
            var entity = await _context.AboutUs.FirstOrDefaultAsync(cancellationToken);

            if (entity is null)
            {
                entity = AboutUsEntity.Create(
                    request.Title,
                    request.ShortDescription,
                    request.Content,
                    request.Vision,
                    request.Mission,
                    request.ImageUrl,
                    request.MetaTitle,
                    request.MetaDescription,
                    request.MetaKeywords,
                    request.OgImageUrl);

                _context.AboutUs.Add(entity);
            }
            else
            {
                entity.Update(
                    request.Title,
                    request.ShortDescription,
                    request.Content,
                    request.Vision,
                    request.Mission,
                    request.ImageUrl,
                    request.MetaTitle,
                    request.MetaDescription,
                    request.MetaKeywords,
                    request.OgImageUrl);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<AboutUsDetailsDto>.Success(new AboutUsDetailsDto
            {
                Id = entity.Id,
                Title = entity.Title,
                ShortDescription = entity.ShortDescription,
                Content = entity.Content,
                Vision = entity.Vision,
                Mission = entity.Mission,
                ImageUrl = entity.ImageUrl,
                MetaTitle = entity.MetaTitle,
                MetaDescription = entity.MetaDescription,
                MetaKeywords = entity.MetaKeywords,
                OgImageUrl = entity.OgImageUrl
            });
        }
    }
}
