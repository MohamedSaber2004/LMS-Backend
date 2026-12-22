using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Commands.DeleteInvoice;

public class DeleteInvoiceCommand : IRequest<Result<bool>>
{
    public Guid Id { get; set; }
}

public class DeleteInvoiceCommandValidator : AbstractValidator<DeleteInvoiceCommand>
{
    public DeleteInvoiceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Invoice Id is required.");
    }
}

public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, Result<bool>>
{
    private readonly ILmsDbContext _context;

    public DeleteInvoiceCommandHandler(ILmsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.Id == request.Id && !i.IsDeleted, cancellationToken);

        if (invoice is null)
        {
            return Result<bool>.Failure("Invoice not found.", 404);
        }

        invoice.Deactive();
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Invoice deleted successfully.");
    }
}
