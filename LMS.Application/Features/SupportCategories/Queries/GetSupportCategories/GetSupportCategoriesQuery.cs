using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportCategories.Queries.GetSupportCategories
{
    public class GetSupportCategoriesQuery : IRequest<Result<IReadOnlyCollection<SupportCategoryDto>>>
    {
    }
}
