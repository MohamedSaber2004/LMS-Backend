using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.CreateGroupSession
{
    public class CreateGroupSessionCommandValidator : AbstractValidator<CreateGroupSessionCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public CreateGroupSessionCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
            _scheduling = options.Value;

            RuleFor(command => command.Title)
                .MaximumLength(200)
                .When(command => !string.IsNullOrWhiteSpace(command.Title));

            RuleFor(command => command.StartsAtUtc)
                .NotNull()
                .WithMessage(localizer[LocalizationKeys.Sessions.StartTimeRequired].Value);

            RuleFor(command => command.DurationMinutes)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Sessions.DurationInvalid].Value);

            RuleFor(command => command.SeatCapacity)
                .InclusiveBetween(_scheduling.GroupSessionMinParticipants, _scheduling.GroupSessionSeatCapacity)
                .When(command => command.SeatCapacity.HasValue);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            CreateGroupSessionCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUser.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.Availability.InstructorNotFound, _currentUser.UserId);

            if (command.StartsAtUtc is null)
                return;

            // var startsAtUtc = command.StartsAtUtc.Value;
            // if (startsAtUtc - DateTime.UtcNow < TimeSpan.FromHours(_scheduling.GroupCreateMinLeadHours))
            // {
            //     context.AddFailure(
            //         nameof(CreateGroupSessionCommand.StartsAtUtc),
            //         $"Group session must be scheduled at least {_scheduling.GroupCreateMinLeadHours} hours in advance.");
            // }
        }
    }
}
