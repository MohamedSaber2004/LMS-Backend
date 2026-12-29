using System.Text.Json.Serialization;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.InstructorIncidents.Commands.ReviewInstructorIncident
{
    public class ReviewInstructorIncidentCommand : IRequest<Result<InstructorIncidentDto>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public InstructorIncidentAction Action { get; set; }
        public string? AdminNotes { get; set; }
    }
}
