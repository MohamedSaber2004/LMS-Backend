using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.SupportCategories.Commands.DeleteSupportCategory
{
    public class DeleteSupportCategoryCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }

        public DeleteSupportCategoryCommand(Guid id)
        {
            Id = id;
        }
    }
}
