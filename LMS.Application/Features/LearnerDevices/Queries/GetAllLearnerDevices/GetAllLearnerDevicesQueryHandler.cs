using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Queries.GetAllLearnerDevices
{
    public class GetAllLearnerDevicesQueryHandler
        : IRequestHandler<GetAllLearnerDevicesQuery, Result<PagginatedResult<LearnerDeviceDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetAllLearnerDevicesQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<LearnerDeviceDto>>> Handle(
            GetAllLearnerDevicesQuery request,
            CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;
            var policy = await LearnerDevicePolicyResolver.ResolveAsync(_context, cancellationToken);
            var cutoff = nowUtc.AddDays(-policy.InactivityDays);

            var query = _context.LearnerDevices
                .AsNoTracking()
                .AsQueryable();

            if (request.LearnerId.HasValue)
            {
                query = query.Where(d => d.LearnerId == request.LearnerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(d =>
                    (d.DeviceName != null && d.DeviceName.ToLower().Contains(search))
                    || d.DeviceKey.ToLower().Contains(search)
                    || (d.Learner.User.Email != null && d.Learner.User.Email.ToLower().Contains(search))
                    || (d.Learner.User.FullName != null && d.Learner.User.FullName.ToLower().Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1 ? PagginatedResult<LearnerDeviceDto>.DefaultPageNumber : request.PageNumber;
            var pageSize = request.PageSize < 1 ? PagginatedResult<LearnerDeviceDto>.DefaultPageSize :
                request.PageSize > PagginatedResult<LearnerDeviceDto>.MaxPageSize ? PagginatedResult<LearnerDeviceDto>.MaxPageSize : request.PageSize;

            var items = await query
                .OrderByDescending(d => d.LastSeenAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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
                .ToListAsync(cancellationToken);

            var result = PagginatedResult<LearnerDeviceDto>.Create(items, totalCount, pageNumber, pageSize);
            return Result<PagginatedResult<LearnerDeviceDto>>.Success(result);
        }
    }
}
