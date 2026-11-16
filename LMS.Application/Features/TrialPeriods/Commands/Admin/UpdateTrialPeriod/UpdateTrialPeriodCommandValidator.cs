using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.UpdateTrialPeriod
{
    public class UpdateTrialPeriodCommandValidator : AbstractValidator<UpdateTrialPeriodCommand>
    {
        private const int NameMaxLength = 150;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateTrialPeriodCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.IdRequired].Value);

            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.NameRequired].Value)
                .MaximumLength(NameMaxLength)
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.NameTooLong, NameMaxLength].Value);

            RuleFor(command => command.StartsAtUtc)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.StartRequired].Value);

            RuleFor(command => command.EndsAtUtc)
                .GreaterThan(command => command.StartsAtUtc)
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.EndsAfterStart].Value);

            RuleFor(command => command.SessionsPerLearner)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.TrialPeriods.SessionsPerLearnerInvalid].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateNoOverlapAsync);
        }

        private async Task ValidateNoOverlapAsync(
            UpdateTrialPeriodCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (!command.IsActive || command.Id == Guid.Empty || command.EndsAtUtc <= command.StartsAtUtc)
            {
                return;
            }

            var startsAtUtc = DateTimeHelper.EnsureUtc(command.StartsAtUtc);
            var endsAtUtc = DateTimeHelper.EnsureUtc(command.EndsAtUtc);

            var overlaps = await _context.TrialPeriods.AnyAsync(
                period => period.Id != command.Id
                    && period.IsActive
                    && period.StartsAtUtc < endsAtUtc
                    && period.EndsAtUtc > startsAtUtc,
                cancellationToken);

            if (overlaps)
            {
                context.AddFailure(
                    nameof(UpdateTrialPeriodCommand.StartsAtUtc),
                    _localizer[LocalizationKeys.TrialPeriods.OverlappingPeriod].Value);
            }
        }
    }
}
