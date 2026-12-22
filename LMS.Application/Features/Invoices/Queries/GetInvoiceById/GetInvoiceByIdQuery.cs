using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Queries.GetInvoiceById;

public class GetInvoiceByIdQuery : IRequest<Result<InvoiceDto>>
{
    public Guid Id { get; set; }
}

public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDto>>
{
    private readonly ILmsDbContext _context;

    public GetInvoiceByIdQueryHandler(ILmsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<InvoiceDto>> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Learner)
                .ThenInclude(l => l.User)
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == request.Id && !i.IsDeleted, cancellationToken);

        if (invoice is null)
        {
            return Result<InvoiceDto>.Failure("Invoice not found.", 404);
        }

        return Result<InvoiceDto>.Success(InvoiceMapper.ToDto(invoice));
    }
}
