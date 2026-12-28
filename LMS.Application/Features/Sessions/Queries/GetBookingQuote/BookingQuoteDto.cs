namespace LMS.Application.Features.Sessions.Queries.GetBookingQuote
{
    public class BookingQuoteDto
    {
        public bool IsFreeTrial { get; set; }
        public int RequiredCredits { get; set; }
        public decimal RequiredHours { get; set; }
        public decimal EstimatedPrice { get; set; }
        public Guid? SelectedPackageId { get; set; }
        public string? SelectedPackageName { get; set; }
        public int BalanceBefore { get; set; }
        public int BalanceAfter { get; set; }
        public bool CanBook { get; set; }
        public string? BlockingReason { get; set; }
        public DateTimeOffset StartsAtLocal { get; set; }
        public DateTimeOffset EndsAtLocal { get; set; }
    }
}
