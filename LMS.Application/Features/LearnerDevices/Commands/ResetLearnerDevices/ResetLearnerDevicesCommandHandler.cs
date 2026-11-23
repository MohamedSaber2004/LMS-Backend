using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.LearnerDevices.Commands.ResetLearnerDevices
{
    public class ResetLearnerDevicesCommandHandler
        : IRequestHandler<ResetLearnerDevicesCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public ResetLearnerDevicesCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            ResetLearnerDevicesCommand request,
            CancellationToken cancellationToken)
        {
            var learnerExists = await _context.Learners
                .AsNoTracking()
                .AnyAsync(learner => learner.Id == request.LearnerId, cancellationToken);

            if (!learnerExists)
            {
                throw new NotFoundException(LocalizationKeys.LearnerDevices.LearnerNotFound);
            }

            await _context.LearnerDevices
                .Where(device => device.LearnerId == request.LearnerId)
                .ExecuteDeleteAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.LearnerDevices.DevicesReset].Value;
            return Result<string>.Success(message, message);
        }
    }
}
