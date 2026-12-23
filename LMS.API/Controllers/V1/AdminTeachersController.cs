using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorProfile.Commands.BanInstructor;
using LMS.Application.Features.InstructorProfile.Commands.DeleteTeacherReview;
using LMS.Application.Features.InstructorProfile.Commands.ToggleInstructorStatus;
using LMS.Application.Features.InstructorProfile.Commands.UnbanInstructor;
using LMS.Application.Features.InstructorProfile.DTOs;
using LMS.Application.Features.InstructorProfile.Queries.GetAdminTeacherById;
using LMS.Application.Features.InstructorProfile.Queries.GetAdminTeachers;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.GetInstructorReviews;
using LMS.Application.Features.Wallet.DTOs;
using LMS.Application.Features.Wallet.Queries.GetAdminTeacherWallet;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin directory of approved teachers: search and filter the roster, toggle a teacher active, and read a teacher wallet balance.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Teachers.Base)]
    [Tags("Admin: Teachers & Pricing")]
    [RoleAuthorize]
    public class AdminTeachersController : BaseController
    {
        /// <summary>
        /// List approved instructors on the platform with search and status filters.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Teachers.GetAll)]
        [RequirePermission(AdminPermission.TeachersRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<AdminTeacherListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] GetAdminTeachersQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// View one teacher's full admin record: profile, credentials, pricing, review flags and application outcome.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Teachers.GetById)]
        [RequirePermission(AdminPermission.TeachersRead)]
        [ProducesResponseType(typeof(ApiResponse<AdminTeacherDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminTeacherByIdQuery { InstructorId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Activate or deactivate a teacher's account.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Teachers.ToggleStatus)]
        [RequirePermission(AdminPermission.TeachersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleStatus([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new ToggleInstructorStatusCommand { InstructorId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Ban a teacher for the duration configured in the instructor ban policy, deactivate the
        /// account, and let the automatic lift restore it when the ban expires.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Teachers.Ban)]
        [RequirePermission(AdminPermission.InstructorBanUpdate)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Ban(
            [FromRoute] Guid id,
            [FromBody] BanInstructorCommand command,
            CancellationToken cancellationToken)
        {
            command.InstructorId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Lift an instructor's ban immediately and reactivate the account, without waiting for the
        /// automatic lift at the stored ban deadline.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Teachers.Unban)]
        [RequirePermission(AdminPermission.InstructorBanUpdate)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Unban([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new UnbanInstructorCommand { InstructorId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// View teacher wallet balance, pending balance, and total earnings.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Teachers.Wallet)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<TeacherWalletSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTeacherWallet([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminTeacherWalletQuery { InstructorId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// List a teacher's student reviews, newest first.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Teachers.Reviews)]
        [RequirePermission(AdminPermission.TeachersRead)]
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
        /// Delete a specific review written for a teacher and recalculate the teacher's rating summary.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.Teachers.DeleteReview)]
        [RequirePermission(AdminPermission.TeachersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteReview(
            [FromRoute] Guid id,
            [FromRoute] Guid reviewId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new DeleteTeacherReviewCommand { InstructorId = id, ReviewId = reviewId },
                cancellationToken);
            return FromResult(result);
        }

    }
}

