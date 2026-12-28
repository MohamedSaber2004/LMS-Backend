namespace LMS.Domain.Enums
{
    public enum CreditTransactionType
    {
        Purchase = 1,
        BookingDeduction = 2,
        CancellationRefund = 3,
        Expiration = 4,
        AdminAdjustment = 5,
        AutoRenewGrant = 6
    }
}
