using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using MediatR;

namespace LMS.Application.Features.LandingPage.Queries.GetLandingPage
{
    public class GetLandingPageQuery : IRequest<Result<LandingPageDto>>
    {
    }
}
