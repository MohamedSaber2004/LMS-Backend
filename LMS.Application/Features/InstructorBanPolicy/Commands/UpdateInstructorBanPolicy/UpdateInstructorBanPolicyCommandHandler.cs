using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using InstructorBanPolicyEntity = LMS.Domain.Entities.InstructorBanPolicy;

namespace LMS.Application.Features.InstructorBanPolicy.Commands.UpdateInstructorBanPolicy
{
    public class UpdateInstructorBanPolicyCommandHandler
        : IRequestHandler<UpdateInstructorBanPolicyCommand, Result<InstructorBanPolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateInstructorBanPolicyCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<InstructorBanPolicyDto>> Handle(
            UpdateInstructorBanPolicyCommand request,
            CancellationToken cancellationToken)
        {
            var policy = await _context.InstructorBanPolicies
                .OrderBy(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (policy is null)
            {
                policy = InstructorBanPolicyEntity.Create(
                    request.AutoBanEnabled,
                    request.DurationHours);

                await _context.InstructorBanPolicies.AddAsync(policy, cancellationToken);
            }
            else
            {
                policy.Update(request.AutoBanEnabled, request.DurationHours);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<InstructorBanPolicyDto>.Success(
                new InstructorBanPolicyDto
                {
                    AutoBanEnabled = policy.AutoBanEnabled,
                    DurationHours = policy.DurationHours,
                    UpdatedAt = policy.UpdatedAt
                },
                _localizer[LocalizationKeys.InstructorBanPolicy.Updated].Value);
        }
    }
}
