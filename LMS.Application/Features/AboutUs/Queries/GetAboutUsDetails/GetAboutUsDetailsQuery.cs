using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;

namespace LMS.Application.Features.AboutUs.Queries.GetAboutUsDetails
{
    public class GetAboutUsDetailsQuery : IRequest<Result<AboutUsDetailsDto>>
    {
    }
}
