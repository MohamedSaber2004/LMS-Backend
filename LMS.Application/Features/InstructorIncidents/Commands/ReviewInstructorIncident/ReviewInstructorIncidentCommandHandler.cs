using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorIncidents.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.InstructorIncidents.Commands.ReviewInstructorIncident
{
    public class ReviewInstructorIncidentCommandHandler
        : IRequestHandler<ReviewInstructorIncidentCommand, Result<InstructorIncidentDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ReviewInstructorIncidentCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<InstructorIncidentDto>> Handle(
            ReviewInstructorIncidentCommand request,
            CancellationToken cancellationToken)
        {
            var incident = await _context.Set<InstructorIncident>()
                .Include(i => i.Instructor)
                    .ThenInclude(inst => inst.User)
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Instructor incident {request.Id} was not found.");

            var reviewerUserId = _currentUserService.UserId;

            if (request.Action == InstructorIncidentAction.Excused)
            {
                incident.Excuse(reviewerUserId, request.AdminNotes);
            }
            else
            {
                incident.Resolve(reviewerUserId, request.Action, request.AdminNotes);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var dto = new InstructorIncidentDto
            {
                Id = incident.Id,
                InstructorId = incident.InstructorId,
                InstructorName = incident.Instructor.User.FullName,
                SessionId = incident.SessionId,
                Type = incident.Type,
                Action = incident.Action,
                Reason = incident.Reason,
                OccurredAtUtc = incident.OccurredAtUtc,
                IsExcused = incident.IsExcused,
                ReviewedByUserId = incident.ReviewedByUserId,
                ReviewedAtUtc = incident.ReviewedAtUtc,
                AdminNotes = incident.AdminNotes
            };

            return Result<InstructorIncidentDto>.Success(dto);
        }
    }
}
