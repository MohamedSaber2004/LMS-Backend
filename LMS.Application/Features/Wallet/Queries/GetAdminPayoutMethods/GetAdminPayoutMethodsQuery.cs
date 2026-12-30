using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Wallet.Queries.GetAdminPayoutMethods
{
    public class AdminPayoutMethodDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? EstimatedArrival { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public PayoutFeeType FeeType { get; set; }
        public decimal FeeValue { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetAdminPayoutMethodsQuery : IRequest<Result<List<AdminPayoutMethodDto>>>
    {
    }

    public class GetAdminPayoutMethodsQueryHandler : IRequestHandler<GetAdminPayoutMethodsQuery, Result<List<AdminPayoutMethodDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetAdminPayoutMethodsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<AdminPayoutMethodDto>>> Handle(
            GetAdminPayoutMethodsQuery request,
            CancellationToken cancellationToken)
        {
            var items = await _context.PayoutMethods
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new AdminPayoutMethodDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    EstimatedArrival = p.EstimatedArrival,
                    MinAmount = p.MinAmount,
                    MaxAmount = p.MaxAmount,
                    FeeType = p.FeeType,
                    FeeValue = p.FeeValue,
                    IsActive = p.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<List<AdminPayoutMethodDto>>.Success(items);
        }
    }
}
