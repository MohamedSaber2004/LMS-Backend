using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.AppVersions.Queries.GetAppVersions
{
    public class GetAppVersionsQueryHandler
        : IRequestHandler<GetAppVersionsQuery, Result<AppVersionsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetAppVersionsQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<AppVersionsDto>> Handle(
            GetAppVersionsQuery request,
            CancellationToken cancellationToken)
        {
            var versions = await AppVersionsResolver.ResolveAsync(_context, cancellationToken);

            return Result<AppVersionsDto>.Success(
                versions,
                _localizer[LocalizationKeys.AppVersions.Retrieved].Value);
        }
    }
}
