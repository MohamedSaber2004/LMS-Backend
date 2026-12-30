using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Queries.GetActivePayoutMethods
{
    public class GetActivePayoutMethodsQuery : IRequest<Result<List<PayoutMethodDto>>>
    {
    }

    public class GetActivePayoutMethodsQueryHandler : IRequestHandler<GetActivePayoutMethodsQuery, Result<List<PayoutMethodDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetActivePayoutMethodsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<PayoutMethodDto>>> Handle(
            GetActivePayoutMethodsQuery request,
            CancellationToken cancellationToken)
        {
            var items = await _context.PayoutMethods
                .AsNoTracking()
                .Where(m => m.IsActive)
                .OrderBy(m => m.Name)
                .Select(m => new PayoutMethodDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    EstimatedArrival = m.EstimatedArrival,
                    MinAmount = m.MinAmount,
                    MaxAmount = m.MaxAmount,
                    FeeType = m.FeeType,
                    FeeValue = m.FeeValue,
                    IsActive = m.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<List<PayoutMethodDto>>.Success(items, "Active payout methods retrieved.");
        }
    }
}
