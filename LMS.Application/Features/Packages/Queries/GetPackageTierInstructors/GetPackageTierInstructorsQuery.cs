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

namespace LMS.Application.Features.Packages.Queries.GetPackageTierInstructors
{
    public class GetPackageTierInstructorsQuery : IRequest<Result<IReadOnlyCollection<PackageTierInstructorDto>>>
    {
        [JsonIgnore]
        public Guid TierId { get; set; }
    }

    public class GetPackageTierInstructorsQueryValidator : AbstractValidator<GetPackageTierInstructorsQuery>
    {
        public GetPackageTierInstructorsQueryValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.TierId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierIdRequired].Value);
        }
    }

    public class GetPackageTierInstructorsQueryHandler
        : IRequestHandler<GetPackageTierInstructorsQuery, Result<IReadOnlyCollection<PackageTierInstructorDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetPackageTierInstructorsQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<PackageTierInstructorDto>>> Handle(
            GetPackageTierInstructorsQuery request,
            CancellationToken cancellationToken)
        {
            var tierExists = await _context.PackageTiers
                .AsNoTracking()
                .AnyAsync(t => t.Id == request.TierId, cancellationToken);

            if (!tierExists)
            {
                throw new NotFoundException(nameof(PackageTier), request.TierId);
            }

            var instructors = await _context.PackageTierInstructors
                .AsNoTracking()
                .Where(pti => pti.PackageTierId == request.TierId)
                .Select(pti => new PackageTierInstructorDto
                {
                    InstructorId = pti.InstructorId,
                    FullName = pti.Instructor.User != null ? pti.Instructor.User.FullName : string.Empty,
                    Email = pti.Instructor.User != null ? pti.Instructor.User.Email : null,
                    ProfileImageUrl = pti.Instructor.User != null ? pti.Instructor.User.ProfilePictureUrl : null
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<PackageTierInstructorDto>>.Success(
                instructors,
                _localizer[LocalizationKeys.Packages.TiersRetrieved].Value);
        }
    }
}
