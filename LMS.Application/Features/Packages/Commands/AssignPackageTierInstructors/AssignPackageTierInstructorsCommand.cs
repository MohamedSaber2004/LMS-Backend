using System.Text.Json.Serialization;
using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Commands.AssignPackageTierInstructors
{
    public class AssignPackageTierInstructorsCommand : IRequest<Result<PackageTierDto>>
    {
        [JsonIgnore]
        public Guid TierId { get; set; }
        public List<Guid> InstructorIds { get; set; } = new();
    }

    public class AssignPackageTierInstructorsCommandValidator : AbstractValidator<AssignPackageTierInstructorsCommand>
    {
        public AssignPackageTierInstructorsCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.TierId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierIdRequired].Value);
        }
    }

    public class AssignPackageTierInstructorsCommandHandler
        : IRequestHandler<AssignPackageTierInstructorsCommand, Result<PackageTierDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public AssignPackageTierInstructorsCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PackageTierDto>> Handle(
            AssignPackageTierInstructorsCommand request,
            CancellationToken cancellationToken)
        {
            var tier = await _context.PackageTiers
                .FirstOrDefaultAsync(t => t.Id == request.TierId, cancellationToken)
                ?? throw new NotFoundException(nameof(PackageTier), request.TierId);

            var requestedIds = (request.InstructorIds ?? new List<Guid>())
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            if (requestedIds.Count > 0)
            {
                var existingInstructorIds = await _context.Instructors
                    .AsNoTracking()
                    .Where(i => requestedIds.Contains(i.Id))
                    .Select(i => i.Id)
                    .ToListAsync(cancellationToken);

                var missingIds = requestedIds.Except(existingInstructorIds).ToList();
                if (missingIds.Count > 0)
                {
                    throw new NotFoundException(nameof(Instructor), missingIds[0]);
                }
            }

            var currentAssignments = await _context.PackageTierInstructors
                .Where(pti => pti.PackageTierId == tier.Id)
                .ToListAsync(cancellationToken);

            var userId = _currentUserService.UserId.ToString();
            var requestedSet = requestedIds.ToHashSet();
            var currentSet = currentAssignments.Select(pti => pti.InstructorId).ToHashSet();

            foreach (var assignment in currentAssignments.Where(a => !requestedSet.Contains(a.InstructorId)))
            {
                assignment.MarkAsDeleted(userId);
            }

            foreach (var instructorId in requestedIds.Where(id => !currentSet.Contains(id)))
            {
                await _context.PackageTierInstructors.AddAsync(
                    PackageTierInstructor.Create(tier.Id, instructorId),
                    cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var updatedInstructors = await _context.PackageTierInstructors
                .AsNoTracking()
                .Where(pti => pti.PackageTierId == tier.Id)
                .Select(pti => new PackageTierInstructorDto
                {
                    InstructorId = pti.InstructorId,
                    FullName = pti.Instructor.User != null ? pti.Instructor.User.FullName : string.Empty,
                    Email = pti.Instructor.User != null ? pti.Instructor.User.Email : null,
                    ProfileImageUrl = pti.Instructor.User != null ? pti.Instructor.User.ProfilePictureUrl : null
                })
                .ToListAsync(cancellationToken);

            var dto = PackageTierMapper.ToDto(tier);
            dto.Instructors = updatedInstructors;
            dto.InstructorIds = updatedInstructors.Select(i => i.InstructorId).ToList();
            dto.AssignedInstructorsCount = updatedInstructors.Count;

            return Result<PackageTierDto>.Success(
                dto,
                _localizer[LocalizationKeys.Packages.TierUpdated].Value);
        }
    }
}
