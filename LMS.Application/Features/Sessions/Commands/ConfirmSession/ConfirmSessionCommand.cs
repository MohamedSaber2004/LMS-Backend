using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Sessions.Commands.ConfirmSession
{
    public class ConfirmSessionCommand : IRequest<Result<string>>
    {
        public Guid SessionId { get; set; }
    }
}
