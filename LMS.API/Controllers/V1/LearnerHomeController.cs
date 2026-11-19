using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Home.Commands.UpdateLearnerBudget;
using LMS.Application.Features.Home.DTOs;
using LMS.Application.Features.Home.Queries.GetLearnerHome;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// One aggregated call that feeds the learner home screen: header, wallet and active subscription,
    /// next sessions, attention items, continue-watching courses, discovery instructors filtered by the
    /// learner's budget, group sessions, and the course catalog. Every write the screen offers is listed
    /// under <c>actions</c> with its HTTP method and URL template.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Home.Base)]
    [Tags("Learner: Home")]
    [Authorize]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerHomeController : BaseController
    {
        /// <summary>
        /// Get everything the home screen renders in one response. Limits are fixed: 5 upcoming sessions
        /// (one hero + 4 later), 5 attention items per kind, 5 continue-watching courses, 8 instructors,
        /// 5 group sessions and 5 catalog courses. Pass <c>maxPrice</c> to override the saved discovery
        /// budget for this response only; omit it to use the learner's saved budget.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Learner.Home.GetAll)]
        [ProducesResponseType(typeof(ApiResponse<LearnerHomeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get(
            [FromQuery] GetLearnerHomeQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);

            if (result.Data is not null)
            {
                result.Data.Actions = BuildActions();
            }

            return FromResult(result);
        }

        /// <summary>
        /// Save the learner's discovery budget used to filter the home instructors section.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Learner.Home.Budget)]
        [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateBudget(
            [FromBody] UpdateLearnerBudgetCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        private static Dictionary<string, HomeActionDto> BuildActions() => new()
        {
            ["getSession"] = Action("GET", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.GetById, "sessionId")),
            ["bookSession"] = Action("POST", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.GetAllPagginated)),
            ["cancelSession"] = Action("POST", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.Cancel, "sessionId")),
            ["requestReschedule"] = Action("POST", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.Reschedule, "sessionId")),
            ["joinLiveClass"] = Action("POST", Route(ApiRoutes.LiveClasses.Base, ApiRoutes.LiveClasses.Join, "sessionId")),
            ["joinGroupSession"] = Action("POST", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.JoinGroup, "sessionId")),
            ["rateSession"] = Action("POST", Route(ApiRoutes.Learner.Sessions.Base, ApiRoutes.Learner.Sessions.Rate, "sessionId")),
            ["approveRescheduleRequest"] = Action("POST", Route(ApiRoutes.RescheduleRequests.Base, ApiRoutes.RescheduleRequests.Approve, "requestId")),
            ["declineRescheduleRequest"] = Action("POST", Route(ApiRoutes.RescheduleRequests.Base, ApiRoutes.RescheduleRequests.Decline, "requestId")),
            ["withdrawRescheduleRequest"] = Action("POST", Route(ApiRoutes.Learner.RescheduleRequests.Base, ApiRoutes.Learner.RescheduleRequests.Withdraw, "requestId")),
            ["updateLessonProgress"] = Action("PUT", Route(ApiRoutes.Courses.Base, ApiRoutes.Courses.LessonProgress, "lessonId")),
            ["enrollCourse"] = Action("POST", Route(ApiRoutes.Courses.Base, ApiRoutes.Courses.Enroll, "courseId")),
            ["updateDiscoveryBudget"] = Action("PUT", Route(ApiRoutes.Learner.Home.Base, ApiRoutes.Learner.Home.Budget)),
            ["myBookings"] = Action("GET", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.MyBookingsPagginated)),
            ["wallet"] = Action("GET", Route(ApiRoutes.Learner.Packages.Base, ApiRoutes.Learner.Packages.Wallet)),
            ["mySubscriptions"] = Action("GET", Route(ApiRoutes.Learner.Subscriptions.Base, ApiRoutes.Learner.Subscriptions.My)),
            ["myCourses"] = Action("GET", Route(ApiRoutes.Courses.Base, ApiRoutes.Courses.MyCourses)),
            ["browseInstructors"] = Action("GET", Route(ApiRoutes.Onboarding.Base, ApiRoutes.Onboarding.Instructors)),
            ["browseGroupSessions"] = Action("GET", Route(ApiRoutes.Sessions.Base, ApiRoutes.Sessions.Group)),
            ["browseCourses"] = Action("GET", Route(ApiRoutes.Courses.Base, ApiRoutes.Courses.Pagginated)),
            ["browseCourseCategories"] = Action("GET", Route(ApiRoutes.Courses.Base, ApiRoutes.Courses.Categories))
        };

        private static HomeActionDto Action(string method, string url) => new()
        {
            Method = method,
            Url = url
        };

        private static string Route(string baseRoute, string route, string? parameterName = null)
        {
            var url = $"/{baseRoute}/{route}"
                .TrimEnd('/')
                .Replace("{version:apiVersion}", "1", StringComparison.Ordinal);

            if (parameterName is null)
            {
                return url;
            }

            return url
                .Replace("{id:guid}", $"{{{parameterName}}}", StringComparison.Ordinal)
                .Replace("{sessionId:guid}", $"{{{parameterName}}}", StringComparison.Ordinal);
        }
    }
}
