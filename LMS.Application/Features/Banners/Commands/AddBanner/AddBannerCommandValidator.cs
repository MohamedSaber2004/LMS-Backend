using FluentValidation;

namespace LMS.Application.Features.Banners.Commands.AddBanner
{
    public class AddBannerCommandValidator : AbstractValidator<AddBannerCommand>
    {
        public AddBannerCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

            RuleFor(x => x.ImageName)
                .NotEmpty().WithMessage("Image name is required")
                .MaximumLength(500).WithMessage("Image name must not exceed 500 characters");
        }
    }
}
