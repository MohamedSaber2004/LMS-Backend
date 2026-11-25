using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using MediatR;

namespace LMS.Application.Features.Banners.Queries.GetActiveBanners
{
    public class GetActiveBannersQuery : IRequest<Result<IReadOnlyCollection<BannerDto>>>
    {
    }
}
