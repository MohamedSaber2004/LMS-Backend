using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Policies.Queries.GetPolicy
{
    public class GetPolicyQueryHandler
        : IRequestHandler<GetPolicyQuery, Result<PolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetPolicyQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PolicyDto>> Handle(
            GetPolicyQuery request,
            CancellationToken cancellationToken)
        {
            var policy = await _context.Policies
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Type == request.Type && item.Audience == request.Audience, cancellationToken)
                ?? throw new NotFoundException(
                    LocalizationKeys.Policies.NotFound,
                    _localizer[PoliciesValidation.DisplayNameKey(request.Type)].Value);

            return Result<PolicyDto>.Success(
                PoliciesMapper.ToDto(policy),
                _localizer[LocalizationKeys.Policies.Retrieved].Value);
        }
    }
}
