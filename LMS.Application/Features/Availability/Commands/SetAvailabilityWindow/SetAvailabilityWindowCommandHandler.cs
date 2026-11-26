using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Availability.Commands.SetAvailabilityWindow
{
    public class SetAvailabilityWindowCommandHandler
        : IRequestHandler<SetAvailabilityWindowCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public SetAvailabilityWindowCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            SetAvailabilityWindowCommand request,
            CancellationToken cancellationToken)
        {
            var instance = await _context.AvailabilityInstances
                .FirstOrDefaultAsync(
                    item => item.Id == request.Id,
                    cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.SlotNotFound);

            if (request.InstructorId.HasValue && request.InstructorId.Value != Guid.Empty && request.InstructorId.Value != instance.InstructorId)
            {
                throw new NotFoundException(LocalizationKeys.Availability.SlotNotFound);
            }

            await ActorOwnership.EnsureCanWriteForAsync(
                _context, _currentUserService, instance.InstructorId, AdminPermission.InstructorAvailabilityUpdate, cancellationToken);

            if (request.Open)
            {
                instance.Open();
            }
            else
            {
                instance.Block();
            }

            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.Availability.WindowUpdatedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
