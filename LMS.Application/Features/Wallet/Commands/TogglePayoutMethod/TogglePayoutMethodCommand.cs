using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.Queries.GetAdminPayoutMethods;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Commands.TogglePayoutMethod
{
    public class TogglePayoutMethodCommand : IRequest<Result<AdminPayoutMethodDto>>
    {
        public Guid Id { get; set; }
        public bool? IsActive { get; set; }
    }

    public class TogglePayoutMethodCommandHandler : IRequestHandler<TogglePayoutMethodCommand, Result<AdminPayoutMethodDto>>
    {
        private readonly ILmsDbContext _context;

        public TogglePayoutMethodCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AdminPayoutMethodDto>> Handle(
            TogglePayoutMethodCommand request,
            CancellationToken cancellationToken)
        {
            var method = await _context.PayoutMethods
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Payout method not found.");

            method.SetActive(request.IsActive ?? !method.IsActive);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new AdminPayoutMethodDto
            {
                Id = method.Id,
                Name = method.Name,
                EstimatedArrival = method.EstimatedArrival,
                MinAmount = method.MinAmount,
                MaxAmount = method.MaxAmount,
                FeeType = method.FeeType,
                FeeValue = method.FeeValue,
                IsActive = method.IsActive
            };

            return Result<AdminPayoutMethodDto>.Success(dto, "Payout method status updated.");
        }
    }
}
