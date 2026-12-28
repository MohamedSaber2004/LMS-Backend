using LMS.Domain.Enums;

namespace LMS.Application.Features.Packages.DTOs
{
    public class PackageCreditTransactionDto
    {
        public Guid Id { get; set; }
        public Guid LearnerPackageId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public Guid? SessionId { get; set; }
        public Guid? SessionBookingId { get; set; }
        public CreditTransactionType Type { get; set; }
        public int SessionsDelta { get; set; }
        public decimal HoursDelta { get; set; }
        public decimal MonetaryAmountSnapshot { get; set; }
        public int BalanceAfterSessions { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime OccurredAtUtc { get; set; }
    }
}
