using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wishlist.Commands.AddToWishlist;
using LMS.Application.Features.Wishlist.Commands.RemoveFromWishlist;
using LMS.Application.Features.Wishlist.DTOs;
using LMS.Application.Features.Wishlist.Queries.GetMyWishlist;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// Student management of the instructors they saved to their wishlist.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Wishlist.Base)]
    [Tags("Learner: Wishlist")]
    [Authorize]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerWishlistController : BaseController
    {
        /// <summary>
        /// List the instructors saved in the calling student's wishlist, newest first.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<WishlistInstructorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyWishlist(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMyWishlistQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Add an instructor to the calling student's wishlist.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Learner.Wishlist.ByInstructor)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddToWishlist(
            [FromRoute] Guid instructorId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new AddToWishlistCommand { InstructorId = instructorId },
                cancellationToken);

            return FromResult(result);
        }

        /// <summary>
        /// Remove an instructor from the calling student's wishlist.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Learner.Wishlist.ByInstructor)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFromWishlist(
            [FromRoute] Guid instructorId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new RemoveFromWishlistCommand { InstructorId = instructorId },
                cancellationToken);

            return FromResult(result);
        }
    }
}
