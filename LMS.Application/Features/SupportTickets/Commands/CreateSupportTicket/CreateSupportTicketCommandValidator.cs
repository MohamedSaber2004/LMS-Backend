using FluentValidation;

namespace LMS.Application.Features.SupportTickets.Commands.CreateSupportTicket
{
    public class CreateSupportTicketCommandValidator : AbstractValidator<CreateSupportTicketCommand>
    {
        public CreateSupportTicketCommandValidator()
        {
            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Subject is required")
                .MinimumLength(5).WithMessage("Subject must be at least 5 characters")
                .MaximumLength(200).WithMessage("Subject must not exceed 200 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters")
                .MaximumLength(4000).WithMessage("Description must not exceed 4000 characters");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Valid ticket category is required");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("Valid ticket priority is required");
        }
    }
}
