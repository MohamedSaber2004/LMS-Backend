using System.Text.Json.Serialization;
using FluentValidation;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorProfile.Commands.BanInstructor
{
    public class BanInstructorCommand : IRequest<Result<string>>
    {
        [JsonIgnore]
        public Guid InstructorId { get; set; }

        public string Reason { get; set; } = string.Empty;
    }

    public class BanInstructorCommandValidator : AbstractValidator<BanInstructorCommand>
    {
        private const int MaxReasonLength = 500;

        public BanInstructorCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(command => command.InstructorId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.InstructorBan.InstructorIdRequired].Value);

            RuleFor(command => command.Reason)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.InstructorBan.ReasonRequired].Value)
                .MaximumLength(MaxReasonLength)
                .WithMessage(localizer[LocalizationKeys.InstructorBan.ReasonTooLong, MaxReasonLength].Value);
        }
    }

    public class BanInstructorCommandHandler : IRequestHandler<BanInstructorCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public BanInstructorCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            BanInstructorCommand request,
            CancellationToken cancellationToken)
        {
            var instructor = await _context.Instructors
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var now = DateTime.UtcNow;

            if (instructor.BannedAt != null
                && (instructor.BannedUntil is null || instructor.BannedUntil > now))
            {
                if (instructor.BannedUntil is DateTime activeUntil)
                {
                    throw new BadRequestException(
                        LocalizationKeys.InstructorBan.AlreadyBanned,
                        activeUntil.ToString("yyyy-MM-dd HH:mm"));
                }

                throw new BadRequestException(LocalizationKeys.InstructorBan.AlreadyBannedIndefinitely);
            }

            var policy = await InstructorBanPolicyResolver.ResolveAsync(_context, cancellationToken);
            var bannedUntil = now.AddHours(policy.DurationHours);

            instructor.Ban(request.Reason.Trim(), bannedUntil);
            instructor.User.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[
                LocalizationKeys.InstructorBan.BannedSuccess,
                bannedUntil.ToString("yyyy-MM-dd HH:mm")].Value;

            return Result<string>.Success(message, message);
        }
    }
}
