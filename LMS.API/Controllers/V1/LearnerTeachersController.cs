using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.GetInstructorDetailsForLearner;
using LMS.Application.Features.Onboarding.Queries.GetInstructorReviews;
using LMS.Application.Features.Onboarding.Queries.GetInstructorsForLearner;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Features.Sessions.Queries.GetBookableSlots;
using LMS.Application.Features.Sessions.Queries.GetTeacherScheduleSegments;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// Student API for searching teachers, viewing teacher public profiles, and exploring availability schedules with timezone sync.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Teachers.Base)]
    [Tags("Learner: Teachers")]
    public class LearnerTeachersController : BaseController
    {
        /// <summary>
        /// [Student] Search and filter teachers (by name, email, or specialization, language, native speaker status, rating ranking Top 5/10, price range, etc.).
        /// Guests cannot search the teacher catalog until they register as a student.
        /// When Day is sent, each card lists only that day's availability windows; otherwise the full weekly template is returned.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Teachers.GetAll)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorCardDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll([FromQuery] GetInstructorsForLearnerQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// View detailed public profile of a teacher for landing page and mobile app.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Teachers.GetById)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<InstructorCardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorDetailsForLearnerQuery { InstructorId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// View the teacher's student reviews, newest first.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Teachers.Reviews)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorReviewDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReviews(
            [FromRoute] Guid id,
            [FromQuery] int pageNumber = PagginatedResult<InstructorReviewDto>.DefaultPageNumber,
            [FromQuery] int pageSize = PagginatedResult<InstructorReviewDto>.DefaultPageSize,
            CancellationToken cancellationToken = default)
        {
            var query = new GetInstructorReviewsQuery
            {
                InstructorId = id,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// View the teacher's bookable windows. Every value is the plain stored instant; the client renders
        /// it in the viewer's own zone.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Teachers.Schedule)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<BookableSlotDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSchedule(
            [FromRoute] Guid id,
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            CancellationToken cancellationToken)
        {
            var query = new GetBookableSlotsQuery
            {
                InstructorId = id,
                From = from,
                To = to
            };
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Split the teacher's open availability windows, day by day, into booked and free segments.
        /// A booked segment spans the confirmed session plus its break buffer. Closed windows are not
        /// returned, every value is the plain stored instant, and the caller's time zone id is sent in
        /// the timezoneid response header.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Teachers.ScheduleSegments)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<TeacherScheduleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetScheduleSegments(
            [FromRoute] Guid id,
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            CancellationToken cancellationToken)
        {
            var query = new GetTeacherScheduleSegmentsQuery
            {
                InstructorId = id,
                From = from,
                To = to
            };
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }
    }
}

