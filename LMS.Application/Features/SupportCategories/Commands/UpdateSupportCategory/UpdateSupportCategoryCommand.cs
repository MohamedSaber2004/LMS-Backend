using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportCategories.Commands.UpdateSupportCategory
{
    public class UpdateSupportCategoryCommand : IRequest<Result<SupportCategoryDto>>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
