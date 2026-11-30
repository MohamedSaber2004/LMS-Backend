using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorProfile.DTOs;
using LMS.Application.Features.InstructorProfile.Queries.GetTeacherLearnerProfile;
using LMS.Application.Features.InstructorProfile.Queries.GetTeacherLearners;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.Teacher.GetLearnerOnboardingAnswersForTeacher;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Teacher management of assigned students and learners.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Students.Base)]
    [Tags("Teacher: Students")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherStudentsController : BaseController
    {
        /// <summary>
        /// List students who have booked sessions or purchased packages with the calling teacher.
        /// </summary>
        [HttpGet(ApiRoutes.Teacher.Students.GetAll)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<TeacherLearnerItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyStudents([FromQuery] GetTeacherLearnersQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the onboarding answers a learner of this teacher submitted, for the learner profile page.
        /// </summary>
        /// <param name="learnerId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Teacher.Students.OnboardingAnswers)]
        [ProducesResponseType(typeof(ApiResponse<LearnerOnboardingAnswersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLearnerOnboardingAnswers(
            [FromRoute] Guid learnerId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetLearnerOnboardingAnswersForTeacherQuery { LearnerId = learnerId },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the full profile of a learner of this teacher: identity, picture, country, session/package stats and onboarding answers.
        /// </summary>
        /// <param name="learnerId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Teacher.Students.Profile)]
        [ProducesResponseType(typeof(ApiResponse<TeacherLearnerProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLearnerProfile(
            [FromRoute] Guid learnerId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetTeacherLearnerProfileQuery { LearnerId = learnerId },
                cancellationToken);
            return FromResult(result);
        }
    }
}
