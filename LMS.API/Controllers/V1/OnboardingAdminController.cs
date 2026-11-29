using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.Commands.Admin.AddOnboardingOption;
using LMS.Application.Features.Onboarding.Commands.Admin.AddOnboardingQuestion;
using LMS.Application.Features.Onboarding.Commands.Admin.DeleteOnboardingOption;
using LMS.Application.Features.Onboarding.Commands.Admin.DeleteOnboardingQuestion;
using LMS.Application.Features.Onboarding.Commands.Admin.UpdateOnboardingOption;
using LMS.Application.Features.Onboarding.Commands.Admin.UpdateOnboardingQuestion;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.Admin.GetInstructorOnboardingAnswersPagginated;
using LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswers;
using LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswersPagginated;
using LMS.Application.Features.Onboarding.Queries.GetOnboardingQuestions;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Manage the learner and instructor onboarding question sets, their answer options, and inspect onboarding submissions.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Onboarding.Base)]
    [Tags("Admin: Onboarding")]
    [RoleAuthorize]
    public class OnboardingAdminController : BaseController
    {
        /// <summary>
        /// Get student onboarding answers with pagination and optional search/question filters.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminAnswers)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<LearnerOnboardingSummaryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAnswers(
            [FromQuery] GetLearnerOnboardingAnswersPagginatedQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// List approved instructors with their onboarding completion status and answers.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminInstructorAnswers)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorOnboardingSummaryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetInstructorAnswers(
            [FromQuery] GetInstructorOnboardingAnswersPagginatedQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get onboarding answers submitted by a specific learner by learner ID.
        /// </summary>
        /// <param name="learnerId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminAnswersByLearnerId)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerOnboardingAnswersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAnswersByLearnerId(
            [FromRoute] Guid learnerId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLearnerOnboardingAnswersQuery { LearnerId = learnerId }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get onboarding answers submitted by a specific user by user ID.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminAnswersByUserId)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerOnboardingAnswersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAnswersByUserId(
            [FromRoute] Guid userId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLearnerOnboardingAnswersQuery { UserId = userId }, cancellationToken);
            return FromResult(result);
        }
        /// <summary>
        /// Get all onboarding questions, including inactive ones, optionally filtered by audience (0 = Learner, 1 = Instructor).
        /// </summary>
        /// <param name="audience"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminQuestions)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OnboardingQuestionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetQuestions(
            [FromQuery] OnboardingAudience? audience,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetOnboardingQuestionsQuery { Audience = audience }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create an onboarding question with its options.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Onboarding.AdminQuestions)]
        [RequirePermission(AdminPermission.OnboardingAdd)]
        [ProducesResponseType(typeof(ApiResponse<OnboardingQuestionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddQuestion([FromBody] AddOnboardingQuestionCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an onboarding question.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Onboarding.AdminQuestionById)]
        [RequirePermission(AdminPermission.OnboardingUpdate)]
        [ProducesResponseType(typeof(ApiResponse<OnboardingQuestionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateQuestion(
            [FromRoute] Guid id,
            [FromBody] UpdateOnboardingQuestionCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Delete an onboarding question.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Onboarding.AdminQuestionById)]
        [RequirePermission(AdminPermission.OnboardingDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteQuestion([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteOnboardingQuestionCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Add an option to an existing question.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Onboarding.AdminQuestionOptions)]
        [RequirePermission(AdminPermission.OnboardingAdd)]
        [ProducesResponseType(typeof(ApiResponse<OnboardingOptionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddOption(
            [FromRoute] Guid id,
            [FromBody] AddOnboardingOptionCommand command,
            CancellationToken cancellationToken)
        {
            command.QuestionId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an option.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Onboarding.AdminOptionById)]
        [RequirePermission(AdminPermission.OnboardingUpdate)]
        [ProducesResponseType(typeof(ApiResponse<OnboardingOptionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOption(
            [FromRoute] Guid id,
            [FromBody] UpdateOnboardingOptionCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Delete an option.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Onboarding.AdminOptionById)]
        [RequirePermission(AdminPermission.OnboardingDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOption([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteOnboardingOptionCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
