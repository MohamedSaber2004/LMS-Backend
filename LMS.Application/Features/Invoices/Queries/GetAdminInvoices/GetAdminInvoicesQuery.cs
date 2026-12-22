using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Invoices.Queries.GetAdminInvoices;

public class GetAdminInvoicesQuery : IRequest<Result<PagginatedResult<InvoiceSummaryDto>>>
{
    public Guid? LearnerId { get; set; }
    public InvoiceStatus? Status { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = PagginatedResult<InvoiceSummaryDto>.DefaultPageNumber;
    public int PageSize { get; set; } = PagginatedResult<InvoiceSummaryDto>.DefaultPageSize;
}

public class GetAdminInvoicesQueryHandler : IRequestHandler<GetAdminInvoicesQuery, Result<PagginatedResult<InvoiceSummaryDto>>>
{
    private readonly ILmsDbContext _context;

    public GetAdminInvoicesQueryHandler(ILmsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagginatedResult<InvoiceSummaryDto>>> Handle(
        GetAdminInvoicesQuery request,
        CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1 ? PagginatedResult<InvoiceSummaryDto>.DefaultPageNumber : request.PageNumber;
        var pageSize = request.PageSize < 1
            ? PagginatedResult<InvoiceSummaryDto>.DefaultPageSize
            : Math.Min(request.PageSize, PagginatedResult<InvoiceSummaryDto>.MaxPageSize);

        var query = _context.Invoices
            .AsNoTracking()
            .Include(i => i.Learner)
                .ThenInclude(l => l.User)
            .Include(i => i.Items)
            .Where(i => !i.IsDeleted);

        if (request.LearnerId.HasValue)
        {
            query = query.Where(i => i.LearnerId == request.LearnerId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(i => i.Status == request.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(i =>
                i.InvoiceNumber.ToLower().Contains(search) ||
                (i.Learner.User.FullName != null && i.Learner.User.FullName.ToLower().Contains(search)) ||
                (i.Learner.User.Email != null && i.Learner.User.Email.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var invoices = await query
            .OrderByDescending(i => i.IssuedAtUtc)
            .ThenByDescending(i => i.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = invoices.Select(InvoiceMapper.ToSummaryDto).ToList();
        var paginated = PagginatedResult<InvoiceSummaryDto>.Create(items, totalCount, pageNumber, pageSize);

        return Result<PagginatedResult<InvoiceSummaryDto>>.Success(paginated);
    }
}
