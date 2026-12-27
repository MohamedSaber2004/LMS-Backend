using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Policies.Commands.Admin.UpdatePolicy
{
    public class UpdatePolicyCommandHandler
        : IRequestHandler<UpdatePolicyCommand, Result<PolicyDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdatePolicyCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PolicyDto>> Handle(
            UpdatePolicyCommand request,
            CancellationToken cancellationToken)
        {
            var policy = await _context.Policies
                .FirstOrDefaultAsync(item => item.Type == request.Type && item.Audience == request.Audience, cancellationToken);

            var sections = request.Sections
                .Select(section => new PolicySection(section.Title.Trim(), section.Body.Trim()))
                .ToArray();

            if (policy is null)
            {
                policy = Policy.Create(request.Type, request.Audience, request.Title.Trim(), sections);
                await _context.Policies.AddAsync(policy, cancellationToken);
            }
            else
            {
                policy.Update(request.Title.Trim(), sections);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<PolicyDto>.Success(
                PoliciesMapper.ToDto(policy),
                _localizer[LocalizationKeys.Policies.UpdatedSuccess].Value);
        }
    }
}
