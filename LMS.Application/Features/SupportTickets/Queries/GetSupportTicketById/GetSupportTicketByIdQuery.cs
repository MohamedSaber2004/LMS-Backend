using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Queries.GetSupportTicketById
{
    public class GetSupportTicketByIdQuery : IRequest<Result<SupportTicketDetailDto>>
    {
        public Guid Id { get; set; }

        public GetSupportTicketByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
