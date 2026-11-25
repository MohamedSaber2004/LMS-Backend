using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Queries.Admin.GetSupportTicketsKpi
{
    public class GetSupportTicketsKpiQuery : IRequest<Result<SupportTicketKpiDto>>
    {
    }
}
