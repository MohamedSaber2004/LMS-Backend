using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Queries.DownloadInvoicePdf;

public class InvoicePdfResultDto
{
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
}

public class DownloadInvoicePdfQuery : IRequest<Result<InvoicePdfResultDto>>
{
    public Guid Id { get; set; }
}

public class DownloadInvoicePdfQueryHandler : IRequestHandler<DownloadInvoicePdfQuery, Result<InvoicePdfResultDto>>
{
    private readonly ILmsDbContext _context;
    private readonly IInvoicePdfService _pdfService;

    public DownloadInvoicePdfQueryHandler(ILmsDbContext context, IInvoicePdfService pdfService)
    {
        _context = context;
        _pdfService = pdfService;
    }

    public async Task<Result<InvoicePdfResultDto>> Handle(
        DownloadInvoicePdfQuery request,
        CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Learner)
                .ThenInclude(l => l.User)
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == request.Id && !i.IsDeleted, cancellationToken);

        if (invoice is null)
        {
            return Result<InvoicePdfResultDto>.Failure("Invoice not found.", 404);
        }

        var dto = InvoiceMapper.ToDto(invoice);
        var pdfBytes = _pdfService.GenerateInvoicePdf(dto);

        var result = new InvoicePdfResultDto
        {
            Content = pdfBytes,
            FileName = $"{invoice.InvoiceNumber}.pdf",
            ContentType = "application/pdf"
        };

        return Result<InvoicePdfResultDto>.Success(result);
    }
}
