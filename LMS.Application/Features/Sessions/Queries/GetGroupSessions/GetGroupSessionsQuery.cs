using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Sessions.Queries.GetGroupSessions
{
    public class GetGroupSessionsQuery
        : IRequest<Result<PagginatedResult<SessionDto>>>
    {
        public GetGroupSessionsQuery() { }

        public Guid? InstructorId { get; set; }

        public SessionTab Tab { get; set; } = SessionTab.Upcoming;

        public int PageNumber { get; set; } = PagginatedResult<SessionDto>.DefaultPageNumber;

        public int PageSize { get; set; } = PagginatedResult<SessionDto>.DefaultPageSize;
    }
}
