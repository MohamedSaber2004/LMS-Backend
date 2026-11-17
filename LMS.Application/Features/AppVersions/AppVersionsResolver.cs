using LMS.Application.Common.Interfaces;
using LMS.Application.Features.AppVersions.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.AppVersions
{
    public static class AppVersionsResolver
    {
        public static async Task<AppVersionsDto> ResolveAsync(
            ILmsDbContext context,
            CancellationToken cancellationToken)
        {
            var settings = await context.AppVersionSettings
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return new AppVersionsDto
            {
                Android = ToDto(settings.FirstOrDefault(setting => setting.Platform == AppPlatform.Android)),
                Ios = ToDto(settings.FirstOrDefault(setting => setting.Platform == AppPlatform.Ios))
            };
        }

        private static AppVersionDto ToDto(AppVersionSetting? setting)
        {
            if (setting is null)
            {
                return new AppVersionDto
                {
                    LatestVersion = AppVersionSetting.DefaultVersion,
                    MinimumVersion = AppVersionSetting.DefaultVersion
                };
            }

            return new AppVersionDto
            {
                LatestVersion = setting.LatestVersion,
                MinimumVersion = setting.MinimumVersion,
                UpdatedAt = setting.UpdatedAt
            };
        }
    }
}
