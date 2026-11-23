using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Commands.DeleteLearnerDevice
{
    public class DeleteLearnerDeviceCommandHandler
        : IRequestHandler<DeleteLearnerDeviceCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteLearnerDeviceCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteLearnerDeviceCommand request,
            CancellationToken cancellationToken)
        {
            var learnerExists = await _context.Learners
                .AsNoTracking()
                .AnyAsync(learner => learner.Id == request.LearnerId, cancellationToken);

            if (!learnerExists)
            {
                throw new NotFoundException(LocalizationKeys.LearnerDevices.LearnerNotFound);
            }

            var deleted = await _context.LearnerDevices
                .Where(device => device.LearnerId == request.LearnerId
                    && device.Id == request.DeviceId)
                .ExecuteDeleteAsync(cancellationToken);

            if (deleted == 0)
            {
                throw new NotFoundException(LocalizationKeys.LearnerDevices.DeviceNotFound);
            }

            var message = _localizer[LocalizationKeys.LearnerDevices.DeviceRemoved].Value;
            return Result<string>.Success(message, message);
        }
    }
}
