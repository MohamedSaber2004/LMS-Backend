using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Session : BaseEntity<Guid>
    {
        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        public string? Title { get; private set; }

        public SessionType Type { get; private set; }

        public DateTime StartsAtUtc { get; private set; }

        public DateTime EndsAtUtc { get; private set; }

        public SessionStatus Status { get; private set; }

        public decimal Price { get; private set; }
        public int DurationMinutes { get; private set; } = 60;
        public int Credits => (int)Math.Ceiling(DurationMinutes / 30m);
        public bool IsTrial { get; private set; }
        public bool IsPaid { get; private set; }
        public DateTime? PaidAtUtc { get; private set; }
        public decimal HourlyRateSnapshot { get; private set; }
        public decimal CommissionRateSnapshot { get; private set; }

        public int SeatCapacity { get; private set; }

        public int SeatsBooked { get; private set; }

        public Guid? CancelledByUserId { get; private set; }
        public string? CancelReason { get; private set; }
        public DateTime? CancelledAt { get; private set; }
        public SessionConfirmationStatus ConfirmationStatus { get; private set; } = SessionConfirmationStatus.Pending;
        public DateTime? ConfirmedAtUtc { get; private set; }
        public Guid? ConfirmedByUserId { get; private set; }

        public virtual ICollection<SessionBooking> Bookings { get; private set; } = new List<SessionBooking>();
        public virtual ICollection<SessionAttendance> Attendances { get; private set; } = new List<SessionAttendance>();
        public virtual ICollection<RescheduleRequest> RescheduleRequests { get; private set; } = new List<RescheduleRequest>();
        public virtual LiveRoom? LiveRoom { get; private set; }

        public static Session Create(
            Guid instructorId,
            SessionType type,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            decimal price,
            string? title = null,
            int seatCapacity = 1,
            int durationMinutes = 60,
            bool isTrial = false,
            decimal hourlyRateSnapshot = 0m,
            decimal commissionRateSnapshot = 0m,
            bool isPaid = false)
        {
            return new Session
            {
                InstructorId = instructorId,
                Type = type,
                StartsAtUtc = startsAtUtc,
                EndsAtUtc = endsAtUtc,
                Price = price,
                Title = title,
                SeatCapacity = type == SessionType.OneToOne ? 1 : seatCapacity,
                Status = SessionStatus.Confirmed,
                SeatsBooked = 0,
                DurationMinutes = durationMinutes,
                IsTrial = isTrial,
                IsPaid = isTrial || isPaid,
                PaidAtUtc = (isTrial || isPaid) ? AppNow : null,
                HourlyRateSnapshot = hourlyRateSnapshot,
                CommissionRateSnapshot = commissionRateSnapshot
            };
        }

        public void MarkPaid(DateTime paidAtUtc)
        {
            IsPaid = true;
            PaidAtUtc = paidAtUtc;
        }

        public void Complete()
        {
            Status = SessionStatus.Completed;
        }

        public void MarkNoShow()
        {
            Status = SessionStatus.NoShow;
        }

        public void Cancel(Guid? cancelledByUserId, string? reason)
        {
            Status = SessionStatus.Cancelled;
            CancelledByUserId = cancelledByUserId;
            CancelReason = reason;
            CancelledAt = AppNow;
        }

        public void ConfirmByLearner(Guid learnerUserId)
        {
            ConfirmationStatus = SessionConfirmationStatus.ConfirmedByLearner;
            ConfirmedByUserId = learnerUserId;
            ConfirmedAtUtc = AppNow;
        }

        public void AutoConfirm()
        {
            ConfirmationStatus = SessionConfirmationStatus.AutoConfirmed;
            ConfirmedAtUtc = AppNow;
        }

        public void MarkUnderReview()
        {
            ConfirmationStatus = SessionConfirmationStatus.UnderReview;
        }

        public void MoveTo(DateTime startsAtUtc, DateTime endsAtUtc)
        {
            StartsAtUtc = startsAtUtc;
            EndsAtUtc = endsAtUtc;
        }

        public void ReserveSeat()
        {
            SeatsBooked++;
        }

        public void ReleaseSeat()
        {
            SeatsBooked = SeatsBooked > 0 ? SeatsBooked - 1 : 0;
        }

        public bool HasSeatAvailable()
        {
            return SeatsBooked < SeatCapacity;
        }

        public bool Overlaps(DateTime startsAtUtc, DateTime endsAtUtc)
        {
            return StartsAtUtc < endsAtUtc && EndsAtUtc > startsAtUtc;
        }
    }
}
