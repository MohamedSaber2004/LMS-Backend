using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using MediatR;

namespace LMS.Application.Features.AboutUs.Queries.GetAboutUsSummary
{
    public class GetAboutUsSummaryQuery : IRequest<Result<AboutUsSummaryDto>>
    {
    }
}
