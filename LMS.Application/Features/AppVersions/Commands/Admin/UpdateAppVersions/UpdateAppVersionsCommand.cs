using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.DTOs;
using MediatR;

namespace LMS.Application.Features.AppVersions.Commands.Admin.UpdateAppVersions
{
    public class AppVersionInput
    {
        public string LatestVersion { get; set; } = string.Empty;

        public string MinimumVersion { get; set; } = string.Empty;
    }

    public class UpdateAppVersionsCommand : IRequest<Result<AppVersionsDto>>
    {
        public AppVersionInput Android { get; set; } = new();

        public AppVersionInput Ios { get; set; } = new();
    }
}
