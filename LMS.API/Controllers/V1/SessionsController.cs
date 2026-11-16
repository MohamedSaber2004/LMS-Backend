using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.Commands.ApproveReschedule;
using LMS.Application.Features.Sessions.Commands.CancelSession;
using LMS.Application.Features.Sessions.Commands.CreateBooking;
using LMS.Application.Features.Sessions.Commands.JoinGroupSession;
using LMS.Application.Features.Sessions.Commands.PaySession;
using LMS.Application.Features.Sessions.Commands.PublishGroupSession;
using LMS.Application.Features.Sessions.Commands.RequestReschedule;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Features.Sessions.Queries.GetBookableSlots;
using LMS.Application.Features.Sessions.Queries.GetGroupSessions;
using LMS.Application.Features.Sessions.Queries.GetMyBookings;
using LMS.Application.Features.Sessions.Queries.GetMySessions;
using LMS.Application.Features.Sessions.Queries.GetSessionById;
using LMS.Application.Features.Sessions.Queries.GetSessionParticipants;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor and Learner]
    /// Sessions and bookings. The caller is never asked who they are: an instructor gets their own
    /// teaching list, a learner gets the sessions they hold a seat on, and every write re-checks that
    /// the caller really is the teacher or one of the learners of that session.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Sessions.Base)]
    [Authorize]
    [RoleAuthorize(UserType.Instructor, UserType.Learner)]
    public class SessionsController : BaseController
    {
        /// <summary>
        /// List the signed-in user's sessions (for an instructor: teaching sessions; for a learner: booked sessions).
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Sessions.GetAllPagginated)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<SessionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMine(
            [FromQuery] GetMySessionsQuery query,
            CancellationToken cancellationToken)
        {
            if (User.IsInRole(UserType.Learner.ToString()) && !User.IsInRole(UserType.Instructor.ToString()))
            {
                var learnerResult = await Mediator.Send(new GetMyBookingsQuery
                {
                    PageNumber = query.PageNumber,
                    PageSize = query.PageSize,
                    Tab = query.Tab
                }, cancellationToken);
                return FromResult(learnerResult);
            }

            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// List the signed-in learner's bookings.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Sessions.MyBookingsPagginated)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<SessionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyBookings(
            [FromQuery] GetMyBookingsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// The dated windows of one instructor that a learner can still book, for the requested lesson
        /// duration. Every window is the plain stored UTC instant — no client time zone is applied — and
        /// Date is the instructor's own local day. Each window already clears the same checks the booking
        /// makes: instructor and learner clashes, the break buffer and elapsed time.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Sessions.BookableSlots)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<BookableSlotDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetBookableSlots(
            [FromQuery] GetBookableSlotsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Book one instructor's window by sending the exact start instant. The backend checks that
        /// instant sits inside that instructor's open availability and clashes with nothing, snapshots
        /// its times onto the session, and books the seat straight away — the instructor is never asked to accept.
        /// The backend also decides the billing: while the student has never taken a lesson this booking is the free
        /// trial and is ready to join immediately; otherwise the lesson hours (1.0 for 50m, 0.5 for 25m) must already
        /// be in the student's active plan wallet and the booking stays unpaid until they pay, and an unpaid booking
        /// releases its slot the moment its start time passes.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.GetAllPagginated)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Book(
            [FromBody] CreateBookingCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get one session with its roster and its reschedule requests.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Sessions.GetById)]
        [ProducesResponseType(typeof(ApiResponse<SessionDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSessionByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Pay an unpaid booking: deducts the lesson hours from the active plan wallet, confirms the
        /// session, and holds the instructor's net share plus the platform commission in the teacher wallet until
        /// the session ends. Paying is what unlocks the live room for both sides.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.Pay)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Pay([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new PaySessionCommand { SessionId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Cancel the session as its instructor, or give up the seat as a learner. Each side has its own
        /// lock before the start.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.Cancel)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(
            [FromRoute] Guid id,
            [FromBody] CancelSessionCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Confirm attendance by the learner for a session that has happened. Money is no longer moved here:
        /// it was held at payment and is released to the teacher when the session ends.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.ConfirmAttendance)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ConfirmAttendance(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new LMS.Application.Features.Sessions.Commands.ConfirmAttendance.ConfirmAttendanceCommand { SessionId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Propose a new window for a session. Nothing moves until the other side answers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.Reschedule)]
        [ProducesResponseType(typeof(ApiResponse<RescheduleRequestDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Reschedule(
            [FromRoute] Guid id,
            [FromBody] RequestRescheduleCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the participants list and attendance records for a session taught by the calling instructor.
        /// </summary>
        [HttpGet(ApiRoutes.Sessions.Participants)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<SessionParticipantDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetParticipants(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSessionParticipantsQuery { SessionId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] List group sessions published by instructors. Every row carries the topic title, the
        /// instructor, the window, SeatCapacity and SeatsBooked, so the remaining seats are SeatsBooked away
        /// from full, plus the caller's own seat state when they already hold one.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Sessions.Group)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<SessionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetGroupSessions(
            [FromQuery] GetGroupSessionsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Teacher] Publish a group session: a topic, the exact start instant and the number of seats. The
        /// window does not have to sit inside the teacher's weekly availability, but it must be in the future
        /// and must clash with none of the teacher's own sessions. Learners take seats from it and pay per seat.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.Group)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PublishGroupSession(
            [FromBody] PublishGroupSessionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Take a seat in a published group session. The seat is unpaid, so the lesson hours are still
        /// in the plan wallet until the pay endpoint is called; paying is what unlocks the live class for that seat.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Sessions.JoinGroup)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<SessionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> JoinGroupSession(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new JoinGroupSessionCommand { SessionId = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
