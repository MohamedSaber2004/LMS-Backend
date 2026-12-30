using FluentValidation;

namespace LMS.Application.Features.Sessions.Commands.ConfirmSession
{
    public class ConfirmSessionCommandValidator : AbstractValidator<ConfirmSessionCommand>
    {
        public ConfirmSessionCommandValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .WithMessage("Session ID is required.");
        }
    }
}
