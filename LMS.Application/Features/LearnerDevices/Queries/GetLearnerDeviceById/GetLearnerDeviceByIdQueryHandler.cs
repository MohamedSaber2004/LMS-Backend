using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDeviceById
{
    public class GetLearnerDeviceByIdQueryHandler
        : IRequestHandler<GetLearnerDeviceByIdQuery, Result<LearnerDeviceDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerDeviceByIdQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<LearnerDeviceDto>> Handle(
            GetLearnerDeviceByIdQuery request,
            CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;
            var policy = await LearnerDevicePolicyResolver.ResolveAsync(_context, cancellationToken);
            var cutoff = nowUtc.AddDays(-policy.InactivityDays);

            var query = _context.LearnerDevices
                .AsNoTracking()
                .Where(d => d.Id == request.DeviceId);

            if (request.LearnerId.HasValue)
            {
                query = query.Where(d => d.LearnerId == request.LearnerId.Value);
            }

            var device = await query
                .Select(d => new LearnerDeviceDto
                {
                    Id = d.Id,
                    LearnerId = d.LearnerId,
                    LearnerEmail = d.Learner.User.Email ?? string.Empty,
                    LearnerFullName = d.Learner.User.FullName ?? string.Empty,
                    DeviceKey = d.DeviceKey,
                    DeviceName = d.DeviceName,
                    DeviceType = d.DeviceType ?? (d.IsMobile ? "Mobile" : "Web"),
                    IsMobile = d.IsMobile,
                    FirstSeenAt = d.FirstSeenAt,
                    LastSeenAt = d.LastSeenAt,
                    IsActiveNow = d.LastSeenAt >= cutoff
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (device is null)
            {
                throw new NotFoundException(LocalizationKeys.LearnerDevices.DeviceNotFound);
            }

            return Result<LearnerDeviceDto>.Success(device);
        }
    }
}
