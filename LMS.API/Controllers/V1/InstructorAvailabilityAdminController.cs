using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Availability.Commands.Admin.AddAvailabilitySlot;
using LMS.Application.Features.Availability.Commands.Admin.DeleteAvailabilitySlot;
using LMS.Application.Features.Availability.Commands.Admin.EditAvailabilitySlot;
using LMS.Application.Features.Availability.Commands.SetAvailabilityDay;
using LMS.Application.Features.Availability.Commands.SetAvailabilityWindow;
using LMS.Application.Features.Availability.Commands.SetTeacherVacationMode;
using LMS.Application.Features.Availability.DTOs;
using LMS.Application.Features.Availability.Queries.GetInstructorAvailabilityPagginated;
using LMS.Application.Features.Availability.Queries.GetMyAvailability;
using LMS.Application.Features.Availability.Queries.GetMyAvailabilityCalendar;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Cross-instructor availability oversight, calendar management and weekly slot management on behalf of any instructor.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.InstructorAvailability.Base)]
    [Tags("Admin: Availability")]
    [RoleAuthorize]
    public class InstructorAvailabilityAdminController : BaseController
    {
        /// <summary>
        /// Get availability slots with pagination, optionally filtered by instructor and day.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.InstructorAvailability.GetAllPagginated)]
        [RequirePermission(AdminPermission.InstructorAvailabilityRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorAvailabilityRowDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAllPagginated(
            [FromQuery] GetInstructorAvailabilityPagginatedQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get an instructor's weekly slots, derived time zone and vacation mode.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.InstructorAvailability.ByInstructorId)]
        [RequirePermission(AdminPermission.InstructorAvailabilityRead)]
        [ProducesResponseType(typeof(ApiResponse<MyAvailabilityDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructorAvailability(
            [FromRoute] Guid instructorId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMyAvailabilityQuery { InstructorId = instructorId }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the dated availability calendar of an instructor for a local date range:
        /// which days are open, blocked or already booked, with UTC instants of every window.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.InstructorAvailability.CalendarByInstructor)]
        [RequirePermission(AdminPermission.InstructorAvailabilityRead)]
        [ProducesResponseType(typeof(ApiResponse<AvailabilityCalendarDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructorCalendar(
            [FromRoute] Guid instructorId,
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMyAvailabilityCalendarQuery { InstructorId = instructorId, From = from, To = to },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Add a recurring weekly availability slot for an instructor.
        /// Times are stored as the instructor's own local wall-clock values.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.InstructorAvailability.Slots)]
        [RequirePermission(AdminPermission.InstructorAvailabilityAdd)]
        [ProducesResponseType(typeof(ApiResponse<AvailabilitySlotDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddSlot(
            [FromRoute] Guid instructorId,
            [FromBody] AddAvailabilitySlotCommand command,
            CancellationToken cancellationToken)
        {
            command.InstructorId = instructorId;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an availability slot. The slot stays on the same instructor.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.SlotById)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<AvailabilitySlotDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditSlot(
            [FromRoute] Guid id,
            [FromBody] EditAvailabilitySlotCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an availability slot for a specific instructor.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.SlotByInstructorAndId)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<AvailabilitySlotDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditSlotForInstructor(
            [FromRoute] Guid instructorId,
            [FromRoute] Guid id,
            [FromBody] EditAvailabilitySlotCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete an availability slot.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.InstructorAvailability.SlotById)]
        [RequirePermission(AdminPermission.InstructorAvailabilityDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSlot([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteAvailabilitySlotCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete an availability slot for a specific instructor.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.InstructorAvailability.SlotByInstructorAndId)]
        [RequirePermission(AdminPermission.InstructorAvailabilityDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSlotForInstructor(
            [FromRoute] Guid instructorId,
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteAvailabilitySlotCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Open or block one dated day of an instructor's calendar.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.CalendarDayByInstructor)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetDay(
            [FromRoute] Guid instructorId,
            [FromBody] SetAvailabilityDayCommand command,
            CancellationToken cancellationToken)
        {
            command.InstructorId = instructorId;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Open or block one dated availability window of an instructor.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.CalendarWindowByInstructor)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetWindowForInstructor(
            [FromRoute] Guid instructorId,
            [FromBody] SetAvailabilityWindowCommand command,
            CancellationToken cancellationToken)
        {
            command.InstructorId = instructorId;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Open or block one dated availability window by its window ID.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.CalendarWindow)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetWindow(
            [FromBody] SetAvailabilityWindowCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Enable or disable vacation mode for an instructor.
        /// Automatically checks for conflicting sessions, returns a conflict flag/summary, and triggers background processing via Hangfire.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.InstructorAvailability.VacationModeByInstructor)]
        [RequirePermission(AdminPermission.InstructorAvailabilityUpdate)]
        [ProducesResponseType(typeof(ApiResponse<TeacherVacationModeResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetVacationMode(
            [FromRoute] Guid instructorId,
            [FromBody] SetTeacherVacationModeCommand command,
            CancellationToken cancellationToken)
        {
            command.InstructorId = instructorId;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
