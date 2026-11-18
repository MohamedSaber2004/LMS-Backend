using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerProfile.DTOs;
using LMS.Application.Features.LearnerProfile.Queries.GetMyInstructorDetails;
using LMS.Application.Features.LearnerProfile.Queries.GetMyInstructors;
using LMS.Application.Features.LearnerProfile.Queries.GetMyReviews;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// The learner's own history: reviews written on instructors, instructors with completed sessions,
    /// and a learner-scoped instructor page that combines the public card with the learner's history.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Profile.Base)]
    [Tags("Learner: Profile")]
    [Authorize]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerProfileController : BaseController
    {
        /// <summary>
        /// List the reviews the signed-in learner wrote on instructors, newest first. Optionally filtered
        /// to one instructor.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Profile.Reviews)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<MyReviewItemDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyReviews(
            [FromQuery] GetMyReviewsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// List the instructors the signed-in learner completed at least one session with, most recent first.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Profile.Instructors)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<LearnerInstructorSummaryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyInstructors(
            [FromQuery] GetMyInstructorsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// One instructor as seen from the signed-in learner's profile: the full instructor card plus the
        /// learner's stats, reviews and sessions with that instructor.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Profile.InstructorById)]
        [ProducesResponseType(typeof(ApiResponse<LearnerInstructorDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyInstructorDetails(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMyInstructorDetailsQuery { InstructorId = id },
                cancellationToken);
            return FromResult(result);
        }
    }
}
