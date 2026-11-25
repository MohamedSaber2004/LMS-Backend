using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevices
{
    public class GetLearnerDevicesQueryHandler
        : IRequestHandler<GetLearnerDevicesQuery, Result<LearnerDevicesOverviewDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerDevicesQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<LearnerDevicesOverviewDto>> Handle(
            GetLearnerDevicesQuery request,
            CancellationToken cancellationToken)
        {
            var learner = await _context.Learners
                .AsNoTracking()
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == request.LearnerId, cancellationToken);

            if (learner is null)
            {
                throw new NotFoundException(LocalizationKeys.LearnerDevices.LearnerNotFound);
            }

            var nowUtc = DateTime.UtcNow;
            var policy = await LearnerDevicePolicyResolver.ResolveAsync(_context, cancellationToken);
            var cutoff = nowUtc.AddDays(-policy.InactivityDays);

            var devices = await _context.LearnerDevices
                .AsNoTracking()
                .Where(device => device.LearnerId == request.LearnerId)
                .OrderByDescending(device => device.LastSeenAt)
                .Select(device => new LearnerDeviceDto
                {
                    Id = device.Id,
                    LearnerId = device.LearnerId,
                    LearnerEmail = device.Learner.User.Email ?? string.Empty,
                    LearnerFullName = device.Learner.User.FullName ?? string.Empty,
                    DeviceKey = device.DeviceKey,
                    DeviceName = device.DeviceName,
                    DeviceType = device.DeviceType ?? (device.IsMobile ? "Mobile" : "Web"),
                    IsMobile = device.IsMobile,
                    FirstSeenAt = device.FirstSeenAt,
                    LastSeenAt = device.LastSeenAt,
                    IsActiveNow = device.LastSeenAt >= cutoff
                })
                .ToListAsync(cancellationToken);

            return Result<LearnerDevicesOverviewDto>.Success(
                new LearnerDevicesOverviewDto
                {
                    InactivityDays = policy.InactivityDays,
                    Devices = devices
                },
                _localizer[LocalizationKeys.LearnerDevices.DevicesRetrieved].Value);
        }
    }
}
