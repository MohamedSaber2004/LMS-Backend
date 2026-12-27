using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Commands.CreatePackageTier
{
    public class CreatePackageTierCommand : IRequest<Result<PackageTierDto>>
    {
        public string Name { get; set; } = string.Empty;
        public SessionType Type { get; set; } = SessionType.OneToOne;
        public decimal TotalHours { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal? TotalPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<Guid>? InstructorIds { get; set; }
    }

    public class CreatePackageTierCommandValidator : AbstractValidator<CreatePackageTierCommand>
    {
        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 500;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreatePackageTierCommandValidator(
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
                    if (command.TotalHours <= 0)
                    {
                        return;
                    }

                    var hours = command.TotalHours;
                    var isDuplicate = await _context.PackageTiers
                        .AnyAsync(t => t.Type == command.Type && t.TotalHours == hours, cancellationToken);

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

    public class CreatePackageTierCommandHandler : IRequestHandler<CreatePackageTierCommand, Result<PackageTierDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreatePackageTierCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PackageTierDto>> Handle(
            CreatePackageTierCommand request,
            CancellationToken cancellationToken)
        {
            var tier = PackageTier.Create(
                request.Name.Trim(),
                request.TotalHours,
                request.Description.Trim(),
                request.Type,
                request.PricePerHour,
                request.TotalPrice);

            await _context.PackageTiers.AddAsync(tier, cancellationToken);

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
                    throw new Common.Exceptions.NotFoundException(nameof(Instructor), missingIds[0]);
                }

                foreach (var instructorId in requestedIds)
                {
                    await _context.PackageTierInstructors.AddAsync(
                        PackageTierInstructor.Create(tier.Id, instructorId),
                        cancellationToken);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            var dto = PackageTierMapper.ToDto(tier);
            if (requestedIds.Count > 0)
            {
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

                dto.Instructors = instructors;
                dto.InstructorIds = instructors.Select(i => i.InstructorId).ToList();
                dto.AssignedInstructorsCount = instructors.Count;
            }

            return Result<PackageTierDto>.Success(
                dto,
                _localizer[LocalizationKeys.Packages.TierCreated].Value,
                StatusCodes.Status201Created);
        }
    }
}
