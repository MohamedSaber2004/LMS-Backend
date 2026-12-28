using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Sessions.Queries.GetBookingQuote
{
    public class GetBookingQuoteQuery : IRequest<Result<BookingQuoteDto>>
    {
        public Guid InstructorId { get; set; }
        public DateTime StartsAtUtc { get; set; }
        public int DurationMinutes { get; set; }
        public SessionType Type { get; set; } = SessionType.OneToOne;
    }
}
