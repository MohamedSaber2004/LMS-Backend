using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Application.Features.InstructorIncidents.Queries.GetInstructorIncidents;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Read-only access to the authenticated instructor's own incidents (late cancellations and no-shows).
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/teacher/incidents")]
    [Tags("Teacher: Incidents")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherIncidentsController : BaseController
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public TeacherIncidentsController(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<InstructorIncidentDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            var instructorId = await _context.Instructors
                .Where(i => i.UserId == userId)
                .Select(i => (Guid?)i.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new ForbiddenException($"Instructor profile missing for user {userId}.");

            var result = await Mediator.Send(new GetInstructorIncidentsQuery
            {
                InstructorId = instructorId
            }, cancellationToken);

            return FromResult(result);
        }
    }
}
