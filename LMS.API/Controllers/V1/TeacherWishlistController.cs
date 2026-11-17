using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wishlist.DTOs;
using LMS.Application.Features.Wishlist.Queries.GetInstructorWishlist;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Teachers can see which students saved them to a wishlist.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Wishlist.Base)]
    [Tags("Teacher: Wishlist")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherWishlistController : BaseController
    {
        /// <summary>
        /// List the students who added the calling teacher to their wishlist, newest first.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<WishlistLearnerDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyWishlist(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorWishlistQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
