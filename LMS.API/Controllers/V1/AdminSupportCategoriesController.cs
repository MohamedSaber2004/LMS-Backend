using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.Commands.AddSupportCategory;
using LMS.Application.Features.SupportCategories.Commands.DeleteSupportCategory;
using LMS.Application.Features.SupportCategories.Commands.UpdateSupportCategory;
using LMS.Application.Features.SupportCategories.DTOs;
using LMS.Application.Features.SupportCategories.Queries.GetSupportCategories;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin Â· SubAdmin (with SupportCategories permissions)]
    /// Manage support ticket categories (create, edit, reorder, deactivate, delete).
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.SupportCategories.AdminBase)]
    [Tags("Admin: Support Categories")]
    [RoleAuthorize]
    public class AdminSupportCategoriesController : BaseController
    {
        /// <summary>
        /// Get all support ticket categories, including active and inactive ones, with total tickets count.
        /// </summary>
        [HttpGet(ApiRoutes.SupportCategories.GetAll)]
        [RequirePermission(AdminPermission.SupportCategoriesRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<SupportCategoryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupportCategoriesQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a new support ticket category.
        /// </summary>
        [HttpPost(ApiRoutes.SupportCategories.Create)]
        [RequirePermission(AdminPermission.SupportCategoriesAdd)]
        [ProducesResponseType(typeof(ApiResponse<SupportCategoryDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCategory([FromBody] AddSupportCategoryCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an existing support ticket category name, order, description, or active status.
        /// </summary>
        [HttpPut(ApiRoutes.SupportCategories.Update)]
        [RequirePermission(AdminPermission.SupportCategoriesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<SupportCategoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateCategory([FromRoute] Guid id, [FromBody] UpdateSupportCategoryCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a support ticket category.
        /// </summary>
        [HttpDelete(ApiRoutes.SupportCategories.Delete)]
        [RequirePermission(AdminPermission.SupportCategoriesDelete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteSupportCategoryCommand(id), cancellationToken);
            return FromResult(result);
        }
    }
}
