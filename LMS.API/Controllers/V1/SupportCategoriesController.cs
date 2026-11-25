using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using LMS.Application.Features.SupportCategories.Queries.GetActiveSupportCategories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public / Learners / Teachers]
    /// Public read-only endpoints for fetching active support categories for ticket creation dropdowns and filtering.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.SupportCategories.Base)]
    [Tags("Support Categories (Public)")]
    public class SupportCategoriesController : BaseController
    {
        /// <summary>
        /// Get all active support ticket categories ordered by display order.
        /// </summary>
        [HttpGet(ApiRoutes.SupportCategories.GetAll)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<SupportCategoryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveCategories(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetActiveSupportCategoriesQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
