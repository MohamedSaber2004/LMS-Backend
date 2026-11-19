using System.Text.Json.Serialization;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorProfile.Commands.UnbanInstructor
{
    public class UnbanInstructorCommand : IRequest<Result<string>>
    {
        [JsonIgnore]
        public Guid InstructorId { get; set; }
    }

    public class UnbanInstructorCommandHandler : IRequestHandler<UnbanInstructorCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UnbanInstructorCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            UnbanInstructorCommand request,
            CancellationToken cancellationToken)
        {
            var instructor = await _context.Instructors
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            if (instructor.BannedAt is null)
            {
                throw new BadRequestException(LocalizationKeys.InstructorBan.NotBanned);
            }

            instructor.Unban();

            if (!instructor.User.IsActive)
            {
                instructor.User.IsActive = true;
            }

            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.InstructorBan.UnbannedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
