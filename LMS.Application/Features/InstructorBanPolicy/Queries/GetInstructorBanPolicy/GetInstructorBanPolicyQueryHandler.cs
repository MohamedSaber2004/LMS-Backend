using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorBanPolicy.Queries.GetInstructorBanPolicy
{
    public class GetInstructorBanPolicyQueryHandler
        : IRequestHandler<GetInstructorBanPolicyQuery, Result<InstructorBanPolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorBanPolicyQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<InstructorBanPolicyDto>> Handle(
            GetInstructorBanPolicyQuery request,
            CancellationToken cancellationToken)
        {
            var policy = await InstructorBanPolicyResolver.ResolveAsync(_context, cancellationToken);

            return Result<InstructorBanPolicyDto>.Success(
                new InstructorBanPolicyDto
                {
                    AutoBanEnabled = policy.AutoBanEnabled,
                    DurationHours = policy.DurationHours,
                    UpdatedAt = policy.UpdatedAt
                },
                _localizer[LocalizationKeys.InstructorBanPolicy.Retrieved].Value);
        }
    }
}
