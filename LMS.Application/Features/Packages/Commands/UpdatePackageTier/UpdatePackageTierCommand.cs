using System.Text.Json.Serialization;
using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Commands.UpdatePackageTier
{
    public class UpdatePackageTierCommand : IRequest<Result<PackageTierDto>>
    {
        [JsonIgnore]
        public Guid TierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public SessionType? Type { get; set; }
        public decimal TotalHours { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal? TotalPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<Guid>? InstructorIds { get; set; }
    }

    public class UpdatePackageTierCommandValidator : AbstractValidator<UpdatePackageTierCommand>
    {
        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 500;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdatePackageTierCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierNameRequired].Value)
                .MaximumLength(NameMaxLength)
                .WithMessage(localizer[LocalizationKeys.Packages.TierNameTooLong, NameMaxLength].Value);

            RuleFor(x => x.TotalHours)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Packages.TierHoursMustBePositive].Value);

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierDescriptionRequired].Value)
                .MaximumLength(DescriptionMaxLength)
                .WithMessage(localizer[LocalizationKeys.Packages.TierDescriptionTooLong, DescriptionMaxLength].Value);

            RuleFor(x => x)
                .CustomAsync(async (command, validationContext, cancellationToken) =>
                {
                    if (command.TierId == Guid.Empty || command.TotalHours <= 0)
                    {
                        return;
                    }

                    var effectiveType = command.Type ?? await _context.PackageTiers
                        .AsNoTracking()
                        .Where(t => t.Id == command.TierId)
                        .Select(t => (SessionType?)t.Type)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (effectiveType is null)
                    {
                        return;
                    }

                    var hours = command.TotalHours;
                    var isDuplicate = await _context.PackageTiers
                        .AnyAsync(t => t.Id != command.TierId && t.Type == effectiveType.Value && t.TotalHours == hours, cancellationToken);

                    if (!isDuplicate)
                    {
                        return;
                    }

                    validationContext.AddFailure(
                        nameof(command.TotalHours),
                        _localizer[
                            LocalizationKeys.Packages.TierHoursAlreadyUsed,
                            hours.ToString("0.##")].Value);
                });
        }
    }

    public class UpdatePackageTierCommandHandler : IRequestHandler<UpdatePackageTierCommand, Result<PackageTierDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdatePackageTierCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PackageTierDto>> Handle(
            UpdatePackageTierCommand request,
            CancellationToken cancellationToken)
        {
            var tier = await _context.PackageTiers
                .FirstOrDefaultAsync(t => t.Id == request.TierId, cancellationToken)
                ?? throw new NotFoundException(nameof(PackageTier), request.TierId);

            tier.Update(
                request.Name.Trim(),
                request.TotalHours,
                request.Description.Trim(),
                request.Type ?? tier.Type,
                request.PricePerHour,
                request.TotalPrice);

            if (request.InstructorIds is not null)
            {
                var requestedIds = request.InstructorIds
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
            }

            await _context.SaveChangesAsync(cancellationToken);

            var instructors = await _context.PackageTierInstructors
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
            dto.Instructors = instructors;
            dto.InstructorIds = instructors.Select(i => i.InstructorId).ToList();
            dto.AssignedInstructorsCount = instructors.Count;

            return Result<PackageTierDto>.Success(
                dto,
                _localizer[LocalizationKeys.Packages.TierUpdated].Value);
        }
    }
}
