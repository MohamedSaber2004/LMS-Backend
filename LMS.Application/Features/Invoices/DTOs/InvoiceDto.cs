using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Invoices.DTOs;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid LearnerId { get; set; }
    public string LearnerFullName { get; set; } = string.Empty;
    public string LearnerEmail { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime IssuedAtUtc { get; set; }
    public DateTime? DueDateUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<InvoiceItemDto> Items { get; set; } = new();
}

public class InvoiceItemDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class InvoiceSummaryDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid LearnerId { get; set; }
    public string LearnerFullName { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime IssuedAtUtc { get; set; }
    public DateTime? DueDateUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public int ItemsCount { get; set; }
}

public class InvoiceItemInputDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public static class InvoiceMapper
{
    public static InvoiceDto ToDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            LearnerId = invoice.LearnerId,
            LearnerFullName = invoice.Learner?.User?.FullName ?? string.Empty,
            LearnerEmail = invoice.Learner?.User?.Email ?? string.Empty,
            Currency = invoice.Currency,
            SubTotal = invoice.SubTotal,
            DiscountAmount = invoice.DiscountAmount,
            TaxAmount = invoice.TaxAmount,
            TotalAmount = invoice.TotalAmount,
            Status = invoice.Status,
            IssuedAtUtc = invoice.IssuedAtUtc,
            DueDateUtc = invoice.DueDateUtc,
            PaidAtUtc = invoice.PaidAtUtc,
            Notes = invoice.Notes,
            CreatedAt = invoice.CreatedAt,
            Items = invoice.Items
                .Where(i => !i.IsDeleted)
                .Select(i => new InvoiceItemDto
                {
                    Id = i.Id,
                    Description = i.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                })
                .ToList()
        };
    }

    public static InvoiceSummaryDto ToSummaryDto(Invoice invoice)
    {
        return new InvoiceSummaryDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            LearnerId = invoice.LearnerId,
            LearnerFullName = invoice.Learner?.User?.FullName ?? string.Empty,
            Currency = invoice.Currency,
            TotalAmount = invoice.TotalAmount,
            Status = invoice.Status,
            IssuedAtUtc = invoice.IssuedAtUtc,
            DueDateUtc = invoice.DueDateUtc,
            PaidAtUtc = invoice.PaidAtUtc,
            ItemsCount = invoice.Items.Count(i => !i.IsDeleted)
        };
    }
}
