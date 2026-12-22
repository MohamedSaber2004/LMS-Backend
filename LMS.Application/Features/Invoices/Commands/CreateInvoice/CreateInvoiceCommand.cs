using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommand : IRequest<Result<InvoiceDto>>
{
    public Guid LearnerId { get; set; }
    public string Currency { get; set; } = "EGP";
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
    public DateTime? DueDateUtc { get; set; }
    public string? Notes { get; set; }
    public List<InvoiceItemInputDto> Items { get; set; } = new();
}

public class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.LearnerId)
            .NotEmpty().WithMessage("LearnerId is required.");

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

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, Result<InvoiceDto>>
{
    private readonly ILmsDbContext _context;

    public CreateInvoiceCommandHandler(ILmsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<InvoiceDto>> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var learner = await _context.Learners
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == request.LearnerId && !l.IsDeleted, cancellationToken);

        if (learner is null)
        {
            return Result<InvoiceDto>.Failure("Learner not found.", 404);
        }

        var invoiceNumber = await GenerateUniqueInvoiceNumberAsync(cancellationToken);

        var invoice = Invoice.Create(
            invoiceNumber: invoiceNumber,
            learnerId: request.LearnerId,
            currency: request.Currency.Trim().ToUpperInvariant(),
            discountAmount: request.DiscountAmount,
            taxAmount: request.TaxAmount,
            status: request.Status,
            dueDateUtc: request.DueDateUtc,
            notes: request.Notes);

        var items = request.Items
            .Select(i => InvoiceItem.Create(invoice.Id, i.Description.Trim(), i.Quantity, i.UnitPrice))
            .ToList();

        invoice.ReplaceItems(items);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        var dto = InvoiceMapper.ToDto(invoice);
        dto.LearnerFullName = learner.User?.FullName ?? string.Empty;
        dto.LearnerEmail = learner.User?.Email ?? string.Empty;

        return Result<InvoiceDto>.Success(dto, "Invoice created successfully.", 201);
    }

    private async Task<string> GenerateUniqueInvoiceNumberAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"INV-{year}-";

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var suffix = Random.Shared.Next(10000, 99999);
            var candidate = $"{prefix}{suffix}";
            var exists = await _context.Invoices
                .AnyAsync(i => i.InvoiceNumber == candidate, cancellationToken);

            if (!exists)
                return candidate;
        }

        return $"{prefix}{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
    }
}
