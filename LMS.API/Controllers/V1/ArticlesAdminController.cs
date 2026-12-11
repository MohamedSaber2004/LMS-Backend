using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.Commands.CreateArticle;
using LMS.Application.Features.Articles.Commands.CreateArticleCategory;
using LMS.Application.Features.Articles.Commands.DeleteArticle;
using LMS.Application.Features.Articles.Commands.DeleteArticleCategory;
using LMS.Application.Features.Articles.Commands.UpdateArticle;
using LMS.Application.Features.Articles.Commands.UpdateArticleCategory;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Features.Articles.Queries.GetArticleById;
using LMS.Application.Features.Articles.Queries.GetArticleCategories;
using LMS.Application.Features.Articles.Queries.GetArticles;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Articles.Base)]
    [Tags("Admin: Articles")]
    [Authorize]
    [RoleAuthorize(UserType.Admin)]
    public class ArticlesAdminController : BaseController
    {
        [HttpGet(ApiRoutes.Articles.AdminBase)]
        [ProducesResponseType(typeof(ApiResponse<List<ArticleListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? categoryId,
            [FromQuery] bool? isPublished,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetArticlesQuery
            {
                CategoryId = categoryId,
                IsPublished = isPublished,
                Search = search,
                PublishedOnly = false,
                PageNumber = pageNumber,
                PageSize = pageSize
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Articles.AdminGetById)]
        [ProducesResponseType(typeof(ApiResponse<ArticleDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetArticleByIdQuery
            {
                Id = id,
                PublishedOnly = false
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Articles.AdminBase)]
        [ProducesResponseType(typeof(ApiResponse<ArticleDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create(
            [FromBody] CreateArticleCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPut(ApiRoutes.Articles.AdminGetById)]
        [ProducesResponseType(typeof(ApiResponse<ArticleDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateArticleCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpDelete(ApiRoutes.Articles.AdminGetById)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteArticleCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Articles.AdminCategories)]
        [ProducesResponseType(typeof(ApiResponse<List<ArticleCategoryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetArticleCategoriesQuery
            {
                ActiveOnly = false
            }, cancellationToken);

            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Articles.AdminCategories)]
        [ProducesResponseType(typeof(ApiResponse<ArticleCategoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CreateArticleCategoryCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPut(ApiRoutes.Articles.AdminCategoryById)]
        [ProducesResponseType(typeof(ApiResponse<ArticleCategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCategory(
            Guid id,
            [FromBody] UpdateArticleCategoryCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpDelete(ApiRoutes.Articles.AdminCategoryById)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteArticleCategoryCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
