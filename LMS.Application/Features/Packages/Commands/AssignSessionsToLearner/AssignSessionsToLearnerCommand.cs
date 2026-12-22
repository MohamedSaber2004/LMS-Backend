using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Packages.Commands.AssignSessionsToLearner
{
    public class AssignSessionsToLearnerCommand : IRequest<Result<AssignSessionsResultDto>>
    {
        public Guid LearnerId { get; set; }
        public Guid? PackageId { get; set; }
        public AcademicSessionDuration Duration { get; set; }
        public int SessionCount { get; set; }
        public SessionType SessionType { get; set; } = SessionType.OneToOne;
        public Guid? InstructorId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class AssignSessionsResultDto
    {
        public Guid PackageId { get; set; }
        public Guid LearnerId { get; set; }
        public AcademicSessionDuration Duration { get; set; }
        public int AssignedSessionCount { get; set; }
        public int AddedCreditUnits { get; set; }
        public bool IsRefund { get; set; }
        public bool ReactivatedPackage { get; set; }
        public decimal OldRemainingHours { get; set; }
        public decimal NewRemainingHours { get; set; }
        public int RemainingSessions { get; set; }
    }

    public class AssignSessionsToLearnerCommandValidator : AbstractValidator<AssignSessionsToLearnerCommand>
    {
        public AssignSessionsToLearnerCommandValidator()
        {
            RuleFor(x => x.LearnerId)
                .NotEmpty();

            RuleFor(x => x.Duration)
                .IsInEnum();

            RuleFor(x => x.SessionCount)
                .GreaterThan(0);

            RuleFor(x => x.SessionType)
                .IsInEnum();

            RuleFor(x => x.Reason)
                .NotEmpty()
                .MaximumLength(500);
        }
    }

    public class AssignSessionsToLearnerCommandHandler
        : IRequestHandler<AssignSessionsToLearnerCommand, Result<AssignSessionsResultDto>>
    {
        private readonly ILmsDbContext _context;

        public AssignSessionsToLearnerCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AssignSessionsResultDto>> Handle(
            AssignSessionsToLearnerCommand request,
            CancellationToken cancellationToken)
        {
            var learnerExists = await _context.Learners
                .AnyAsync(l => l.Id == request.LearnerId, cancellationToken);

            if (!learnerExists)
            {
                return Result<AssignSessionsResultDto>.Failure(
                    "Learner not found.",
                    StatusCodes.Status404NotFound);
            }

            var unitsPerSession = request.Duration == AcademicSessionDuration.Session50Min ? 2 : 1;
            var unitsToAdd = request.SessionCount * unitsPerSession;
            var trimmedReason = request.Reason.Trim();

            LearnerPackage? package;
            if (request.PackageId.HasValue)
            {
                package = await _context.LearnerPackages
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(
                        p => p.Id == request.PackageId.Value && p.LearnerId == request.LearnerId,
                        cancellationToken);

                if (package is null)
                {
                    return Result<AssignSessionsResultDto>.Failure(
                        "Package not found for this learner.",
                        StatusCodes.Status404NotFound);
                }
            }
            else
            {
                package = await _context.LearnerPackages
                    .IgnoreQueryFilters()
                    .Where(p => p.LearnerId == request.LearnerId && p.Type == request.SessionType)
                    .OrderByDescending(p => p.IsActive)
                    .ThenByDescending(p => p.CreatedAt)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            decimal oldRemainingHours;
            var reactivated = false;
            var isRefund = false;

            if (package is null)
            {
                oldRemainingHours = 0m;
                var packageName = $"Admin Assigned ({(int)request.Duration} min)";

                package = LearnerPackage.Create(
                    request.LearnerId,
                    packageName,
                    unitsToAdd,
                    request.SessionType,
                    hourlyRateSnapshot: 0m,
                    instructorId: request.InstructorId,
                    totalPrice: 0m);

                await _context.LearnerPackages.AddAsync(package, cancellationToken);
            }
            else
            {
                oldRemainingHours = package.RemainingHours;
                reactivated = !package.IsActive;
                isRefund = package.RemainingSessions + unitsToAdd <= package.TotalSessions;

                if (isRefund)
                    package.RefundSessions(unitsToAdd);
                else
                    package.AddSessions(unitsToAdd);
            }

            var adjustment = PackageHourAdjustment.Create(
                package.Id,
                oldRemainingHours,
                package.RemainingHours,
                trimmedReason);

            await _context.PackageHourAdjustments.AddAsync(adjustment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<AssignSessionsResultDto>.Success(
                new AssignSessionsResultDto
                {
                    PackageId = package.Id,
                    LearnerId = package.LearnerId,
                    Duration = request.Duration,
                    AssignedSessionCount = request.SessionCount,
                    AddedCreditUnits = unitsToAdd,
                    IsRefund = isRefund,
                    ReactivatedPackage = reactivated,
                    OldRemainingHours = oldRemainingHours,
                    NewRemainingHours = package.RemainingHours,
                    RemainingSessions = package.RemainingSessions
                },
                isRefund ? "Sessions refunded successfully." : "Sessions assigned successfully.",
                StatusCodes.Status200OK);
        }
    }
}
