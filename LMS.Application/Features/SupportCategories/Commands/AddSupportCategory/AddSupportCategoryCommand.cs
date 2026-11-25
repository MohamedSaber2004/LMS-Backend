using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportCategories.Commands.AddSupportCategory
{
    public class AddSupportCategoryCommand : IRequest<Result<SupportCategoryDto>>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Order { get; set; }
    }
}
