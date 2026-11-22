using FluentValidation;
using FluentValidation.Validators;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Conversations.Commands.SendMessage
{
    public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IBaseFileService _fileService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ChatOptions _chatOptions;

        public SendMessageCommandValidator(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IBaseFileService fileService,
            IOptions<ChatOptions> chatOptions,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _fileService = fileService;
            _localizer = localizer;
            _chatOptions = chatOptions.Value;

            RuleFor(command => command.ConversationId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Conversations.ConversationIdRequired].Value);

            RuleFor(command => command.Body)
                .MaximumLength(_chatOptions.MaxMessageLength)
                .WithMessage(localizer[LocalizationKeys.Conversations.MessageTooLong, _chatOptions.MaxMessageLength].Value);

            RuleFor(command => command.MediaKind)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Conversations.MediaKindInvalid].Value)
                .When(command => command.MediaKind.HasValue);

            RuleFor(command => command.AttachmentUrl)
                .MaximumLength(1000)
                .WithMessage(localizer[LocalizationKeys.Conversations.AttachmentUrlTooLong, 1000].Value);

            RuleFor(command => command.AttachmentName)
                .MaximumLength(255)
                .WithMessage(localizer[LocalizationKeys.Conversations.AttachmentNameTooLong, 255].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateAsync);
        }

        private async Task ValidateAsync(
            SendMessageCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            if (command.ConversationId == Guid.Empty)
            {
                return;
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == command.ConversationId
                                   && participant.UserId == _currentUser.UserId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }

            var hasBody = !string.IsNullOrWhiteSpace(command.Body);
            var hasAttachment = !string.IsNullOrWhiteSpace(command.AttachmentUrl);

            if (!hasBody && !hasAttachment)
            {
                context.AddFailure(
                    nameof(SendMessageCommand.Body),
                    _localizer[LocalizationKeys.Conversations.MessageContentRequired].Value);
                return;
            }

            if (!hasAttachment)
            {
                return;
            }

            if (!command.MediaKind.HasValue)
            {
                context.AddFailure(
                    nameof(SendMessageCommand.MediaKind),
                    _localizer[LocalizationKeys.Conversations.MediaKindRequired].Value);
                return;
            }

            var attachmentUrl = command.AttachmentUrl!.Trim();

            if (!IsValidAttachmentPath(attachmentUrl, command.MediaKind.Value))
            {
                context.AddFailure(
                    nameof(SendMessageCommand.AttachmentUrl),
                    _localizer[LocalizationKeys.Conversations.AttachmentInvalid].Value);
                return;
            }

            if (command.MediaKind.Value == MediaKind.Document
                && string.IsNullOrWhiteSpace(command.AttachmentName))
            {
                context.AddFailure(
                    nameof(SendMessageCommand.AttachmentName),
                    _localizer[LocalizationKeys.Conversations.AttachmentNameRequired].Value);
            }

            if (!_fileService.FileExists(attachmentUrl))
            {
                context.AddFailure(
                    nameof(SendMessageCommand.AttachmentUrl),
                    _localizer[LocalizationKeys.Conversations.AttachmentNotFound].Value);
            }
        }

        private static bool IsValidAttachmentPath(string attachmentUrl, MediaKind mediaKind)
        {
            if (string.IsNullOrWhiteSpace(attachmentUrl)
                || attachmentUrl.Contains("..", StringComparison.Ordinal)
                || attachmentUrl.Contains('\\')
                || attachmentUrl.Contains("://", StringComparison.Ordinal)
                || attachmentUrl.StartsWith('/'))
            {
                return false;
            }

            var folder = UploadPaths.GetPath((int)mediaKind)?.Trim('/');
            if (string.IsNullOrWhiteSpace(folder))
            {
                return false;
            }

            return attachmentUrl.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase);
        }
    }
}
