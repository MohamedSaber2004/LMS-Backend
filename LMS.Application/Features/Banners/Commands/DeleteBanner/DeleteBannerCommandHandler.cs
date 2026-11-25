using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Banners.Commands.DeleteBanner
{
    public class DeleteBannerCommandHandler : IRequestHandler<DeleteBannerCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;

        public DeleteBannerCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = await _context.Banners
                .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

            if (banner == null)
            {
                return Result<bool>.Failure("Banner", "Banner not found", StatusCodes.Status404NotFound);
            }

            // Hard delete: completely delete the record from database
            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Banner permanently deleted successfully");
        }
    }
}
