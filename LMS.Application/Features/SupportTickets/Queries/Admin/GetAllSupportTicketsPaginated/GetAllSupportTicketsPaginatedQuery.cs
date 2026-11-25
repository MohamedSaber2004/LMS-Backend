using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Queries.Admin.GetAllSupportTicketsPaginated
{
    public class GetAllSupportTicketsPaginatedQuery : IRequest<Result<PagginatedResult<SupportTicketSummaryDto>>>
    {
        public int PageNumber { get; set; } = PagginatedResult<SupportTicketSummaryDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<SupportTicketSummaryDto>.DefaultPageSize;
        public SupportTicketStatus? Status { get; set; }
        public SupportTicketPriority? Priority { get; set; }
        public SupportTicketCategory? Category { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public bool? OnlyUnassigned { get; set; }
        public string? RequesterRole { get; set; } // "Learner", "Instructor"
        public string? SearchTerm { get; set; }
    }
}
