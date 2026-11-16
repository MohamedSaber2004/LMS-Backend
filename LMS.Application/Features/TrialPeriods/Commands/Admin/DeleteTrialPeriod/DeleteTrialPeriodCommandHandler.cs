using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.DeleteTrialPeriod
{
    public class DeleteTrialPeriodCommandHandler
        : IRequestHandler<DeleteTrialPeriodCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteTrialPeriodCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteTrialPeriodCommand request,
            CancellationToken cancellationToken)
        {
            var exists = await _context.TrialPeriods
                .AnyAsync(item => item.Id == request.Id, cancellationToken);

            if (!exists)
            {
                throw new NotFoundException(LocalizationKeys.TrialPeriods.NotFound);
            }

            await _context.TrialPeriods
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.TrialPeriods.DeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
