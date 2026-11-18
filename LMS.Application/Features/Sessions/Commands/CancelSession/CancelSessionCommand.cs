using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using MediatR;

namespace LMS.Application.Features.Sessions.Commands.CancelSession
{
    public class CancelSessionCommand : IRequest<Result<SessionDto>>
    {
        public Guid Id { get; set; }

        public string? Reason { get; set; }
    }
}
