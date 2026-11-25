using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Banners.Commands.DeleteBanner
{
    public class DeleteBannerCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }

        public DeleteBannerCommand(Guid id)
        {
            Id = id;
        }

        public DeleteBannerCommand()
        {
        }
    }
}
