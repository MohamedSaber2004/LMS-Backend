# Instructor Onboarding Questions Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use subagent-driven-development (recommended) or executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Let admins manage separate onboarding question sets for learners and instructors, gate approved instructors behind instructor onboarding on sign-in, and expose instructor questions/answers to the instructor mobile app and dashboard plus a dedicated admin instructor-onboarding answers list.

**Architecture:** Extend the existing onboarding aggregate (`OnboardingQuestion` / `OnboardingOption` / `OnboardingAnswer`) with an `Audience` discriminator instead of creating a parallel instructor table. Reuse `OnboardingAnswers` (keyed by `UserId`) for instructor responses. Add an audience-aware evaluator that Login, RefreshToken, and profile queries use to compute `CanAccessDashboard`, `RequiresOnboarding`, and completion counts. Instructor-facing endpoints live under `/api/v1/teacher/onboarding`; admin management stays under `/api/v1/onboarding/admin`.

**Tech Stack:** ASP.NET Core 8 Web API, Clean Architecture + CQRS (MediatR), FluentValidation, EF Core (SQL Server), xUnit + Moq.

**Decisions locked with the product owner (2026-11-29):**
1. Instructor onboarding is a **blocking gate**: approved instructors get tokens but `canAccessDashboard` stays `false` until every active instructor question is answered.
2. Admin views instructor answers on a **dedicated paginated list page only** (not embedded in teacher details).
3. Onboarding applies **only after approval**; pending/rejected applicants keep the current flow.
4. Learner onboarding behavior is unchanged (not gated).

---

## Design Summary

### Data model

`OnboardingQuestion` gains `Audience` (`Learner = 0`, `Instructor = 1`). Existing rows default to `Learner` through the migration default and the CLR default. `Key` stays globally unique; if the same wording is needed for both audiences, create two questions with different keys (e.g. `goal_learner`, `goal_instructor`).

Instructor answers reuse `OnboardingAnswers.UserId` (the instructor's `ApplicationUser.Id`). The admin list joins `Instructors` → `ApplicationUser` and filters questions by `Audience == Instructor`.

### Completion rule

```
totalQuestions     = active OnboardingQuestions where Audience == Instructor
answeredQuestions  = distinct OnboardingQuestionIds answered by the user (query filter already excludes soft-deleted answers)
onboardingRequired = isApproved && totalQuestions > 0 && answeredQuestions < totalQuestions
canAccessDashboard = isEmailVerified && isApproved && !onboardingRequired
```

If the admin has not created any active instructor questions, `totalQuestions == 0` and onboarding is considered complete (no gate). Adding a new active instructor question re-opens the gate for approved instructors at their next login/refresh — intended behavior.

### Endpoint surface

| Method | Route | Role | Purpose |
|---|---|---|---|
| GET | `/api/v1/onboarding/questions` | Learner | Active learner questions (now audience-filtered) |
| POST | `/api/v1/onboarding/answers` | Learner | Submit learner answers (audience-checked) |
| GET | `/api/v1/onboarding/my-answers` | Learner | Learner answers (now audience-filtered) |
| GET | `/api/v1/teacher/onboarding` | Instructor | Active instructor questions |
| POST | `/api/v1/teacher/onboarding/answers` | Instructor | Submit instructor answers |
| GET | `/api/v1/teacher/onboarding/my-answers` | Instructor | Instructor answers |
| GET | `/api/v1/teacher/onboarding/status` | Instructor | Completion status for mobile/dashboard routing |
| GET | `/api/v1/onboarding/admin/questions` | Admin/SubAdmin | All questions, optional `?audience=` filter |
| POST/PUT/DELETE | `/api/v1/onboarding/admin/questions...` | Admin/SubAdmin | Manage questions/options with `audience` |
| GET | `/api/v1/onboarding/admin/instructor-answers` | Admin/SubAdmin | Paginated instructor onboarding list |

### Sign-in contract (additive, non-breaking)

`AuthResponseDto` and `UserProfileDto` gain:

```json
{
  "requiresOnboarding": true,
  "onboardingCompleted": false,
  "onboardingPendingQuestions": 3
}
```

For non-instructors: `requiresOnboarding = false`, `onboardingCompleted = true`, `onboardingPendingQuestions = 0`.

---

## File & Component Breakdown

```
LMS.Domain/
|-- Enums/OnboardingAudience.cs                          # NEW  Learner=0, Instructor=1
+-- Entities/OnboardingQuestion.cs                       # MODIFY  + Audience

LMS.Persistence/
|-- Configurations/OnboardingQuestionConfiguration.cs    # MODIFY  + Audience conversion/default/index
+-- Migrations/                                          # NEW  AddOnboardingQuestionAudience

LMS.Application/
|-- Features/Onboarding/
|   |-- InstructorOnboardingEvaluator.cs                 # NEW  completion computation (shared)
|   |-- DTOs/OnboardingQuestionDto.cs                    # MODIFY  + Audience
|   |-- DTOs/InstructorOnboardingStatusDto.cs            # NEW
|   |-- DTOs/InstructorOnboardingSummaryDto.cs           # NEW
|   |-- Commands/Admin/OnboardingMapper.cs               # MODIFY  + Audience
|   |-- Commands/Admin/AddOnboardingQuestion/            # MODIFY  command/validator/handler
|   |-- Commands/Admin/UpdateOnboardingQuestion/         # MODIFY  command/validator/handler
|   |-- Commands/SubmitOnboardingAnswers/                # MODIFY  command/validator (audience check)
|   |-- Queries/GetActiveOnboardingQuestions/            # MODIFY  + Audience filter
|   |-- Queries/GetMyOnboardingAnswers/                  # MODIFY  + Audience filter
|   |-- Queries/GetOnboardingQuestions/                  # MODIFY  + Audience filter
|   |-- Queries/GetInstructorOnboardingStatus/           # NEW
|   +-- Queries/Admin/GetInstructorOnboardingAnswersPagginated/  # NEW
|-- Features/Authentication/
|   |-- InstructorAccessEvaluator.cs                     # NEW  single source of truth for the gate
|   |-- DTOs/AuthResponseDto.cs                          # MODIFY  + onboarding fields
|   |-- DTOs/UserProfileDto.cs                           # MODIFY  + onboarding fields
|   |-- DTOs/MyInstructorApplicationDto.cs               # MODIFY  gate-consistent fields
|   |-- UserProfileMapper.cs                             # MODIFY  use evaluator
|   |-- Commands/Login/LoginCommandHandler.cs            # MODIFY  use evaluator
|   +-- Commands/RefreshToken/RefreshTokenCommandHandler.cs  # MODIFY  use evaluator
+-- Localization/
    |-- LocalizationKeys.cs                              # MODIFY  + 2 keys
    +-- Resources/messages.en.json                       # MODIFY  + 2 entries

LMS.API/
|-- Routes/V1/ApiRoutes.cs                               # MODIFY  Teacher.Onboarding + admin instructor answers
|-- Controllers/V1/InstructorOnboardingController.cs     # NEW
+-- Controllers/V1/OnboardingAdminController.cs          # MODIFY  + GetInstructorAnswers, audience filter

tests/LMS.UnitTests/
|-- InstructorOnboardingControllerSecurityTests.cs      # NEW
|-- AdminOnboardingControllerSecurityTests.cs            # MODIFY  + GetInstructorAnswers case
+-- OnboardingAudienceDefaultsTests.cs                   # NEW

docs/onboarding-instructor-api.ar.md                     # NEW  frontend integration guide
openapi/v1.json, postman/LMS.postman_collection.json     # REGENERATE via scripts
```

---

## Task 1: Domain Enum, Entity Field, EF Configuration, Migration

**Files:**
- Create: `LMS.Domain/Enums/OnboardingAudience.cs`
- Modify: `LMS.Domain/Entities/OnboardingQuestion.cs`
- Modify: `LMS.Persistence/Configurations/OnboardingQuestionConfiguration.cs`
- Create: `LMS.Persistence/Migrations/<timestamp>_AddOnboardingQuestionAudience.cs` (generated)

- [ ] **Step 1: Create the audience enum**

```csharp
namespace LMS.Domain.Enums
{
    public enum OnboardingAudience
    {
        Learner = 0,
        Instructor = 1
    }
}
```

- [ ] **Step 2: Add `Audience` to the entity**

In `LMS.Domain/Entities/OnboardingQuestion.cs`, add after `Order`:

```csharp
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
```

- [ ] **Step 3: Configure the column**

In `LMS.Persistence/Configurations/OnboardingQuestionConfiguration.cs`, after the `Type` mapping:

```csharp
            builder.Property(question => question.Audience)
                .HasConversion<int>()
                .IsRequired()
                .HasDefaultValue(OnboardingAudience.Learner);
```

Add `using LMS.Domain.Enums;` at the top of the file.

Also add a composite index next to the existing indexes:

```csharp
            builder.HasIndex(question => new { question.Audience, question.IsActive });
```

- [ ] **Step 4: Generate the migration**

Run:

```powershell
dotnet ef migrations add AddOnboardingQuestionAudience --project LMS.Persistence --startup-project LMS.API
```

Expected: a new `Migrations/*_AddOnboardingQuestionAudience.cs` + `.Designer.cs` and an updated `LmsDbContextModelSnapshot.cs`. The `Up` method must contain:

```csharp
migrationBuilder.AddColumn<int>(
    name: "Audience",
    table: "OnboardingQuestions",
    type: "int",
    nullable: false,
    defaultValue: 0);
```

- [ ] **Step 5: Build to verify the model compiles**

Run: `dotnet build LMS.slnx`

Expected: `Build succeeded` with 0 errors.

- [ ] **Step 6: Commit**

```powershell
git add LMS.Domain/Enums/OnboardingAudience.cs LMS.Domain/Entities/OnboardingQuestion.cs LMS.Persistence/Configurations/OnboardingQuestionConfiguration.cs LMS.Persistence/Migrations
git commit -m "feat(onboarding): add audience discriminator to onboarding questions"
```

---

## Task 2: DTOs, Mapper, and the Shared Completion Evaluator

**Files:**
- Modify: `LMS.Application/Features/Onboarding/DTOs/OnboardingQuestionDto.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/OnboardingMapper.cs`
- Create: `LMS.Application/Features/Onboarding/InstructorOnboardingEvaluator.cs`
- Create: `LMS.Application/Features/Onboarding/DTOs/InstructorOnboardingStatusDto.cs`
- Create: `LMS.Application/Features/Onboarding/DTOs/InstructorOnboardingSummaryDto.cs`

- [ ] **Step 1: Add `Audience` to `OnboardingQuestionDto`**

In `OnboardingQuestionDto`, add after `Type`:

```csharp
        public OnboardingAudience Audience { get; set; }
```

- [ ] **Step 2: Map `Audience` in `OnboardingMapper`**

In the returned `OnboardingQuestionDto`, add after `Type = question.Type,`:

```csharp
                Audience = question.Audience,
```

- [ ] **Step 3: Create the completion evaluator**

`LMS.Application/Features/Onboarding/InstructorOnboardingEvaluator.cs`:

```csharp
using LMS.Application.Common.Interfaces;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Onboarding
{
    public sealed class InstructorOnboardingEvaluation
    {
        public int TotalQuestions { get; init; }
        public int AnsweredQuestions { get; init; }
        public IReadOnlyCollection<Guid> PendingQuestionIds { get; init; } = Array.Empty<Guid>();

        public bool IsCompleted => AnsweredQuestions >= TotalQuestions;
        public int PendingQuestions => TotalQuestions - AnsweredQuestions;
    }

    public static class InstructorOnboardingEvaluator
    {
        public static async Task<InstructorOnboardingEvaluation> EvaluateAsync(
            ILmsDbContext context,
            Guid userId,
            CancellationToken cancellationToken)
        {
            var questionIds = await context.OnboardingQuestions
                .AsNoTracking()
                .Where(question => question.Audience == OnboardingAudience.Instructor && question.IsActive)
                .Select(question => question.Id)
                .ToListAsync(cancellationToken);

            if (questionIds.Count == 0)
            {
                return new InstructorOnboardingEvaluation();
            }

            var answeredQuestionIds = await context.OnboardingAnswers
                .AsNoTracking()
                .Where(answer => answer.UserId == userId
                    && questionIds.Contains(answer.OnboardingQuestionId))
                .Select(answer => answer.OnboardingQuestionId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var answeredSet = answeredQuestionIds.ToHashSet();
            var pending = questionIds.Where(id => !answeredSet.Contains(id)).ToArray();

            return new InstructorOnboardingEvaluation
            {
                TotalQuestions = questionIds.Count,
                AnsweredQuestions = answeredSet.Count,
                PendingQuestionIds = pending
            };
        }
    }
}
```

- [ ] **Step 4: Create the status DTO**

`LMS.Application/Features/Onboarding/DTOs/InstructorOnboardingStatusDto.cs`:

```csharp
namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorOnboardingStatusDto
    {
        public bool OnboardingRequired { get; set; }
        public bool OnboardingCompleted { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public IReadOnlyCollection<Guid> PendingQuestionIds { get; set; } = Array.Empty<Guid>();
    }
}
```

- [ ] **Step 5: Create the admin summary DTO**

`LMS.Application/Features/Onboarding/DTOs/InstructorOnboardingSummaryDto.cs`:

```csharp
namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorOnboardingSummaryDto
    {
        public Guid UserId { get; set; }
        public Guid InstructorId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool OnboardingCompleted { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public DateTime? LastSubmittedAt { get; set; }
        public IReadOnlyCollection<OnboardingAnswerGroupDto> AnswerGroups { get; set; } =
            Array.Empty<OnboardingAnswerGroupDto>();
    }
}
```

- [ ] **Step 6: Build**

Run: `dotnet build LMS.slnx`

Expected: `Build succeeded` (the evaluator is not referenced yet, so no warnings about unused code).

- [ ] **Step 7: Commit**

```powershell
git add LMS.Application/Features/Onboarding
git commit -m "feat(onboarding): add audience DTOs and instructor completion evaluator"
```

---

## Task 3: Admin Question Management with Audience

**Files:**
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/AddOnboardingQuestion/AddOnboardingQuestionCommand.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/AddOnboardingQuestion/AddOnboardingQuestionCommandValidator.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/AddOnboardingQuestion/AddOnboardingQuestionCommandHandler.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/UpdateOnboardingQuestion/UpdateOnboardingQuestionCommand.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/UpdateOnboardingQuestion/UpdateOnboardingQuestionCommandValidator.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/Admin/UpdateOnboardingQuestion/UpdateOnboardingQuestionCommandHandler.cs`
- Modify: `LMS.Application/Features/Onboarding/Queries/GetOnboardingQuestions/GetOnboardingQuestionsQuery.cs`
- Modify: `LMS.Application/Features/Onboarding/Queries/GetOnboardingQuestions/GetOnboardingQuestionsQueryHandler.cs`
- Modify: `LMS.API/Controllers/V1/OnboardingAdminController.cs`

- [ ] **Step 1: Add `Audience` to the add command**

In `AddOnboardingQuestionCommand`, add after `Type`:

```csharp
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
```

- [ ] **Step 2: Validate `Audience` on create**

In `AddOnboardingQuestionCommandValidator`, after the `Type` rule:

```csharp
            RuleFor(x => x.Audience)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Onboarding.InvalidAudience].Value);
```

- [ ] **Step 3: Persist `Audience` on create**

In `AddOnboardingQuestionCommandHandler`, add `Audience = request.Audience,` inside the `new OnboardingQuestion { ... }` initializer (next to `Type`).

- [ ] **Step 4: Add a nullable `Audience` to the update command**

In `UpdateOnboardingQuestionCommand`, add after `IsActive`:

```csharp
        /// <summary>Null keeps the existing audience (older clients omit the field).</summary>
        public OnboardingAudience? Audience { get; set; }
```

- [ ] **Step 5: Validate the update audience only when supplied**

In `UpdateOnboardingQuestionCommandValidator`, add:

```csharp
            When(x => x.Audience.HasValue, () =>
            {
                RuleFor(x => x.Audience!.Value)
                    .IsInEnum()
                    .WithMessage(localizer[LocalizationKeys.Onboarding.InvalidAudience].Value);
            });
```

- [ ] **Step 6: Apply `Audience` in the update handler**

In `UpdateOnboardingQuestionCommandHandler`, after the existing field assignments and before `SaveChangesAsync`:

```csharp
            if (request.Audience.HasValue)
            {
                question.Audience = request.Audience.Value;
            }
```

- [ ] **Step 7: Add an optional audience filter to the admin question list**

In `GetOnboardingQuestionsQuery`:

```csharp
using LMS.Domain.Enums;

    public class GetOnboardingQuestionsQuery
        : IRequest<Result<IReadOnlyCollection<OnboardingQuestionDto>>>
    {
        public OnboardingAudience? Audience { get; set; }
    }
```

In `GetOnboardingQuestionsQueryHandler`, replace the query chain with:

```csharp
            var query = _context.OnboardingQuestions
                .AsNoTracking()
                .Include(item => item.Options)
                .AsQueryable();

            if (request.Audience.HasValue)
            {
                query = query.Where(item => item.Audience == request.Audience.Value);
            }

            var questions = await query
                .OrderBy(item => item.Order)
                .ToListAsync(cancellationToken);
```

- [ ] **Step 8: Accept `?audience=` on the admin endpoint**

In `OnboardingAdminController.GetQuestions`, change the signature to:

```csharp
        public async Task<IActionResult> GetQuestions(
            [FromQuery] OnboardingAudience? audience,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetOnboardingQuestionsQuery { Audience = audience }, cancellationToken);
            return FromResult(result);
        }
```

Also update the controller's XML summary from "Manage the learner onboarding question set" to "Manage the learner and instructor onboarding question sets, their answer options, and inspect onboarding submissions."

- [ ] **Step 9: Add the localization key constant**

In `LocalizationKeys.Onboarding`, add:

```csharp
            public const string InvalidAudience = "Onboarding.InvalidAudience";
```

- [ ] **Step 10: Build**

Run: `dotnet build LMS.slnx`

Expected: `Build succeeded`.

- [ ] **Step 11: Commit**

```powershell
git add LMS.Application/Features/Onboarding LMS.API/Controllers/V1/OnboardingAdminController.cs LMS.Application/Localization/LocalizationKeys.cs
git commit -m "feat(onboarding): support learner/instructor audiences in admin question management"
```

---

## Task 4: Audience Filtering for Read/Submit Flows

**Files:**
- Modify: `LMS.Application/Features/Onboarding/Queries/GetActiveOnboardingQuestions/GetActiveOnboardingQuestionsQuery.cs`
- Modify: `LMS.Application/Features/Onboarding/Queries/GetActiveOnboardingQuestions/GetActiveOnboardingQuestionsQueryHandler.cs`
- Modify: `LMS.Application/Features/Onboarding/Queries/GetMyOnboardingAnswers/GetMyOnboardingAnswersQuery.cs`
- Modify: `LMS.Application/Features/Onboarding/Queries/GetMyOnboardingAnswers/GetMyOnboardingAnswersQueryHandler.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/SubmitOnboardingAnswers/SubmitOnboardingAnswersCommand.cs`
- Modify: `LMS.Application/Features/Onboarding/Commands/SubmitOnboardingAnswers/SubmitOnboardingAnswersCommandValidator.cs`
- Modify: `LMS.API/Controllers/V1/OnboardingController.cs`

- [ ] **Step 1: Add `Audience` to the active-questions query**

`GetActiveOnboardingQuestionsQuery`:

```csharp
using LMS.Domain.Enums;

    public class GetActiveOnboardingQuestionsQuery
        : IRequest<Result<IReadOnlyCollection<OnboardingQuestionDto>>>
    {
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
    }
```

- [ ] **Step 2: Filter the handler**

In `GetActiveOnboardingQuestionsQueryHandler`, replace the `Where` clause:

```csharp
                .Where(item => item.IsActive && item.Audience == request.Audience)
```

- [ ] **Step 3: Add `Audience` to my-answers query**

`GetMyOnboardingAnswersQuery`:

```csharp
using LMS.Domain.Enums;

    public class GetMyOnboardingAnswersQuery
        : IRequest<Result<IReadOnlyCollection<OnboardingAnswerGroupDto>>>
    {
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
    }
```

- [ ] **Step 4: Filter my-answers handler**

In `GetMyOnboardingAnswersQueryHandler`, change the answers query:

```csharp
            var answers = await _context.OnboardingAnswers
                .AsNoTracking()
                .Include(answer => answer.OnboardingQuestion)
                .Include(answer => answer.OnboardingOption)
                .Where(answer => answer.UserId == userId
                    && answer.OnboardingQuestion.Audience == request.Audience)
                .OrderBy(answer => answer.OnboardingQuestion.Order)
                .ThenBy(answer => answer.CreatedAt)
                .ToListAsync(cancellationToken);
```

- [ ] **Step 5: Add audience to the submit command (server-set only)**

In `SubmitOnboardingAnswersCommand`, add:

```csharp
        /// <summary>Set by the controller from the route/role; never trusted from the client.</summary>
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
```

- [ ] **Step 6: Reject cross-audience answers in the validator**

In `SubmitOnboardingAnswersCommandValidator`, inside the `foreach (var answer in answers)` loop, after the `!question.IsActive` check:

```csharp
                        if (question.Audience != command.Audience)
                        {
                            // Do not reveal that the question exists for another audience.
                            validationContext.AddFailure(
                                nameof(OnboardingAnswerInput.QuestionId),
                                _localizer[LocalizationKeys.Onboarding.QuestionNotFound].Value);
                            continue;
                        }
```

- [ ] **Step 7: Pin the learner controller to the learner audience**

In `LMS.API/Controllers/V1/OnboardingController.cs`:

```csharp
        public async Task<IActionResult> GetQuestions(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetActiveOnboardingQuestionsQuery { Audience = OnboardingAudience.Learner },
                cancellationToken);
            return FromResult(result);
        }
```

```csharp
        public async Task<IActionResult> SubmitAnswers(
            [FromBody] SubmitOnboardingAnswersCommand command,
            CancellationToken cancellationToken)
        {
            command.Audience = OnboardingAudience.Learner;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
```

```csharp
        public async Task<IActionResult> GetMyAnswers(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMyOnboardingAnswersQuery { Audience = OnboardingAudience.Learner },
                cancellationToken);
            return FromResult(result);
        }
```

Add `using LMS.Domain.Enums;` is already present in that controller.

- [ ] **Step 8: Build and run the existing tests**

Run: `dotnet build LMS.slnx; if ($?) { dotnet test }`

Expected: build succeeds, all existing tests pass.

- [ ] **Step 9: Commit**

```powershell
git add LMS.Application/Features/Onboarding LMS.API/Controllers/V1/OnboardingController.cs
git commit -m "feat(onboarding): enforce audience on question reads and answer submission"
```

---

## Task 5: Instructor-Facing Onboarding Endpoints

**Files:**
- Modify: `LMS.API/Routes/V1/ApiRoutes.cs`
- Create: `LMS.Application/Features/Onboarding/Queries/GetInstructorOnboardingStatus/GetInstructorOnboardingStatusQuery.cs`
- Create: `LMS.Application/Features/Onboarding/Queries/GetInstructorOnboardingStatus/GetInstructorOnboardingStatusQueryHandler.cs`
- Create: `LMS.API/Controllers/V1/InstructorOnboardingController.cs`

- [ ] **Step 1: Add routes**

In `ApiRoutes.Teacher` (after `Profile`):

```csharp
            public static class Onboarding
            {
                public const string Base = Teacher.Base + "/onboarding";
                public const string Questions = "";
                public const string Answers = "answers";
                public const string MyAnswers = "my-answers";
                public const string Status = "status";
            }
```

- [ ] **Step 2: Create the status query**

`GetInstructorOnboardingStatusQuery.cs`:

```csharp
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus
{
    public class GetInstructorOnboardingStatusQuery
        : IRequest<Result<InstructorOnboardingStatusDto>>
    {
    }
}
```

- [ ] **Step 3: Create the status handler**

`GetInstructorOnboardingStatusQueryHandler.cs`:

```csharp
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus
{
    public class GetInstructorOnboardingStatusQueryHandler
        : IRequestHandler<GetInstructorOnboardingStatusQuery, Result<InstructorOnboardingStatusDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorOnboardingStatusQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<InstructorOnboardingStatusDto>> Handle(
            GetInstructorOnboardingStatusQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var evaluation = await InstructorOnboardingEvaluator.EvaluateAsync(
                _context, userId, cancellationToken);

            var dto = new InstructorOnboardingStatusDto
            {
                OnboardingRequired = evaluation.TotalQuestions > 0 && !evaluation.IsCompleted,
                OnboardingCompleted = evaluation.IsCompleted,
                TotalQuestions = evaluation.TotalQuestions,
                AnsweredQuestions = evaluation.AnsweredQuestions,
                PendingQuestionIds = evaluation.PendingQuestionIds
            };

            return Result<InstructorOnboardingStatusDto>.Success(
                dto,
                _localizer[LocalizationKeys.Onboarding.InstructorOnboardingStatusRetrieved].Value);
        }
    }
}
```

- [ ] **Step 4: Create the controller**

`LMS.API/Controllers/V1/InstructorOnboardingController.cs`:

```csharp
using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.Commands.SubmitOnboardingAnswers;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Onboarding.Queries.GetActiveOnboardingQuestions;
using LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus;
using LMS.Application.Features.Onboarding.Queries.GetMyOnboardingAnswers;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor]
    /// Instructor onboarding wizard shown on mobile and dashboard after approval.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Onboarding.Base)]
    [Tags("Teacher: Onboarding")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class InstructorOnboardingController : BaseController
    {
        /// <summary>
        /// Get the active onboarding questions for instructors.
        /// </summary>
        [HttpGet(ApiRoutes.Teacher.Onboarding.Questions)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OnboardingQuestionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetQuestions(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetActiveOnboardingQuestionsQuery { Audience = OnboardingAudience.Instructor },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Submit (or update) the instructor's onboarding answers.
        /// </summary>
        [HttpPost(ApiRoutes.Teacher.Onboarding.Answers)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> SubmitAnswers(
            [FromBody] SubmitOnboardingAnswersCommand command,
            CancellationToken cancellationToken)
        {
            command.Audience = OnboardingAudience.Instructor;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the instructor's saved onboarding answers.
        /// </summary>
        [HttpGet(ApiRoutes.Teacher.Onboarding.MyAnswers)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OnboardingAnswerGroupDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyAnswers(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMyOnboardingAnswersQuery { Audience = OnboardingAudience.Instructor },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Completion status used by mobile/dashboard to decide whether to show the wizard.
        /// </summary>
        [HttpGet(ApiRoutes.Teacher.Onboarding.Status)]
        [ProducesResponseType(typeof(ApiResponse<InstructorOnboardingStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorOnboardingStatusQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
```

- [ ] **Step 5: Add the status localization key**

In `LocalizationKeys.Onboarding`, add:

```csharp
            public const string InstructorOnboardingStatusRetrieved = "Onboarding.InstructorOnboardingStatusRetrieved";
```

(The matching JSON entry is added in Task 8.)

- [ ] **Step 6: Build**

Run: `dotnet build LMS.slnx`

Expected: `Build succeeded`.

- [ ] **Step 7: Commit**

```powershell
git add LMS.API/Controllers/V1/InstructorOnboardingController.cs LMS.API/Routes/V1/ApiRoutes.cs LMS.Application/Features/Onboarding/Queries/GetInstructorOnboardingStatus LMS.Application/Localization/LocalizationKeys.cs
git commit -m "feat(onboarding): add instructor onboarding endpoints"
```

---

## Task 6: Sign-In Gate (Login, Refresh, Profile, My Application)

**Files:**
- Create: `LMS.Application/Features/Authentication/InstructorAccessEvaluator.cs`
- Modify: `LMS.Application/Features/Authentication/DTOs/AuthResponseDto.cs`
- Modify: `LMS.Application/Features/Authentication/Commands/Login/LoginCommandHandler.cs`
- Modify: `LMS.Application/Features/Authentication/Commands/RefreshToken/RefreshTokenCommandHandler.cs`
- Modify: `LMS.Application/Features/Authentication/DTOs/UserProfileDto.cs`
- Modify: `LMS.Application/Features/Authentication/UserProfileMapper.cs`
- Modify: `LMS.Application/Features/Authentication/DTOs/MyInstructorApplicationDto.cs`
- Modify: `LMS.Application/Features/Authentication/Queries/GetMyInstructorApplication/GetMyInstructorApplicationQueryHandler.cs`

- [ ] **Step 1: Create the access evaluator (single source of truth)**

`LMS.Application/Features/Authentication/InstructorAccessEvaluator.cs`:

```csharp
using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Onboarding;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Authentication
{
    public sealed record InstructorAccessState(
        Guid? InstructorId,
        InstructorApplicationStatus? ApplicationStatus,
        bool IsApproved,
        bool RequiresOnboarding,
        bool OnboardingCompleted,
        int OnboardingPendingQuestions,
        bool CanAccessDashboard);

    public static class InstructorAccessEvaluator
    {
        public static async Task<InstructorAccessState> EvaluateAsync(
            ILmsDbContext context,
            Guid userId,
            bool isInstructor,
            bool isEmailVerified,
            CancellationToken cancellationToken)
        {
            if (!isInstructor)
            {
                return new InstructorAccessState(
                    InstructorId: null,
                    ApplicationStatus: null,
                    IsApproved: true,
                    RequiresOnboarding: false,
                    OnboardingCompleted: true,
                    OnboardingPendingQuestions: 0,
                    CanAccessDashboard: isEmailVerified);
            }

            var instructorData = await context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.UserId == userId)
                .Select(instructor => new
                {
                    instructor.Id,
                    Status = instructor.Application != null
                        ? (InstructorApplicationStatus?)instructor.Application.Status
                        : null
                })
                .FirstOrDefaultAsync(cancellationToken);

            var isApproved = instructorData?.Status == InstructorApplicationStatus.Approved;

            if (!isApproved)
            {
                // Onboarding is only applicable after approval; the client keys off ApplicationStatus.
                return new InstructorAccessState(
                    instructorData?.Id,
                    instructorData?.Status,
                    IsApproved: false,
                    RequiresOnboarding: false,
                    OnboardingCompleted: true,
                    OnboardingPendingQuestions: 0,
                    CanAccessDashboard: false);
            }

            var evaluation = await InstructorOnboardingEvaluator.EvaluateAsync(
                context, userId, cancellationToken);

            var requiresOnboarding = evaluation.TotalQuestions > 0 && !evaluation.IsCompleted;

            return new InstructorAccessState(
                instructorData!.Id,
                instructorData.Status,
                IsApproved: true,
                RequiresOnboarding: requiresOnboarding,
                OnboardingCompleted: evaluation.IsCompleted,
                OnboardingPendingQuestions: evaluation.PendingQuestions,
                CanAccessDashboard: isEmailVerified && !requiresOnboarding);
        }
    }
}
```

- [ ] **Step 2: Extend `AuthResponseDto`**

Add three constructor parameters at the end (all optional, so existing call sites keep compiling):

```csharp
            InstructorApplicationStatus? applicationStatus = null,
            bool requiresOnboarding = false,
            bool onboardingCompleted = true,
            int onboardingPendingQuestions = 0)
```

Assign them in the body:

```csharp
            RequiresOnboarding = requiresOnboarding;
            OnboardingCompleted = onboardingCompleted;
            OnboardingPendingQuestions = onboardingPendingQuestions;
```

Add the properties:

```csharp
        public bool RequiresOnboarding { get; set; }
        public bool OnboardingCompleted { get; set; } = true;
        public int OnboardingPendingQuestions { get; set; }
```

- [ ] **Step 3: Update `LoginCommandHandler`**

Replace the whole instructor/approval block (from `var isInstructor = ...` through `var canAccessDashboard = ...`) with:

```csharp
            var isInstructor = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            var isEmailVerified = user.EmailConfirmed;

            var access = await InstructorAccessEvaluator.EvaluateAsync(
                _context, user.Id, isInstructor, isEmailVerified, cancellationToken);
```

Then change the `new AuthResponseDto(...)` call to:

```csharp
            var response = new AuthResponseDto(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                roles,
                accessToken,
                refreshToken,
                refreshTokenExpiry,
                isEmailVerified,
                access.IsApproved,
                access.CanAccessDashboard,
                access.ApplicationStatus,
                access.RequiresOnboarding,
                access.OnboardingCompleted,
                access.OnboardingPendingQuestions);
```

- [ ] **Step 4: Update `RefreshTokenCommandHandler` the same way**

Replace its instructor/approval block with the same three lines from Step 3 and update its `new AuthResponseDto(...)` call identically. This is required: without it, a client could bypass the onboarding gate by refreshing the token.

- [ ] **Step 5: Extend `UserProfileDto`**

Add:

```csharp
        public bool RequiresOnboarding { get; set; }
        public bool OnboardingCompleted { get; set; } = true;
        public int OnboardingPendingQuestions { get; set; }
```

- [ ] **Step 6: Use the evaluator in `UserProfileMapper`**

Replace lines 28–68 (instructor/approval computation) with:

```csharp
            var isInstructor = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            var isLearner = !isInstructor
                && roles.Any(r => string.Equals(r, nameof(UserType.Learner), StringComparison.OrdinalIgnoreCase));
            var isEmailVerified = user.EmailConfirmed;

            var access = await InstructorAccessEvaluator.EvaluateAsync(
                context, user.Id, isInstructor, isEmailVerified, cancellationToken);
```

Keep the learner-id lookup. In the returned object initializer, replace `InstructorId`, `IsApproved`, `CanAccessDashboard`, `ApplicationStatus` assignments with:

```csharp
                InstructorId = access.InstructorId,
                IsApproved = access.IsApproved,
                CanAccessDashboard = access.CanAccessDashboard,
                ApplicationStatus = access.ApplicationStatus,
                RequiresOnboarding = access.RequiresOnboarding,
                OnboardingCompleted = access.OnboardingCompleted,
                OnboardingPendingQuestions = access.OnboardingPendingQuestions
```

(`IsEmailVerified = isEmailVerified` stays.)

- [ ] **Step 7: Keep `MyInstructorApplicationDto` consistent**

In `MyInstructorApplicationDto`:

- Replace the computed `CanAccessDashboard` property with a settable one:

```csharp
        public bool CanAccessDashboard { get; set; }
```

- Add:

```csharp
        public bool RequiresOnboarding { get; set; }
        public bool OnboardingCompleted { get; set; } = true;
        public int OnboardingPendingQuestions { get; set; }
```

In `GetMyInstructorApplicationQueryHandler`, after building `response` and before returning:

```csharp
            var access = await InstructorAccessEvaluator.EvaluateAsync(
                _context, userId, isInstructor: true, instructor.User.EmailConfirmed, cancellationToken);

            response.CanAccessDashboard = access.CanAccessDashboard;
            response.RequiresOnboarding = access.RequiresOnboarding;
            response.OnboardingCompleted = access.OnboardingCompleted;
            response.OnboardingPendingQuestions = access.OnboardingPendingQuestions;
```

- [ ] **Step 8: Build and run tests**

Run: `dotnet build LMS.slnx; if ($?) { dotnet test }`

Expected: build succeeds; existing tests pass. Pay special attention to any test constructing `AuthResponseDto` positionally — the new parameters are appended with defaults, so positional construction still compiles.

- [ ] **Step 9: Commit**

```powershell
git add LMS.Application/Features/Authentication
git commit -m "feat(auth): gate instructor dashboard access on onboarding completion"
```

---

## Task 7: Admin Instructor Onboarding Answers List

**Files:**
- Create: `LMS.Application/Features/Onboarding/Queries/Admin/GetInstructorOnboardingAnswersPagginated/GetInstructorOnboardingAnswersPagginatedQuery.cs`
- Create: `LMS.Application/Features/Onboarding/Queries/Admin/GetInstructorOnboardingAnswersPagginated/GetInstructorOnboardingAnswersPagginatedQueryHandler.cs`
- Modify: `LMS.API/Routes/V1/ApiRoutes.cs`
- Modify: `LMS.API/Controllers/V1/OnboardingAdminController.cs`

- [ ] **Step 1: Create the query and status filter**

`GetInstructorOnboardingAnswersPagginatedQuery.cs`:

```csharp
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetInstructorOnboardingAnswersPagginated
{
    public enum InstructorOnboardingStatusFilter
    {
        All = 0,
        Completed = 1,
        Pending = 2
    }

    public class GetInstructorOnboardingAnswersPagginatedQuery
        : IRequest<Result<PagginatedResult<InstructorOnboardingSummaryDto>>>
    {
        public Guid? InstructorId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? QuestionId { get; set; }
        public Guid? OptionId { get; set; }
        public string? Search { get; set; }
        public InstructorOnboardingStatusFilter Status { get; set; } = InstructorOnboardingStatusFilter.All;
        public int PageNumber { get; set; } = PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageSize;
    }
}
```

- [ ] **Step 2: Create the handler**

`GetInstructorOnboardingAnswersPagginatedQueryHandler.cs`:

```csharp
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetInstructorOnboardingAnswersPagginated
{
    public class GetInstructorOnboardingAnswersPagginatedQueryHandler
        : IRequestHandler<GetInstructorOnboardingAnswersPagginatedQuery,
            Result<PagginatedResult<InstructorOnboardingSummaryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorOnboardingAnswersPagginatedQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<InstructorOnboardingSummaryDto>>> Handle(
            GetInstructorOnboardingAnswersPagginatedQuery request,
            CancellationToken cancellationToken)
        {
            var totalQuestions = await _context.OnboardingQuestions
                .AsNoTracking()
                .CountAsync(question => question.Audience == OnboardingAudience.Instructor && question.IsActive,
                    cancellationToken);

            var instructorsQuery = _context.Instructors
                .AsNoTracking()
                .Include(instructor => instructor.User)
                .Include(instructor => instructor.Application)
                .Where(instructor => instructor.Application != null
                    && instructor.Application.Status == InstructorApplicationStatus.Approved);

            if (request.InstructorId.HasValue)
            {
                instructorsQuery = instructorsQuery.Where(instructor => instructor.Id == request.InstructorId.Value);
            }

            if (request.UserId.HasValue)
            {
                instructorsQuery = instructorsQuery.Where(instructor => instructor.UserId == request.UserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                instructorsQuery = instructorsQuery.Where(instructor =>
                    instructor.User.FullName.Contains(search)
                    || (instructor.User.Email != null && instructor.User.Email.Contains(search)));
            }

            if (request.QuestionId.HasValue || request.OptionId.HasValue)
            {
                var answersFilter = _context.OnboardingAnswers
                    .AsNoTracking()
                    .Where(answer => answer.OnboardingQuestion.Audience == OnboardingAudience.Instructor);

                if (request.QuestionId.HasValue)
                {
                    var questionId = request.QuestionId.Value;
                    answersFilter = answersFilter.Where(answer => answer.OnboardingQuestionId == questionId);
                }

                if (request.OptionId.HasValue)
                {
                    var optionId = request.OptionId.Value;
                    answersFilter = answersFilter.Where(answer => answer.OnboardingOptionId == optionId);
                }

                var matchedUserIds = answersFilter.Select(answer => answer.UserId).Distinct();
                instructorsQuery = instructorsQuery.Where(instructor => matchedUserIds.Contains(instructor.UserId));
            }

            if (request.Status != InstructorOnboardingStatusFilter.All)
            {
                if (totalQuestions == 0)
                {
                    if (request.Status == InstructorOnboardingStatusFilter.Pending)
                    {
                        instructorsQuery = instructorsQuery.Where(_ => false);
                    }
                }
                else
                {
                    var completedUserIds = _context.OnboardingAnswers
                        .AsNoTracking()
                        .Where(answer => answer.OnboardingQuestion.Audience == OnboardingAudience.Instructor
                            && answer.OnboardingQuestion.IsActive)
                        .GroupBy(answer => answer.UserId)
                        .Where(group => group.Select(answer => answer.OnboardingQuestionId).Distinct().Count()
                            >= totalQuestions)
                        .Select(group => group.Key);

                    instructorsQuery = request.Status == InstructorOnboardingStatusFilter.Completed
                        ? instructorsQuery.Where(instructor => completedUserIds.Contains(instructor.UserId))
                        : instructorsQuery.Where(instructor => !completedUserIds.Contains(instructor.UserId));
                }
            }

            var totalCount = await instructorsQuery.CountAsync(cancellationToken);

            var pageItems = await instructorsQuery
                .OrderBy(instructor => instructor.User.FullName)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(instructor => new
                {
                    instructor.Id,
                    instructor.UserId,
                    instructor.User.FullName,
                    Email = instructor.User.Email ?? string.Empty,
                    instructor.User.PhoneNumber
                })
                .ToListAsync(cancellationToken);

            var userIds = pageItems.Select(item => item.UserId).ToArray();

            var answers = userIds.Length == 0
                ? new List<OnboardingAnswer>()
                : await _context.OnboardingAnswers
                    .AsNoTracking()
                    .Include(answer => answer.OnboardingQuestion)
                    .Include(answer => answer.OnboardingOption)
                    .Where(answer => userIds.Contains(answer.UserId)
                        && answer.OnboardingQuestion.Audience == OnboardingAudience.Instructor)
                    .OrderBy(answer => answer.OnboardingQuestion.Order)
                    .ThenBy(answer => answer.CreatedAt)
                    .ToListAsync(cancellationToken);

            var answersByUser = answers
                .GroupBy(answer => answer.UserId)
                .ToDictionary(group => group.Key, group => group.ToArray());

            var items = pageItems.Select(item =>
            {
                var userAnswers = answersByUser.TryGetValue(item.UserId, out var found)
                    ? found
                    : Array.Empty<OnboardingAnswer>();

                var answeredQuestions = userAnswers
                    .Where(answer => answer.OnboardingQuestion.IsActive)
                    .Select(answer => answer.OnboardingQuestionId)
                    .Distinct()
                    .Count();

                var groups = userAnswers
                    .GroupBy(answer => answer.OnboardingQuestionId)
                    .Select(group => new OnboardingAnswerGroupDto
                    {
                        QuestionId = group.Key,
                        Key = group.First().OnboardingQuestion.Key,
                        Title = group.First().OnboardingQuestion.Title,
                        Answers = group.Select(answer => new OnboardingAnswerDto
                        {
                            Id = answer.Id,
                            OptionId = answer.OnboardingOptionId,
                            OptionLabel = answer.OnboardingOption?.Label,
                            OptionValue = answer.OnboardingOption?.Value,
                            NumericValue = answer.NumericValue
                        }).ToArray()
                    })
                    .ToArray();

                return new InstructorOnboardingSummaryDto
                {
                    UserId = item.UserId,
                    InstructorId = item.Id,
                    FullName = item.FullName,
                    Email = item.Email,
                    PhoneNumber = item.PhoneNumber,
                    TotalQuestions = totalQuestions,
                    AnsweredQuestions = answeredQuestions,
                    OnboardingCompleted = answeredQuestions >= totalQuestions,
                    LastSubmittedAt = userAnswers.Length > 0
                        ? userAnswers.Max(answer => answer.CreatedAt)
                        : null,
                    AnswerGroups = groups
                };
            }).ToArray();

            var result = PagginatedResult<InstructorOnboardingSummaryDto>.Create(
                items, totalCount, request.PageNumber, request.PageSize);

            return Result<PagginatedResult<InstructorOnboardingSummaryDto>>.Success(
                result,
                _localizer[LocalizationKeys.Onboarding.InstructorAnswersRetrieved].Value);
        }
    }
}
```

> If EF Core cannot translate the `completedUserIds` `GroupBy`/`HAVING` on SQL Server, replace that block with a correlated count per instructor:
> `instructorsQuery.Where(i => _context.OnboardingQuestions.Count(q => q.Audience == OnboardingAudience.Instructor && q.IsActive && _context.OnboardingAnswers.Any(a => a.UserId == i.UserId && a.OnboardingQuestionId == q.Id)) >= totalQuestions)`. Verify the generated SQL with `dotnet ef` logging before committing.

- [ ] **Step 3: Add the admin route**

In `ApiRoutes.Onboarding`, next to `AdminAnswers`:

```csharp
            public const string AdminInstructorAnswers = "admin/instructor-answers";
```

- [ ] **Step 4: Add the admin endpoint**

In `OnboardingAdminController`, add the using for the new query namespace and this action:

```csharp
        /// <summary>
        /// List approved instructors with their onboarding completion status and answers.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Onboarding.AdminInstructorAnswers)]
        [RequirePermission(AdminPermission.OnboardingRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorOnboardingSummaryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetInstructorAnswers(
            [FromQuery] GetInstructorOnboardingAnswersPagginatedQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }
```

- [ ] **Step 5: Add the localization key**

In `LocalizationKeys.Onboarding`:

```csharp
            public const string InstructorAnswersRetrieved = "Onboarding.InstructorAnswersRetrieved";
```

- [ ] **Step 6: Build**

Run: `dotnet build LMS.slnx`

Expected: `Build succeeded`.

- [ ] **Step 7: Commit**

```powershell
git add LMS.Application/Features/Onboarding/Queries/Admin/GetInstructorOnboardingAnswersPagginated LMS.API/Controllers/V1/OnboardingAdminController.cs LMS.API/Routes/V1/ApiRoutes.cs LMS.Application/Localization/LocalizationKeys.cs
git commit -m "feat(onboarding): add admin instructor onboarding answers list"
```

---

## Task 8: Localization Entries

**Files:**
- Modify: `LMS.Application/Localization/Resources/messages.en.json`

- [ ] **Step 1: Add the three keys**

Inside the `"Onboarding"` object (after `"SearchTooLong"`), add a comma and:

```json
    "InvalidAudience": "The onboarding audience is invalid.",
    "InstructorOnboardingStatusRetrieved": "Instructor onboarding status retrieved successfully.",
    "InstructorAnswersRetrieved": "Instructor onboarding answers retrieved successfully."
```

- [ ] **Step 2: Verify JSON parses**

Run:

```powershell
Get-Content LMS.Application/Localization/Resources/messages.en.json -Raw | ConvertFrom-Json | Out-Null; if ($?) { "JSON OK" }
```

Expected: `JSON OK`.

- [ ] **Step 3: Commit**

```powershell
git add LMS.Application/Localization/Resources/messages.en.json
git commit -m "chore(localization): add instructor onboarding messages"
```

---

## Task 9: Tests

**Files:**
- Create: `tests/LMS.UnitTests/InstructorOnboardingControllerSecurityTests.cs`
- Create: `tests/LMS.UnitTests/OnboardingAudienceDefaultsTests.cs`
- Modify: `tests/LMS.UnitTests/AdminOnboardingControllerSecurityTests.cs`

- [ ] **Step 1: Add the instructor controller security tests**

`InstructorOnboardingControllerSecurityTests.cs`:

```csharp
using System.Reflection;
using LMS.API.Controllers.V1;
using LMS.API.Filters;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace LMS.UnitTests
{
    public class InstructorOnboardingControllerSecurityTests
    {
        [Fact]
        public void InstructorOnboardingController_RequiresAuthenticationAndInstructorRole()
        {
            var type = typeof(InstructorOnboardingController);

            Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
            Assert.NotNull(type.GetCustomAttribute<RoleAuthorizeAttribute>());
        }

        [Theory]
        [InlineData("GetQuestions")]
        [InlineData("SubmitAnswers")]
        [InlineData("GetMyAnswers")]
        [InlineData("GetStatus")]
        public void InstructorOnboardingController_Endpoints_DoNotRequireAdminPermission(string methodName)
        {
            var method = typeof(InstructorOnboardingController).GetMethod(methodName);

            Assert.NotNull(method);
            Assert.Null(method!.GetCustomAttribute<RequirePermissionAttribute>());
        }
    }
}
```

- [ ] **Step 2: Add the admin endpoint security case**

In `AdminOnboardingControllerSecurityTests.OnboardingAdminController_Endpoints_HaveCorrectRequirePermissionAttribute`, add:

```csharp
        [InlineData("GetInstructorAnswers", AdminPermission.OnboardingRead)]
```

- [ ] **Step 3: Add default-value tests**

`OnboardingAudienceDefaultsTests.cs`:

```csharp
using LMS.Application.Features.Authentication.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Xunit;

namespace LMS.UnitTests
{
    public class OnboardingAudienceDefaultsTests
    {
        [Fact]
        public void NewOnboardingQuestion_DefaultsToLearnerAudience()
        {
            var question = new OnboardingQuestion();

            Assert.Equal(OnboardingAudience.Learner, question.Audience);
        }

        [Fact]
        public void AuthResponseDto_Defaults_DoNotRequireOnboarding()
        {
            var response = new AuthResponseDto();

            Assert.False(response.RequiresOnboarding);
            Assert.True(response.OnboardingCompleted);
            Assert.Equal(0, response.OnboardingPendingQuestions);
        }
    }
}
```

- [ ] **Step 4: Run the tests**

Run: `dotnet test --filter "FullyQualifiedName~Onboarding"`

Expected: all onboarding-related tests pass.

- [ ] **Step 5: Run the full suite**

Run: `dotnet test`

Expected: all tests pass.

- [ ] **Step 6: Commit**

```powershell
git add tests/LMS.UnitTests
git commit -m "test(onboarding): cover instructor onboarding endpoints and audience defaults"
```

---

## Task 10: Frontend Integration Guide and API Artifacts

**Files:**
- Create: `docs/onboarding-instructor-api.ar.md`
- Regenerate: `openapi/v1.json`
- Regenerate: `postman/LMS.postman_collection.json`

- [ ] **Step 1: Write the Arabic integration guide**

Create `docs/onboarding-instructor-api.ar.md` with this content:

````markdown
# أسئلة الإعداد (Onboarding) الخاصة بالمدربين

**الجمهور:** تطبيق المدرب (Mobile) ولوحة تحكم المدرب (Dashboard) ولوحة الإدارة.
**Base URL:** `https://lms-api.runasp.net/api/v1`

---

## 1. تغيير تدفق تسجيل الدخول

بعد نجاح `POST /authentication/login`، أضيفت الحقول التالية إلى الاستجابة:

```json
{
  "requiresOnboarding": true,
  "onboardingCompleted": false,
  "onboardingPendingQuestions": 3,
  "isEmailVerified": true,
  "isApproved": true,
  "canAccessDashboard": false,
  "applicationStatus": 1
}
```

**منطق التوجيه في التطبيق واللوحة:**

```
if (!canAccessDashboard) {
  if (applicationStatus !== Approved)  -> شاشة "الطلب قيد المراجعة"
  else if (requiresOnboarding)         -> شاشة أسئلة الإعداد
}
else -> الداشبورد
```

> الحقول الثلاثة متاحة أيضاً في `GET /authentication/profile`، وفي `POST /authentication/refresh-token`، وفي `GET /my-instructor-application`.
> للمدرب غير المعتمد: `requiresOnboarding = false`. للمستخدم غير المدرب: `requiresOnboarding = false` و `onboardingCompleted = true`.

---

## 2. نقاط النهاية الخاصة بالمدرب

| Method | Endpoint | الوصف |
|---|---|---|
| GET | `/teacher/onboarding` | الأسئلة النشطة الخاصة بالمدربين |
| POST | `/teacher/onboarding/answers` | إرسال/تحديث الإجابات |
| GET | `/teacher/onboarding/my-answers` | الإجابات المحفوظة |
| GET | `/teacher/onboarding/status` | حالة الإكمال |

### 2.1 جلب الأسئلة

```json
{
  "success": true,
  "data": [
    {
      "id": "11111111-1111-1111-1111-111111111111",
      "key": "teaching_experience",
      "title": "How many years have you been teaching?",
      "type": 0,
      "audience": 1,
      "order": 1,
      "minValue": null,
      "maxValue": null,
      "step": null,
      "isActive": true,
      "options": [
        { "id": "22222222-2222-2222-2222-222222222222", "label": "Less than 1 year", "value": "lt_1", "order": 1, "isActive": true }
      ]
    }
  ]
}
```

أنواع الأسئلة (`type`): `0 = SingleSelect`, `1 = MultiSelect`, `2 = Slider`.
الجمهور (`audience`): `0 = Learner`, `1 = Instructor`.

### 2.2 إرسال الإجابات

`POST /teacher/onboarding/answers`

```json
{
  "answers": [
    { "questionId": "11111111-1111-1111-1111-111111111111", "optionIds": ["22222222-2222-2222-2222-222222222222"] },
    { "questionId": "33333333-3333-3333-3333-333333333333", "numericValue": 5 }
  ]
}
```

- SingleSelect: عنصر واحد في `optionIds`.
- MultiSelect: عنصر أو أكثر.
- Slider: `numericValue` فقط.
- إعادة الإرسال تستبدل إجابات الأسئلة المرسلة فقط.

### 2.3 حالة الإكمال

`GET /teacher/onboarding/status`

```json
{
  "success": true,
  "data": {
    "onboardingRequired": true,
    "onboardingCompleted": false,
    "totalQuestions": 4,
    "answeredQuestions": 1,
    "pendingQuestionIds": ["33333333-3333-3333-3333-333333333333"]
  }
}
```

---

## 3. لوحة الإدارة

- `GET /onboarding/admin/questions?audience=1` — كل الأسئلة، مع فلتر اختياري للجمهور.
- `POST /onboarding/admin/questions` و `PUT /onboarding/admin/questions/{id}` — أضف `audience` (`0` أو `1`). عند التحديث، حذف الحقل يبقي الجمهور كما هو.
- `GET /onboarding/admin/instructor-answers` — قائمة المدربين المعتمدين مع حالة الإكمال والإجابات.

**فلاتر القائمة:** `search`, `status` (`0 = All`, `1 = Completed`, `2 = Pending`), `questionId`, `optionId`, `instructorId`, `userId`, `pageNumber`, `pageSize`.

```json
{
  "userId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "instructorId": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
  "fullName": "Ahmed Mohamed",
  "email": "ahmed@example.com",
  "phoneNumber": "+201000000000",
  "onboardingCompleted": false,
  "totalQuestions": 4,
  "answeredQuestions": 2,
  "lastSubmittedAt": "2026-11-29T10:30:00Z",
  "answerGroups": []
}
```

> الصلاحية المطلوبة: `OnboardingRead` (501).

---

## 4. ملاحظات

- الإعداد إجباري للمدرب **المعتمد** فقط؛ لا يظهر لصاحب الطلب المعلق أو المرفوض.
- إضافة سؤال جديد نشط للجمهور `Instructor` تعيد فتح الإعداد عند تسجيل الدخول التالي.
- `canAccessDashboard` يبقى `false` حتى تُجاب كل الأسئلة النشطة.
````

- [ ] **Step 2: Regenerate OpenAPI**

Run:

```powershell
.\scripts\Update-OpenApi.ps1 -Launch
```

Expected: `openapi/v1.json` updated and includes `/api/v1/teacher/onboarding` and `/api/v1/onboarding/admin/instructor-answers`.

- [ ] **Step 3: Regenerate and verify the Postman collection**

Run:

```powershell
.\scripts\Update-PostmanCollection.ps1
.\scripts\Verify-PostmanCollection.ps1
```

Expected: verification reports every OpenAPI operation is present in the collection.

- [ ] **Step 4: Commit**

```powershell
git add docs/onboarding-instructor-api.ar.md openapi/v1.json postman/LMS.postman_collection.json
git commit -m "docs(onboarding): document instructor onboarding API and sync OpenAPI/Postman"
```

---

## Task 11: Database Update and End-to-End Verification

**Files:** none (verification only)

- [ ] **Step 1: Apply the migration locally**

Run:

```powershell
dotnet ef database update --project LMS.Persistence --startup-project LMS.API
```

Expected: `Done.` and `OnboardingQuestions.Audience` exists with default `0`.

- [ ] **Step 2: Build and test the full solution**

Run:

```powershell
dotnet build LMS.slnx
dotnet test
```

Expected: build succeeds with 0 errors; all tests pass.

- [ ] **Step 3: Manual smoke test with two accounts**

1. Login as Admin, `POST /onboarding/admin/questions` with `"audience": 1`, one SingleSelect question and two options.
2. `GET /onboarding/admin/questions?audience=1` returns the new question; `?audience=0` does not.
3. Login as an approved instructor. Response must have `requiresOnboarding: true`, `onboardingCompleted: false`, `canAccessDashboard: false`.
4. `GET /teacher/onboarding` returns only instructor questions (not learner ones).
5. `POST /teacher/onboarding/answers` with the option id → 200.
6. `GET /teacher/onboarding/status` → `onboardingCompleted: true`, `pendingQuestionIds: []`.
7. Login again → `canAccessDashboard: true`, `requiresOnboarding: false`.
8. `GET /onboarding/admin/instructor-answers?status=1` shows the instructor with `onboardingCompleted: true`.
9. Attempt `POST /teacher/onboarding/answers` with a learner question id → 400 `Onboarding question was not found.`

- [ ] **Step 4: Final commit (if smoke testing produced fixes)**

```powershell
git add -A
git commit -m "fix(onboarding): address smoke-test findings"
```

Only create this commit if changes were actually made.

---

## Risks & Assumptions

- **Client-side gate.** `canAccessDashboard` is a response flag; instructor API endpoints remain callable with a token even while onboarding is pending. This matches the existing approval behavior. If hard server-side enforcement is required, add an authorization policy/middleware that checks instructor onboarding completion on `/api/v1/teacher/*` (excluding the onboarding endpoints). Flag this before shipping if the client gate is not considered sufficient.
- **Adding questions re-opens onboarding.** Any new active instructor question makes previously completed instructors pending again at next login/refresh. This is intentional but should be communicated to admins; if re-onboarding is undesired, introduce a per-question `IsRequiredForCompletion` flag later.
- **Global unique `Key`.** The same key cannot be reused across audiences; admins must use distinct keys (`goal_learner` / `goal_instructor`).
- **Audience changes on existing questions.** Moving a question between audiences does not migrate existing answers; old answers become invisible to the original audience's `my-answers` and are excluded from the new audience's completion count only if the user has not answered it. This is an admin action and is acceptable; no data loss occurs.
- **Update contract.** `UpdateOnboardingQuestionCommand.Audience` is nullable so older clients that omit it do not accidentally reset the audience to `Learner`.
- **Admin list scale.** The completion filter uses a `GROUP BY ... HAVING COUNT(DISTINCT ...)` subquery. If SQL translation fails on the target provider, use the correlated-count alternative documented in Task 7.
- **Localization.** Only `messages.en.json` exists in this repository today; add keys there. If an Arabic resource file is added later, mirror the keys.
- **No learner behavior change.** Learner endpoints explicitly pin `Audience = Learner`, so existing learner questions (backfilled as `Learner`) and clients behave exactly as before.

## Success Criteria

- [ ] Admin can create, update, list (with `audience` filter), and delete questions/options for either audience, and existing questions are treated as learner questions.
- [ ] Learner endpoints return and accept only learner-audience questions; instructor endpoints only instructor-audience questions; cross-audience submission is rejected.
- [ ] An approved instructor with pending instructor questions receives `requiresOnboarding = true` and `canAccessDashboard = false` from login, refresh, and profile; after answering all active instructor questions, both flip and dashboard access is granted.
- [ ] An instructor with no active instructor questions is not gated.
- [ ] Pending/rejected instructors are never asked to onboard.
- [ ] Admin can list approved instructors with onboarding completion status and answers, filter by completion, search, and question/option.
- [ ] `dotnet build` and `dotnet test` pass; migration applies cleanly; OpenAPI/Postman artifacts are regenerated and verified.
- [ ] `docs/onboarding-instructor-api.ar.md` documents the login routing logic and every new endpoint with request/response examples.
