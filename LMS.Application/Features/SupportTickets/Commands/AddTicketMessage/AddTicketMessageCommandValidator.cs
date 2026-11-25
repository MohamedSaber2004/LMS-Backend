using FluentValidation;

namespace LMS.Application.Features.SupportTickets.Commands.AddTicketMessage
{
    public class AddTicketMessageCommandValidator : AbstractValidator<AddTicketMessageCommand>
    {
        public AddTicketMessageCommandValidator()
        {
            RuleFor(x => x.TicketId)
                .NotEmpty().WithMessage("TicketId is required");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Message content is required")
                .MaximumLength(4000).WithMessage("Message content must not exceed 4000 characters");
        }
    }
}
