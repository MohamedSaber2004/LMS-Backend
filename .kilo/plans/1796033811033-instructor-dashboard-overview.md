# Instructor Dashboard Overview Endpoint Implementation Plan

## Goal
Create a unified `GET /api/v1/teacher/dashboard/overview` endpoint that aggregates instructor data from existing CQRS queries into a single response for frontend dashboard consumption.

## Architecture Decision
**Approach:** Aggregate from existing queries using `Task.WhenAll` (not a new optimized DB query) — per user decision.
- Reuses: `GetInstructorProfileQuery`, `GetTeacherWalletSummaryQuery`, `GetMySessionsQuery`, `GetTeacherLearnersQuery`, `GetMyAvailabilityQuery`, `GetInstructorOnboardingStatusQuery`
- Adds: New `GetInstructorQuickStatsQuery` for dashboard-specific metrics (monthly earnings, rating, response rate, on-time rate)

## Files to Create/Modify

### Application Layer
1. `LMS.Application/Features/TeacherDashboard/Queries/GetDashboardOverview/GetDashboardOverviewQuery.cs`
2. `LMS.Application/Features/TeacherDashboard/Queries/GetDashboardOverview/GetDashboardOverviewQueryHandler.cs`
3. `LMS.Application/Features/TeacherDashboard/Queries/GetDashboardOverview/GetDashboardOverviewQueryValidator.cs`
4. `LMS.Application/Features/TeacherDashboard/DTOs/InstructorDashboardOverviewDto.cs`
5. `LMS.Application/Features/TeacherDashboard/DTOs/QuickStatsDto.cs`
6. `LMS.Application/Features/TeacherDashboard/DTOs/SessionSummaryDto.cs`
7. `LMS.Application/Features/TeacherDashboard/DTOs/StudentsSummaryDto.cs`
8. `LMS.Application/Features/TeacherDashboard/DTOs/TopStudentDto.cs`
9. `LMS.Application/Features/TeacherDashboard/TeacherDashboardMapper.cs` (optional)

### New Query for Quick Stats
10. `LMS.Application/Features/Sessions/Queries/GetInstructorQuickStats/GetInstructorQuickStatsQuery.cs`
11. `LMS.Application/Features/Sessions/Queries/GetInstructorQuickStats/GetInstructorQuickStatsQueryHandler.cs`
12. `LMS.Application/Features/Sessions/Queries/GetInstructorQuickStats/GetInstructorQuickStatsQueryValidator.cs`

### API Layer
13. `LMS.API/Controllers/V1/TeacherDashboardController.cs` — new controller
14. `LMS.API/Routes/V1/ApiRoutes.cs` — add `Teacher.Dashboard.Overview = "teacher/dashboard/overview"`

### Documentation
15. `E:\LMS\docs\instructor-dashboard-overview-api.ar.md` — API spec document (content already prepared)

### Tests
16. `tests/LMS.UnitTests/TeacherDashboardOverviewTests.cs` — integration tests for all auth/permission scenarios

## Implementation Details

### Query Handler Pattern
```csharp
public async Task<Result<InstructorDashboardOverviewDto>> Handle(
    GetDashboardOverviewQuery request, CancellationToken ct)
{
    var profileTask = _mediator.Send(new GetInstructorProfileQuery(), ct);
    var walletTask = _mediator.Send(new GetTeacherWalletSummaryQuery(), ct);
    var sessionsTask = _mediator.Send(new GetMySessionsQuery { 
        Tab = SessionTab.Upcoming, 
        PageSize = request.UpcomingSessionsLimit 
    }, ct);
    var studentsTask = _mediator.Send(new GetTeacherLearnersQuery { 
        PageSize = int.MaxValue 
    }, ct);
    var availabilityTask = _mediator.Send(new GetMyAvailabilityQuery(), ct);
    var onboardingTask = _mediator.Send(new GetInstructorOnboardingStatusQuery(), ct);
    var quickStatsTask = _mediator.Send(new GetInstructorQuickStatsQuery(), ct);

    await Task.WhenAll(profileTask, walletTask, sessionsTask, studentsTask, 
                       availabilityTask, onboardingTask, quickStatsTask);

    // Map and combine results
    return Result.Success(new InstructorDashboardOverviewDto { ... });
}
```

### Permission Check
Reuse `InstructorAccessEvaluator.EvaluateAsync()` — returns `CanAccessDashboard` false if:
- Not approved instructor
- Email not confirmed
- Onboarding not completed

Controller should check this and return 403 with onboarding status if blocked.

### QuickStats Query Logic
Calculate from existing tables:
- `thisMonthEarnings`: `WalletTransactions` where `Type=SessionCompleted` && `CreatedAt` in current month
- `thisMonthSessions`: `Sessions` where `Status=Completed` && `EndsAtUtc` in current month
- `averageRating`: `SessionRatings` where `RaterRole=Learner`
- `responseRate`: `(Approved RescheduleRequests + Accepted Bookings) / Total Requests`
- `onTimeRate`: `SessionAttendances` where `AttendedOnTime=true` / Total Sessions

## Validation Checklist
- [ ] 200 OK with full data for approved instructor with completed onboarding
- [ ] 403 with onboarding details for approved instructor without completed onboarding
- [ ] 403 for pending/rejected instructor applications
- [ ] 403 for non-instructor roles (Learner, Admin)
- [ ] 401 for expired/invalid token
- [ ] 404 for instructor without profile
- [ ] Parallel execution verified (not sequential)
- [ ] Response time < 500ms under normal load

## Dependencies
- Existing queries must be stable (no breaking changes)
- `InstructorAccessEvaluator` already handles dashboard access logic
- `SessionTab.Upcoming` enum exists
- `TeacherWalletSummaryDto`, `MyAvailabilityDto`, `InstructorOnboardingStatusDto` already defined

## Rollout
- Add route to `ApiRoutes.cs`
- Register handler in DI (MediatR auto-discovers)
- Update OpenAPI/Swagger via existing pipeline
- Run `./scripts/Update-PostmanCollection.ps1` after implementation

## Out of Scope
- Real-time SignalR updates (future enhancement)
- Customizable time period parameter (future)
- Previous period comparison (future)