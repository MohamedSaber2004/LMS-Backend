using LMS.Domain.Enums;

namespace LMS.Application.Features.Wallet.DTOs
{
    public class WithdrawalPreviewDto
    {
        public Guid PayoutMethodId { get; set; }
        public string PayoutMethodName { get; set; } = null!;
        public decimal RequestedAmount { get; set; }
        public PayoutFeeType FeeType { get; set; }
        public decimal FeeValue { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? EstimatedArrival { get; set; }
    }
}
