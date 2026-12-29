using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.InstructorIncidents.Queries.GetInstructorIncidents
{
    public class GetInstructorIncidentsQueryHandler
        : IRequestHandler<GetInstructorIncidentsQuery, Result<List<InstructorIncidentDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetInstructorIncidentsQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<InstructorIncidentDto>>> Handle(
            GetInstructorIncidentsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Set<InstructorIncident>()
                .AsNoTracking()
                .Include(i => i.Instructor)
                    .ThenInclude(inst => inst.User)
                .AsQueryable();

            if (request.InstructorId.HasValue)
            {
                query = query.Where(i => i.InstructorId == request.InstructorId.Value);
            }

            if (request.Type.HasValue)
            {
                query = query.Where(i => i.Type == request.Type.Value);
            }

            if (request.Action.HasValue)
            {
                query = query.Where(i => i.Action == request.Action.Value);
            }

            if (request.IsExcused.HasValue)
            {
                query = query.Where(i => i.IsExcused == request.IsExcused.Value);
            }

            var items = await query
                .OrderByDescending(i => i.OccurredAtUtc)
                .Select(i => new InstructorIncidentDto
                {
                    Id = i.Id,
                    InstructorId = i.InstructorId,
                    InstructorName = i.Instructor.User.FullName,
                    SessionId = i.SessionId,
                    Type = i.Type,
                    Action = i.Action,
                    Reason = i.Reason,
                    OccurredAtUtc = i.OccurredAtUtc,
                    IsExcused = i.IsExcused,
                    ReviewedByUserId = i.ReviewedByUserId,
                    ReviewedAtUtc = i.ReviewedAtUtc,
                    AdminNotes = i.AdminNotes
                })
                .ToListAsync(cancellationToken);

            return Result<List<InstructorIncidentDto>>.Success(items);
        }
    }
}
