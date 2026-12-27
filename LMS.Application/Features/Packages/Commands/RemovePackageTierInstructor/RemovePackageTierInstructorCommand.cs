using System.Text.Json.Serialization;
using FluentValidation;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Commands.RemovePackageTierInstructor
{
    public class RemovePackageTierInstructorCommand : IRequest<Result<string>>
    {
        [JsonIgnore]
        public Guid TierId { get; set; }

        [JsonIgnore]
        public Guid InstructorId { get; set; }
    }

    public class RemovePackageTierInstructorCommandValidator : AbstractValidator<RemovePackageTierInstructorCommand>
    {
        public RemovePackageTierInstructorCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.TierId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.TierIdRequired].Value);

            RuleFor(x => x.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Packages.InstructorIdRequired].Value);
        }
    }

    public class RemovePackageTierInstructorCommandHandler
        : IRequestHandler<RemovePackageTierInstructorCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public RemovePackageTierInstructorCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            RemovePackageTierInstructorCommand request,
            CancellationToken cancellationToken)
        {
            var tierExists = await _context.PackageTiers
                .AsNoTracking()
                .AnyAsync(t => t.Id == request.TierId, cancellationToken);

            if (!tierExists)
            {
                throw new NotFoundException(nameof(PackageTier), request.TierId);
            }

            var assignment = await _context.PackageTierInstructors
                .FirstOrDefaultAsync(
                    pti => pti.PackageTierId == request.TierId && pti.InstructorId == request.InstructorId,
                    cancellationToken)
                ?? throw new NotFoundException(nameof(PackageTierInstructor), request.InstructorId);

            assignment.MarkAsDeleted(_currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.Packages.TierUpdated].Value;
            return Result<string>.Success(message, message);
        }
    }
}
