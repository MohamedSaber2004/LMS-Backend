using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using LearnerDevicePolicyEntity = LMS.Domain.Entities.LearnerDevicePolicy;

namespace LMS.Application.Features.LearnerDevices.Commands.UpdateLearnerDevicePolicy
{
    public class UpdateLearnerDevicePolicyCommandHandler
        : IRequestHandler<UpdateLearnerDevicePolicyCommand, Result<LearnerDevicePolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateLearnerDevicePolicyCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<LearnerDevicePolicyDto>> Handle(
            UpdateLearnerDevicePolicyCommand request,
            CancellationToken cancellationToken)
        {
            var policy = await _context.LearnerDevicePolicies
                .OrderBy(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (policy is null)
            {
                policy = LearnerDevicePolicyEntity.Create(request.InactivityDays);
                await _context.LearnerDevicePolicies.AddAsync(policy, cancellationToken);
            }
            else
            {
                policy.Update(request.InactivityDays);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<LearnerDevicePolicyDto>.Success(
                new LearnerDevicePolicyDto
                {
                    InactivityDays = policy.InactivityDays,
                    UpdatedAt = policy.UpdatedAt
                },
                _localizer[LocalizationKeys.LearnerDevices.PolicyUpdated].Value);
        }
    }
}
