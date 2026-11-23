using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevicePolicy
{
    public class GetLearnerDevicePolicyQueryHandler
        : IRequestHandler<GetLearnerDevicePolicyQuery, Result<LearnerDevicePolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerDevicePolicyQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<LearnerDevicePolicyDto>> Handle(
            GetLearnerDevicePolicyQuery request,
            CancellationToken cancellationToken)
        {
            var policy = await LearnerDevicePolicyResolver.ResolveAsync(_context, cancellationToken);

            return Result<LearnerDevicePolicyDto>.Success(
                new LearnerDevicePolicyDto
                {
                    InactivityDays = policy.InactivityDays,
                    UpdatedAt = policy.UpdatedAt
                },
                _localizer[LocalizationKeys.LearnerDevices.PolicyRetrieved].Value);
        }
    }
}
