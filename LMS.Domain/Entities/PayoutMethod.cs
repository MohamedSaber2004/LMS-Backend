using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class PayoutMethod : BaseEntity<Guid>
    {
        public string Name { get; private set; } = null!;
        public string? EstimatedArrival { get; private set; }
        public decimal? MinAmount { get; private set; }
        public decimal? MaxAmount { get; private set; }
        public PayoutFeeType FeeType { get; private set; }
        public decimal FeeValue { get; private set; }
        public bool IsActive { get; private set; } = true;

        public static PayoutMethod Create(
            string name,
            PayoutFeeType feeType,
            decimal feeValue,
            decimal? minAmount = null,
            decimal? maxAmount = null,
            string? estimatedArrival = null)
        {
            return new PayoutMethod
            {
                Name = name.Trim(),
                FeeType = feeType,
                FeeValue = feeValue,
                MinAmount = minAmount,
                MaxAmount = maxAmount,
                EstimatedArrival = estimatedArrival?.Trim(),
                IsActive = true
            };
        }

        public decimal CalculateFee(decimal amount)
        {
            if (amount <= 0) return 0m;
            var fee = FeeType == PayoutFeeType.Percentage
                ? Math.Round(amount * (FeeValue / 100m), 2, MidpointRounding.AwayFromZero)
                : FeeValue;
            return Math.Min(fee, amount);
        }

        public void SetActive(bool isActive) => IsActive = isActive;
    }
}
