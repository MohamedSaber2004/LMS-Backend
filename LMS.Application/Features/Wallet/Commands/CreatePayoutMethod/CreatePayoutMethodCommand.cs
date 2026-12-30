using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.Queries.GetAdminPayoutMethods;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Wallet.Commands.CreatePayoutMethod
{
    public class CreatePayoutMethodCommand : IRequest<Result<AdminPayoutMethodDto>>
    {
        public string Name { get; set; } = null!;
        public PayoutFeeType FeeType { get; set; }
        public decimal FeeValue { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? EstimatedArrival { get; set; }
    }

    public class CreatePayoutMethodCommandValidator : AbstractValidator<CreatePayoutMethodCommand>
    {
        public CreatePayoutMethodCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.FeeValue).GreaterThanOrEqualTo(0);
            RuleFor(x => x.MinAmount).GreaterThan(0).When(x => x.MinAmount.HasValue);
            RuleFor(x => x.MaxAmount).GreaterThan(0).When(x => x.MaxAmount.HasValue);
            RuleFor(x => x)
                .Must(x => !x.MinAmount.HasValue || !x.MaxAmount.HasValue || x.MaxAmount >= x.MinAmount)
                .WithMessage("MaxAmount must be greater than or equal to MinAmount.");
        }
    }

    public class CreatePayoutMethodCommandHandler : IRequestHandler<CreatePayoutMethodCommand, Result<AdminPayoutMethodDto>>
    {
        private readonly ILmsDbContext _context;

        public CreatePayoutMethodCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AdminPayoutMethodDto>> Handle(
            CreatePayoutMethodCommand request,
            CancellationToken cancellationToken)
        {
            var method = PayoutMethod.Create(
                request.Name,
                request.FeeType,
                request.FeeValue,
                request.MinAmount,
                request.MaxAmount,
                request.EstimatedArrival);

            await _context.PayoutMethods.AddAsync(method, cancellationToken);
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

            return Result<AdminPayoutMethodDto>.Success(dto, "Payout method created successfully.");
        }
    }
}
