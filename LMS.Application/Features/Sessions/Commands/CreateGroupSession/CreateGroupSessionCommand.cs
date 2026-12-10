using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Sessions.Commands.CreateGroupSession
{
    public class CreateGroupSessionCommand : IRequest<Result<SessionDto>>
    {
        public string? Title { get; set; }
        public DateTime? StartsAtUtc { get; set; }
        public AcademicSessionDuration DurationMinutes { get; set; } = AcademicSessionDuration.Session50Min;
        public int? SeatCapacity { get; set; }
    }
}
