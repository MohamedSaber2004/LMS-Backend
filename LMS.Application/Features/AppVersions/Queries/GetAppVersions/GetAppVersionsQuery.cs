using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.DTOs;
using MediatR;

namespace LMS.Application.Features.AppVersions.Queries.GetAppVersions
{
    public class GetAppVersionsQuery : IRequest<Result<AppVersionsDto>>
    {
    }
}
