using LMS.Application.Features.Invoices.DTOs;

namespace LMS.Application.Common.Interfaces;

public interface IInvoicePdfService
{
    byte[] GenerateInvoicePdf(InvoiceDto invoice);
}
