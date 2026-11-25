using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Banners.Commands.ToggleBannerStatus
{
    public class ToggleBannerStatusCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }

        public ToggleBannerStatusCommand(Guid id)
        {
            Id = id;
        }

        public ToggleBannerStatusCommand()
        {
        }
    }
}
