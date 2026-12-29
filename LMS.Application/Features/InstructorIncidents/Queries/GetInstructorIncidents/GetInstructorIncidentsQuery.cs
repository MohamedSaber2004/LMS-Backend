using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.InstructorIncidents.Queries.GetInstructorIncidents
{
    public class GetInstructorIncidentsQuery : IRequest<Result<List<InstructorIncidentDto>>>
    {
        public Guid? InstructorId { get; set; }
        public InstructorIncidentType? Type { get; set; }
        public InstructorIncidentAction? Action { get; set; }
        public bool? IsExcused { get; set; }
    }
}
