using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication;
using LMS.Application.Features.TeacherDashboard.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Net;

namespace LMS.Application.Features.TeacherDashboard.Queries.GetDashboardOverview
{
    public class GetDashboardOverviewQueryHandler
        : IRequestHandler<GetDashboardOverviewQuery, Result<InstructorDashboardOverviewDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetDashboardOverviewQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<InstructorDashboardOverviewDto>> Handle(
            GetDashboardOverviewQuery request,
            CancellationToken cancellationToken)
        {
            var accessState = await InstructorAccessEvaluator.EvaluateAsync(
                _context,
                _currentUserService.UserId,
                _currentUserService.IsInstructor,
                _currentUserService.IsEmailVerified,
                cancellationToken);

            if (!accessState.CanAccessDashboard || accessState.InstructorId is null)
            {
                return Result<InstructorDashboardOverviewDto>.Failure(
                    _localizer[LocalizationKeys.ExceptionMessages.Forbidden].Value,
                    (int)HttpStatusCode.Forbidden);
            }

            var instructorId = accessState.InstructorId.Value;

            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var startOfNextMonth = startOfMonth.AddMonths(1);

            var packagesQuery = _context.LearnerPackages
                .AsNoTracking()
                .Where(package => package.InstructorId == instructorId);

            var totalPackages = await packagesQuery.CountAsync(cancellationToken);
            var totalGrossRevenue = await packagesQuery
                .SumAsync(package => (decimal?)package.TotalPrice, cancellationToken) ?? 0m;
            var totalHoursPurchased = await packagesQuery
                .SumAsync(package => (decimal?)package.TotalHours, cancellationToken) ?? 0m;
            var totalPackageHoursLiability = await packagesQuery
                .Where(package => package.IsActive)
                .SumAsync(package => (decimal?)package.RemainingHours, cancellationToken) ?? 0m;

            var activeStudentIds = await packagesQuery
                .Where(package => package.IsActive && package.RemainingHours > 0)
                .Select(package => package.LearnerId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var packageStudentIds = await packagesQuery
                .Select(package => package.LearnerId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var bookingStudentIds = await _context.SessionBookings
                .AsNoTracking()
                .Where(booking => booking.Session.InstructorId == instructorId)
                .Select(booking => booking.LearnerId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var totalStudents = packageStudentIds
                .Union(bookingStudentIds)
                .Count();

            var sessionsQuery = _context.Sessions
                .AsNoTracking()
                .Where(session => session.InstructorId == instructorId);

            var totalSessions = await sessionsQuery.CountAsync(cancellationToken);
            var totalCompletedSessions = await sessionsQuery
                .CountAsync(session => session.Status == SessionStatus.Completed, cancellationToken);
            var totalUpcomingSessions = await sessionsQuery
                .CountAsync(session => session.Status == SessionStatus.Confirmed
                    && session.StartsAtUtc > now, cancellationToken);
            var thisMonthSessions = await sessionsQuery
                .CountAsync(session => session.Status == SessionStatus.Completed
                    && session.EndsAtUtc >= startOfMonth
                    && session.EndsAtUtc < startOfNextMonth, cancellationToken);

            var wallet = await _context.TeacherWallets
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.InstructorId == instructorId, cancellationToken);

            var thisMonthEarnings = await _context.TeacherWalletTransactions
                .Where(transaction => transaction.Wallet.InstructorId == instructorId
                    && transaction.Type == WalletTransactionType.SessionEarning
                    && transaction.Status == WalletTransactionStatus.Released
                    && transaction.CreatedAt >= startOfMonth
                    && transaction.CreatedAt < startOfNextMonth)
                .SumAsync(transaction => (decimal?)transaction.Amount, cancellationToken) ?? 0m;

            var reviewsQuery = _context.SessionReviews
                .AsNoTracking()
                .Where(review => review.InstructorId == instructorId);

            var totalReviews = await reviewsQuery.CountAsync(cancellationToken);
            var averageRating = await reviewsQuery
                .AverageAsync(review => (double?)review.Rating, cancellationToken) ?? 0d;

            var dto = new InstructorDashboardOverviewDto
            {
                TotalGrossRevenue = totalGrossRevenue,
                TotalWalletBalance = wallet?.AvailableBalance ?? 0m,
                TotalPendingEarnings = wallet?.PendingBalance ?? 0m,
                TotalEarnings = wallet?.TotalEarned ?? 0m,
                TotalPackageHoursLiability = totalPackageHoursLiability,
                TotalHoursPurchased = totalHoursPurchased,
                TotalPackages = totalPackages,
                TotalSessions = totalSessions,
                TotalCompletedSessions = totalCompletedSessions,
                TotalUpcomingSessions = totalUpcomingSessions,
                TotalStudents = totalStudents,
                TotalActiveStudents = activeStudentIds.Count,
                AverageRating = Math.Round((decimal)averageRating, 2),
                TotalReviews = totalReviews,
                ThisMonthEarnings = thisMonthEarnings,
                ThisMonthSessions = thisMonthSessions
            };

            return Result<InstructorDashboardOverviewDto>.Success(
                dto,
                _localizer[LocalizationKeys.TeacherDashboard.OverviewRetrieved].Value);
        }
    }
}
