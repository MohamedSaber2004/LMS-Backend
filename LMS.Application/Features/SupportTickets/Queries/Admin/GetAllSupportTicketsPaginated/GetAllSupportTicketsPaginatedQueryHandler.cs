using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Queries.Admin.GetAllSupportTicketsPaginated
{
    public class GetAllSupportTicketsPaginatedQueryHandler
        : IRequestHandler<GetAllSupportTicketsPaginatedQuery, Result<PagginatedResult<SupportTicketSummaryDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetAllSupportTicketsPaginatedQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PagginatedResult<SupportTicketSummaryDto>>> Handle(
            GetAllSupportTicketsPaginatedQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.SupportTickets
                .AsNoTracking()
                .Include(t => t.Requester)
                .Include(t => t.AssignedToUser)
                .Include(t => t.SupportCategory)
                .Include(t => t.Messages)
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

            if (request.OnlyUnassigned == true)
            {
                query = query.Where(t => t.AssignedToUserId == null);
            }
            else if (request.AssignedToUserId.HasValue)
            {
                query = query.Where(t => t.AssignedToUserId == request.AssignedToUserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.TicketNumber.ToLower().Contains(search) ||
                    t.Subject.ToLower().Contains(search) ||
                    t.Requester.FullName.ToLower().Contains(search) ||
                    (t.Requester.Email != null && t.Requester.Email.ToLower().Contains(search)));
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

            // Fetch instructor specializations for accurate display matching the screenshot (e.g. "Biology Teacher")
            var requesterUserIds = items.Select(i => i.RequesterId).Distinct().ToList();
            var instructors = await _context.Instructors
                .AsNoTracking()
                .Where(inst => requesterUserIds.Contains(inst.UserId))
                .Select(inst => new { inst.UserId, inst.Specialization })
                .ToDictionaryAsync(inst => inst.UserId, inst => inst.Specialization, cancellationToken);

            var learners = await _context.Learners
                .AsNoTracking()
                .Where(l => requesterUserIds.Contains(l.UserId))
                .Select(l => l.UserId)
                .ToListAsync(cancellationToken);
            var learnerSet = new HashSet<Guid>(learners);

            var dtos = items.Select(t =>
            {
                string roleText;
                if (instructors.TryGetValue(t.RequesterId, out var specialization) && !string.IsNullOrWhiteSpace(specialization))
                {
                    roleText = $"{specialization} Teacher";
                }
                else if (learnerSet.Contains(t.RequesterId))
                {
                    roleText = "Learner / Student";
                }
                else
                {
                    roleText = "Staff / User";
                }

                return SupportTicketMapper.ToSummaryDto(t, roleText);
            }).ToList();

            var result = PagginatedResult<SupportTicketSummaryDto>.Create(dtos, totalCount, pageNumber, pageSize);
            return Result<PagginatedResult<SupportTicketSummaryDto>>.Success(result);
        }
    }
}
