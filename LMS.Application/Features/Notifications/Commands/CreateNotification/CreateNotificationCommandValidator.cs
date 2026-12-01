using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.CreateNotification
{
    public class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
    {
        private const int TitleMaxLength = 200;
        private const int BodyMaxLength = 2000;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreateNotificationCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Title)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Notifications.TitleRequired].Value)
                .MaximumLength(TitleMaxLength)
                .WithMessage(localizer[LocalizationKeys.Notifications.TitleTooLong, TitleMaxLength].Value);

            RuleFor(command => command.Body)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Notifications.BodyRequired].Value)
                .MaximumLength(BodyMaxLength)
                .WithMessage(localizer[LocalizationKeys.Notifications.BodyTooLong, BodyMaxLength].Value);

            RuleFor(command => command.Audience)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Notifications.AudienceInvalid].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateSelectedUsersAsync);
        }

        private async Task ValidateSelectedUsersAsync(
            CreateNotificationCommand command,
            CustomContext validationContext,
            CancellationToken cancellationToken)
        {
            if (command.UserIds is null || command.UserIds.Count == 0)
            {
                return;
            }

            if (command.UserIds.Any(id => id == Guid.Empty))
            {
                validationContext.AddFailure(
                    nameof(CreateNotificationCommand.UserIds),
                    _localizer[LocalizationKeys.Notifications.UserIdInvalid].Value);
                return;
            }

            if (!Enum.IsDefined(command.Audience))
            {
                return;
            }

            var distinctIds = command.UserIds.Distinct().ToList();

            var eligibleCount = await NotificationAudienceHelper
                .FilterEligibleUsers(
                    _context,
                    _context.ApplicationUsers.AsNoTracking().Where(user => distinctIds.Contains(user.Id)),
                    command.Audience)
                .CountAsync(cancellationToken);

            if (eligibleCount != distinctIds.Count)
            {
                validationContext.AddFailure(
                    nameof(CreateNotificationCommand.UserIds),
                    _localizer[LocalizationKeys.Notifications.UsersNotEligible].Value);
            }
        }
    }
}
