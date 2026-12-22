using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Commands.UpdateInvoice;

public class UpdateInvoiceCommand : IRequest<Result<InvoiceDto>>
{
    public Guid Id { get; set; }
    public string Currency { get; set; } = "EGP";
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime? DueDateUtc { get; set; }
    public string? Notes { get; set; }
    public List<InvoiceItemInputDto> Items { get; set; } = new();
}

public class UpdateInvoiceCommandValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Invoice Id is required.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .MaximumLength(10).WithMessage("Currency must not exceed 10 characters.");

        RuleFor(x => x.DiscountAmount)
            .GreaterThanOrEqualTo(0).WithMessage("DiscountAmount must be zero or greater.");

        RuleFor(x => x.TaxAmount)
            .GreaterThanOrEqualTo(0).WithMessage("TaxAmount must be zero or greater.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid invoice status.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one invoice item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Description)
                .NotEmpty().WithMessage("Item description is required.")
                .MaximumLength(500).WithMessage("Item description must not exceed 500 characters.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Item quantity must be greater than zero.");

            item.RuleFor(i => i.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Item unit price must be zero or greater.");
        });
    }
}

public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, Result<InvoiceDto>>
{
    private readonly ILmsDbContext _context;

    public UpdateInvoiceCommandHandler(ILmsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<InvoiceDto>> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Learner)
                .ThenInclude(l => l.User)
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == request.Id && !i.IsDeleted, cancellationToken);

        if (invoice is null)
        {
            return Result<InvoiceDto>.Failure("Invoice not found.", 404);
        }

        var newItems = request.Items
            .Select(i => InvoiceItem.Create(invoice.Id, i.Description.Trim(), i.Quantity, i.UnitPrice))
            .ToList();

        invoice.Update(
            learnerId: invoice.LearnerId,
            currency: request.Currency.Trim().ToUpperInvariant(),
            discountAmount: request.DiscountAmount,
            taxAmount: request.TaxAmount,
            status: request.Status,
            issuedAtUtc: invoice.IssuedAtUtc,
            dueDateUtc: request.DueDateUtc,
            paidAtUtc: invoice.PaidAtUtc,
            notes: request.Notes);

        invoice.ReplaceItems(newItems);
        invoice.RecalculateTotals();

        await _context.SaveChangesAsync(cancellationToken);

        return Result<InvoiceDto>.Success(InvoiceMapper.ToDto(invoice), "Invoice updated successfully.");
    }
}
