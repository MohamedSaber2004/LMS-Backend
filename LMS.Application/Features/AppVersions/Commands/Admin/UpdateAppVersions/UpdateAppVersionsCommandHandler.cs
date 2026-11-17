using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.AppVersions.Commands.Admin.UpdateAppVersions
{
    public class UpdateAppVersionsCommandHandler
        : IRequestHandler<UpdateAppVersionsCommand, Result<AppVersionsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateAppVersionsCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<AppVersionsDto>> Handle(
            UpdateAppVersionsCommand request,
            CancellationToken cancellationToken)
        {
            var existing = await _context.AppVersionSettings
                .ToListAsync(cancellationToken);

            await UpsertAsync(
                existing, AppPlatform.Android, request.Android, cancellationToken);
            await UpsertAsync(
                existing, AppPlatform.Ios, request.Ios, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            var versions = await AppVersionsResolver.ResolveAsync(_context, cancellationToken);

            return Result<AppVersionsDto>.Success(
                versions,
                _localizer[LocalizationKeys.AppVersions.UpdatedSuccess].Value);
        }

        private async Task UpsertAsync(
            IReadOnlyCollection<AppVersionSetting> existing,
            AppPlatform platform,
            AppVersionInput input,
            CancellationToken cancellationToken)
        {
            var setting = existing.FirstOrDefault(item => item.Platform == platform);

            if (setting is null)
            {
                await _context.AppVersionSettings.AddAsync(
                    AppVersionSetting.Create(
                        platform,
                        input.LatestVersion.Trim(),
                        input.MinimumVersion.Trim()),
                    cancellationToken);

                return;
            }

            setting.Update(input.LatestVersion.Trim(), input.MinimumVersion.Trim());
        }
    }
}
