namespace LMS.Application.Features.Sessions.DTOs
{
    /// <summary>
    /// One dated window the learner can actually book: the part of an open availability row where a
    /// session of the requested duration starts clear of every live booking and its break buffer.
    /// Any start time with StartsAtUtc &lt;= start and start + duration &lt;= EndsAtUtc is accepted.
    /// </summary>
    public class BookableSlotDto
    {
        public Guid AvailabilityInstanceId { get; set; }

        public DateOnly Date { get; set; }

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public DateTime? LocalStartsAt { get; set; }

        public DateTime? LocalEndsAt { get; set; }

        public DateOnly? LocalDate { get; set; }

        public string? TimeZoneId { get; set; }
    }
}
