using FluentValidation;

namespace LMS.Application.Features.SupportCategories.Commands.UpdateSupportCategory
{
    public class UpdateSupportCategoryCommandValidator : AbstractValidator<UpdateSupportCategoryCommand>
    {
        public UpdateSupportCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Category Id is required");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required")
                .MaximumLength(150).WithMessage("Category name must not exceed 150 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0).WithMessage("Order must be non-negative");
        }
    }
}
