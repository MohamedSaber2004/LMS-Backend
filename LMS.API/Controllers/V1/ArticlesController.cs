using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Features.Articles.Queries.GetArticleById;
using LMS.Application.Features.Articles.Queries.GetArticleCategories;
using LMS.Application.Features.Articles.Queries.GetArticles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Articles.Base)]
    [Tags("Articles (Public)")]
    public class ArticlesController : BaseController
    {
        [HttpGet(ApiRoutes.Articles.GetAll)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<ArticleListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? categoryId,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetArticlesQuery
            {
                CategoryId = categoryId,
                Search = search,
                PublishedOnly = true,
                PageNumber = pageNumber,
                PageSize = pageSize
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Articles.GetById)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<ArticleDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetArticleByIdQuery
            {
                Id = id,
                PublishedOnly = true
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Articles.Categories)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<ArticleCategoryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetArticleCategoriesQuery
            {
                ActiveOnly = true
            }, cancellationToken);

            return FromResult(result);
        }
    }
}
