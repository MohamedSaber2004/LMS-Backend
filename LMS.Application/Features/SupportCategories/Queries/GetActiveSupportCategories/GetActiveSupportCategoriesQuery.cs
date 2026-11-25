using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportCategories.Queries.GetActiveSupportCategories
{
    public class GetActiveSupportCategoriesQuery : IRequest<Result<IReadOnlyCollection<SupportCategoryDto>>>
    {
    }
}
