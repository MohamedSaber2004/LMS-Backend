using System.Text.Json.Serialization;
using FluentValidation;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Commands.AddPackageTierInstructor
{
    public class AddPackageTierInstructorCommand : IRequest<Result<PackageTierInstructorDto>>
    {
        [JsonIgnore]
        public Guid TierId { get; set; }
        public Guid InstructorId { get; set; }
    }

    public class AddPackageTierInstructorCommandValidator : AbstractValidator<AddPackageTierInstructorCommand>
    {
        public AddPackageTierInstructorCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.TierId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierIdRequired].Value);

            RuleFor(x => x.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.InstructorIdRequired].Value);
        }
    }

    public class AddPackageTierInstructorCommandHandler
        : IRequestHandler<AddPackageTierInstructorCommand, Result<PackageTierInstructorDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddPackageTierInstructorCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PackageTierInstructorDto>> Handle(
            AddPackageTierInstructorCommand request,
            CancellationToken cancellationToken)
        {
            var tierExists = await _context.PackageTiers
                .AsNoTracking()
                .AnyAsync(t => t.Id == request.TierId, cancellationToken);

            if (!tierExists)
            {
                throw new NotFoundException(nameof(PackageTier), request.TierId);
            }

            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(nameof(Instructor), request.InstructorId);

            var alreadyAssigned = await _context.PackageTierInstructors
                .AnyAsync(pti => pti.PackageTierId == request.TierId && pti.InstructorId == request.InstructorId, cancellationToken);

            if (!alreadyAssigned)
            {
                await _context.PackageTierInstructors.AddAsync(
                    PackageTierInstructor.Create(request.TierId, request.InstructorId),
                    cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var dto = new PackageTierInstructorDto
            {
                InstructorId = instructor.Id,
                FullName = instructor.User != null ? instructor.User.FullName : string.Empty,
                Email = instructor.User != null ? instructor.User.Email : null,
                ProfileImageUrl = instructor.User != null ? instructor.User.ProfilePictureUrl : null
            };

            return Result<PackageTierInstructorDto>.Success(
                dto,
                _localizer[LocalizationKeys.Packages.TierUpdated].Value);
        }
    }
}
