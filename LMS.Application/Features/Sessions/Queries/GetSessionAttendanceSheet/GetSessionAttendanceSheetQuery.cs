using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using MediatR;

namespace LMS.Application.Features.Sessions.Queries.GetSessionAttendanceSheet
{
    public class GetSessionAttendanceSheetQuery
        : IRequest<Result<SessionAttendanceSheetDto>>
    {
        public Guid SessionId { get; set; }
    }
}
