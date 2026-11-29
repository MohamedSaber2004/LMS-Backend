using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.Commands.SubmitOnboardingAnswers;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.GetActiveOnboardingQuestions;
using LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus;
using LMS.Application.Features.Onboarding.Queries.GetMyOnboardingAnswers;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor]
    /// Instructor onboarding wizard shown on mobile and dashboard after approval.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Onboarding.Base)]
    [Tags("Teacher: Onboarding")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class InstructorOnboardingController : BaseController
    {
        /// <summary>
        /// Get the active onboarding questions for instructors.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Teacher.Onboarding.Questions)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OnboardingQuestionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetQuestions(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetActiveOnboardingQuestionsQuery { Audience = OnboardingAudience.Instructor },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Submit (or update) the instructor's onboarding answers.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Teacher.Onboarding.Answers)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> SubmitAnswers(
            [FromBody] SubmitOnboardingAnswersCommand command,
            CancellationToken cancellationToken)
        {
            command.Audience = OnboardingAudience.Instructor;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the instructor's saved onboarding answers.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Teacher.Onboarding.MyAnswers)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OnboardingAnswerGroupDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyAnswers(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMyOnboardingAnswersQuery { Audience = OnboardingAudience.Instructor },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Completion status used by mobile/dashboard to decide whether to show the wizard.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Teacher.Onboarding.Status)]
        [ProducesResponseType(typeof(ApiResponse<InstructorOnboardingStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorOnboardingStatusQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
