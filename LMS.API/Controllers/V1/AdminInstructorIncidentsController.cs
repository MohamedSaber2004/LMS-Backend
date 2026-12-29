using Asp.Versioning;
using LMS.API.Filters;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.Commands.ReviewInstructorIncident;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Application.Features.InstructorIncidents.Queries.GetInstructorIncidents;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of instructor incidents (late cancellations and no-shows).
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/instructor-incidents")]
    [Tags("Admin: Instructor incidents")]
    [RoleAuthorize]
    public class AdminInstructorIncidentsController : BaseController
    {
        [HttpGet]
        [RequirePermission(AdminPermission.TeachersRead)]
        [ProducesResponseType(typeof(ApiResponse<List<InstructorIncidentDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? instructorId,
            [FromQuery] InstructorIncidentType? type,
            [FromQuery] InstructorIncidentAction? action,
            [FromQuery] bool? isExcused,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorIncidentsQuery
            {
                InstructorId = instructorId,
                Type = type,
                Action = action,
                IsExcused = isExcused
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpPut("{id:guid}/review")]
        [RequirePermission(AdminPermission.TeachersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<InstructorIncidentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Review(
            Guid id,
            [FromBody] ReviewInstructorIncidentCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
