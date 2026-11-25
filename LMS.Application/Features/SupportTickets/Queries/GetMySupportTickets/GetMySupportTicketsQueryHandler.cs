using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Queries.GetMySupportTickets
{
    public class GetMySupportTicketsQueryHandler
        : IRequestHandler<GetMySupportTicketsQuery, Result<PagginatedResult<SupportTicketSummaryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetMySupportTicketsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PagginatedResult<SupportTicketSummaryDto>>> Handle(
            GetMySupportTicketsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            var query = _context.SupportTickets
                .AsNoTracking()
                .Include(t => t.Requester)
                .Include(t => t.AssignedToUser)
                .Include(t => t.SupportCategory)
                .Include(t => t.Messages)
                .Where(t => t.RequesterId == userId)
                .AsQueryable();

            if (request.Status.HasValue)
            {
                query = query.Where(t => t.Status == request.Status.Value);
            }

            if (request.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == request.Priority.Value);
            }

            if (request.CategoryId.HasValue)
            {
                query = query.Where(t => t.SupportCategoryId == request.CategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.TicketNumber.ToLower().Contains(search) ||
                    t.Subject.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var pageNumber = request.PageNumber < 1 ? PagginatedResult<SupportTicketSummaryDto>.DefaultPageNumber : request.PageNumber;
            var pageSize = request.PageSize < 1 ? PagginatedResult<SupportTicketSummaryDto>.DefaultPageSize :
                request.PageSize > PagginatedResult<SupportTicketSummaryDto>.MaxPageSize ? PagginatedResult<SupportTicketSummaryDto>.MaxPageSize : request.PageSize;

            var items = await query
                .OrderByDescending(t => t.UpdatedAt ?? t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var userRole = _currentUserService.UserTypes == (int)UserType.Instructor ? "Instructor" : "Learner";
            var dtos = items.Select(t => SupportTicketMapper.ToSummaryDto(t, userRole)).ToList();

            var result = PagginatedResult<SupportTicketSummaryDto>.Create(dtos, totalCount, pageNumber, pageSize);
            return Result<PagginatedResult<SupportTicketSummaryDto>>.Success(result);
        }
    }
}
