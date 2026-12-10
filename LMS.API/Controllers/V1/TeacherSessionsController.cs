using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.Commands.CreateGroupSession;
using LMS.Application.Features.Sessions.Commands.RateLearner;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Instructor-only session actions: rating the learners who attended a completed session.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Sessions.Base)]
    [Tags("Teacher: Sessions")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherSessionsController : BaseController
    {
        /// <summary>
        /// Announce/create a new group session as an instructor so learners can join it.
        /// </summary>
        [HttpPost(ApiRoutes.Teacher.Sessions.CreateGroup)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateGroupSession(
            [FromBody] CreateGroupSessionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Submit a 1-5 star rating for one learner in a completed session. In a group session the learner
        /// identifier is required; in a one-to-one session the single attendee is rated.
        /// </summary>
        [HttpPost(ApiRoutes.Teacher.Sessions.RateLearner)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RateLearner(
            [FromRoute] Guid id,
            [FromBody] RateLearnerCommand command,
            CancellationToken cancellationToken)
        {
            command.SessionId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
