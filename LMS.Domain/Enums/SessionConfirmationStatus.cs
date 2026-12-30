namespace LMS.Domain.Enums
{
    public enum SessionConfirmationStatus
    {
        Pending = 0,
        ConfirmedByLearner = 1,
        AutoConfirmed = 2,
        UnderReview = 3,
        Disputed = 4
    }
}
