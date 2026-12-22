using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices;

public static class InvoiceAutoCreator
{
    public static async Task<Invoice> CreateAsync(
        ILmsDbContext context,
        Guid learnerId,
        string itemDescription,
        decimal quantity,
        decimal unitPrice,
        decimal discountAmount = 0m,
        InvoiceStatus status = InvoiceStatus.Paid,
        string currency = "USD",
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var invoiceNumber = await GenerateUniqueInvoiceNumberAsync(context, cancellationToken);

        var invoice = Invoice.Create(
            invoiceNumber: invoiceNumber,
            learnerId: learnerId,
            currency: currency,
            discountAmount: discountAmount,
            taxAmount: 0m,
            status: status,
            notes: notes);

        invoice.ReplaceItems(new[]
        {
            InvoiceItem.Create(invoice.Id, itemDescription, quantity, unitPrice)
        });

        await context.Invoices.AddAsync(invoice, cancellationToken);
        return invoice;
    }

    private static async Task<string> GenerateUniqueInvoiceNumberAsync(
        ILmsDbContext context,
        CancellationToken cancellationToken)
    {
        var prefix = $"INV-{DateTime.UtcNow.Year}-";
        for (var i = 0; i < 10; i++)
        {
            var candidate = $"{prefix}{Random.Shared.Next(10000, 99999)}";
            if (!await context.Invoices.IgnoreQueryFilters().AnyAsync(x => x.InvoiceNumber == candidate, cancellationToken))
                return candidate;
        }
        return $"{prefix}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }
}
