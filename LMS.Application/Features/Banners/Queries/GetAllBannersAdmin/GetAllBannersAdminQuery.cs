using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using MediatR;

namespace LMS.Application.Features.Banners.Queries.GetAllBannersAdmin
{
    public class GetAllBannersAdminQuery : IRequest<Result<IReadOnlyCollection<BannerDto>>>
    {
        public bool? IsActive { get; set; }

        public GetAllBannersAdminQuery(bool? isActive = null)
        {
            IsActive = isActive;
        }

        public GetAllBannersAdminQuery()
        {
        }
    }
}
