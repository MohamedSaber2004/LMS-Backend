using LMS.Domain.Enums;

namespace LMS.Application.Features.Wallet.DTOs
{
    public class PayoutMethodDto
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
}
