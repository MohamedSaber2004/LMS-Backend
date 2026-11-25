# Support Ticket Management Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use subagent-driven-development (recommended) or executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build an end-to-end Support Ticket Management feature for Learners (Students), Instructors (Teachers), and Admins/Support Staff, matching the Sophia LMS Support Dashboard (`lms-innovation-bay.vercel.app/support`) with ticket lifecycle, conversation threads, attachments, KPI metrics, and real-time updates.

**Architecture:** Clean Architecture + CQRS (MediatR) + EF Core + SignalR Hub. Clean separation of concerns across `LMS.Domain`, `LMS.Persistence`, `LMS.Application`, and `LMS.API` with strict role-based authorization (Learner, Instructor, Admin/SubAdmin).

**Tech Stack:** ASP.NET Core Web API, Entity Framework Core, MediatR, FluentValidation, SignalR Hub, SQL Server.

---

## 1. Feature Overview & Domain Scope

Based on the UI screenshot (`lms-innovation-bay.vercel.app/support`):
1. **Tabs**:
   - `Support Tickets` (Main Ticket List & Management Dashboard)
   - `Knowledge Base & FAQs` (Existing Help Center)
   - `System Health & Uptime` (Uptime and service health telemetry)
   - `Direct Support Channels` (Live WhatsApp, Call, Email direct links)
2. **Top Metric Cards (KPIs)**:
   - **Lifetime logged tickets**: Total tickets count + percentage change over last month (`+12% this month`).
   - **Currently in progress**: Tickets in status `InProgress` + badge (`Needs attention`).
   - **Average Response/Resolution Time (SLA)**: e.g. `< 2h` + badge (`Super fast`).
   - **Resolved tickets & CSAT**: Total resolved tickets + satisfaction score percentage (`99.2% positive`).
3. **Filtering & Actions**:
   - Search: by Ticket Code (e.g. `TICK-1048`), subject, or requester name/email.
   - Status Filter: `All`, `Open`, `InProgress`, `Resolved`, `Closed`.
   - Priority Filter: `All`, `Low`, `Medium`, `High`, `Urgent`.
   - Category Filter: Curriculum & Video, Billing & Subscriptions, Student Accounts, Exams & Grading, Technical & Platform, General Inquiry.
   - `+ Create Ticket` button.
4. **Ticket Table**:
   - Ticket Code + Category pill + Subject.
   - Requester: Avatar/initials, Full Name, Subtitle (Teacher specialization / Learner).
   - Priority badge (Color coded: Urgent = Red, High = Orange, Medium = Blue/Amber, Low = Gray).
   - Status dot + label (Open = Yellow, In Progress = Blue, Resolved = Green/Purple, Closed = Gray).
   - Assigned Agent: Avatar + Name or `Unassigned`.
   - Updated: Relative time (`25m ago`, `1h ago`, etc.).
   - Action: `View` modal/page to inspect conversation, reply, update status, and attach files.
5. **Real-time / Sync**:
   - Auto-sync interval / SignalR events for instant ticket creation, replies, and status transitions.

---

## 2. File & Component Breakdown

```
LMS.Domain/
|-- Enums/
|   |-- SupportTicketStatus.cs              # Open(0), InProgress(1), Resolved(2), Closed(3)
|   |-- SupportTicketPriority.cs            # Low(0), Medium(1), High(2), Urgent(3)
|   |-- SupportTicketCategory.cs            # CurriculumAndVideo(0), BillingAndSubscriptions(1), StudentAccounts(2), ExamsAndGrading(3), TechnicalAndPlatform(4), GeneralInquiry(5)
|   +-- AdminPermission.cs                  # Add SupportTicketsRead(2101), SupportTicketsUpdate(2103), SupportTicketsAssign(2105)
|-- Entities/
|   |-- SupportTicket.cs                    # Ticket aggregate root
|   |-- SupportTicketMessage.cs             # Thread message (requester or support agent reply, internal note)
|   +-- SupportTicketAttachment.cs          # Attachments linked to ticket or message

LMS.Persistence/
|-- Configurations/
|   |-- SupportTicketConfiguration.cs
|   |-- SupportTicketMessageConfiguration.cs
|   +-- SupportTicketAttachmentConfiguration.cs
|-- LmsDbContext.cs                         # Add DbSets for SupportTickets, Messages, Attachments
+-- Migrations/                             # EF Core Migration

LMS.Application/
|-- Common/Interfaces/
|   |-- ILmsDbContext.cs                    # Expose SupportTickets, Messages, Attachments DbSets
|   +-- ISupportRealtimeNotifier.cs         # SignalR notifications for tickets
|-- Features/SupportTickets/
|   |-- DTOs/
|   |   |-- SupportTicketSummaryDto.cs      # Matches table columns in screenshot
|   |   |-- SupportTicketDetailDto.cs       # Full details + message thread
|   |   |-- SupportTicketMessageDto.cs      # Single message with sender & attachments
|   |   |-- SupportTicketKpiDto.cs          # Top KPI cards
|   |   +-- SupportTicketAttachmentDto.cs
|   |-- Commands/
|   |   |-- CreateSupportTicket/            # Learner/Instructor creates ticket
|   |   |-- AddTicketMessage/               # Requester or Support Agent reply
|   |   |-- AdminAssignTicket/              # Admin/SubAdmin assign ticket
|   |   |-- AdminUpdateTicketStatus/        # Change status (Open->InProgress->Resolved->Closed)
|   |   |-- AdminUpdateTicketPriority/      # Change priority
|   |   +-- CloseOrRateTicket/              # Requester close or submit CSAT rating
|   +-- Queries/
|       |-- GetMySupportTickets/            # Filtered by current user (Learner/Instructor)
|       |-- GetAllSupportTicketsPaginated/  # Admin full list with filters
|       |-- GetSupportTicketById/           # Details + thread (with role visibility check)
|       +-- GetSupportTicketsKpi/           # KPI metrics calculation

LMS.Infrastructure/
+-- Realtime/
    |-- Hubs/SupportTicketHub.cs            # SignalR Hub for real-time ticket events
    +-- SupportRealtimeNotifier.cs          # Implementation of ISupportRealtimeNotifier

LMS.API/
|-- Routes/V1/ApiRoutes.cs                  # Add SupportTickets endpoints
+-- Controllers/V1/
    |-- LearnerSupportTicketsController.cs  # Learner self-service
    |-- TeacherSupportTicketsController.cs  # Instructor self-service
    +-- AdminSupportTicketsController.cs    # Support staff management & KPI

docs/
+-- support-tickets-api.ar.md               # Complete Arabic frontend integration guide
```

---

## 3. Tasks Breakdown

### Task 1: Domain Enums & Entities
**Files:**
- Create: `LMS.Domain/Enums/SupportTicketStatus.cs`
- Create: `LMS.Domain/Enums/SupportTicketPriority.cs`
- Create: `LMS.Domain/Enums/SupportTicketCategory.cs`
- Modify: `LMS.Domain/Enums/AdminPermission.cs`
- Create: `LMS.Domain/Entities/SupportTicket.cs`
- Create: `LMS.Domain/Entities/SupportTicketMessage.cs`
- Create: `LMS.Domain/Entities/SupportTicketAttachment.cs`

- [x] **Step 1: Create Enums**
- [x] **Step 2: Create `SupportTicket` Entity**
- [x] **Step 3: Create `SupportTicketMessage` & `SupportTicketAttachment` Entities**

---

### Task 2: Persistence Configurations, DbContext & Migrations
**Files:**
- Create: `LMS.Persistence/Configurations/SupportTicketConfiguration.cs`
- Create: `LMS.Persistence/Configurations/SupportTicketMessageConfiguration.cs`
- Create: `LMS.Persistence/Configurations/SupportTicketAttachmentConfiguration.cs`
- Modify: `LMS.Persistence/LmsDbContext.cs`
- Modify: `LMS.Application/Common/Interfaces/ILmsDbContext.cs`

- [x] **Step 1: EF Core Entity Type Configurations**
- [x] **Step 2: Update `ILmsDbContext` & `LmsDbContext`**

---

### Task 3: Application DTOs, Mappings & FluentValidation
**Files:**
- Create: `LMS.Application/Features/SupportTickets/DTOs/SupportTicketSummaryDto.cs`
- Create: `LMS.Application/Features/SupportTickets/DTOs/SupportTicketDetailDto.cs`
- Create: `LMS.Application/Features/SupportTickets/DTOs/SupportTicketMessageDto.cs`
- Create: `LMS.Application/Features/SupportTickets/DTOs/SupportTicketKpiDto.cs`
- Create: `LMS.Application/Features/SupportTickets/DTOs/SupportTicketAttachmentDto.cs`
- Create: `LMS.Application/Features/SupportTickets/SupportTicketMapper.cs`

- [x] **Step 1: Define DTOs matching the UI**

---

### Task 4: CQRS Commands & Queries for Learners & Instructors
**Files:**
- Create: `LMS.Application/Features/SupportTickets/Commands/CreateSupportTicket/`
- Create: `LMS.Application/Features/SupportTickets/Commands/AddTicketMessage/`
- Create: `LMS.Application/Features/SupportTickets/Commands/CloseOrRateTicket/`
- Create: `LMS.Application/Features/SupportTickets/Queries/GetMySupportTickets/`
- Create: `LMS.Application/Features/SupportTickets/Queries/GetSupportTicketById/`

- [x] **Step 1: Create Ticket Command & Validator & Handler**
- [x] **Step 2: Add Reply Message Command & Validator & Handler**
- [x] **Step 3: Close or Rate Ticket Command & Handler**
- [x] **Step 4: Get My Tickets Query & Handler**

---

### Task 5: CQRS Commands & Queries for Admin & Support Staff
**Files:**
- Create: `LMS.Application/Features/SupportTickets/Commands/Admin/AdminAssignTicket/`
- Create: `LMS.Application/Features/SupportTickets/Commands/Admin/AdminUpdateTicketStatus/`
- Create: `LMS.Application/Features/SupportTickets/Commands/Admin/AdminUpdateTicketPriority/`
- Create: `LMS.Application/Features/SupportTickets/Queries/Admin/GetAllSupportTicketsPaginated/`
- Create: `LMS.Application/Features/SupportTickets/Queries/Admin/GetSupportTicketsKpi/`

- [x] **Step 1: Admin Get All Support Tickets Query**
- [x] **Step 2: Admin KPI Query**
- [x] **Step 3: Admin Management Commands**

---

### Task 6: Real-time SignalR Hub & Notifications
**Files:**
- Create: `LMS.Application/Features/SupportTickets/Hub/SupportTicketHub.cs`
- Create: `LMS.Application/Features/SupportTickets/Hub/SupportRealtimeNotifier.cs`
- Modify: `LMS.Application/DependencyInjection.cs`
- Modify: `LMS.API/Program.cs`

- [x] **Step 1: SignalR Hub Setup & Realtime Notifier**

---

### Task 7: API Controllers & Route Registration
**Files:**
- Modify: `LMS.API/Routes/V1/ApiRoutes.cs`
- Create: `LMS.API/Controllers/V1/LearnerSupportTicketsController.cs`
- Create: `LMS.API/Controllers/V1/TeacherSupportTicketsController.cs`
- Create: `LMS.API/Controllers/V1/AdminSupportTicketsController.cs`

- [x] **Step 1: Controllers implemented with role authorization**

---

### Task 8: Frontend Arabic Integration Guide
**Files:**
- Create: `docs/support-tickets-api.ar.md`

- [x] **Step 1: Document all endpoints, request/response models, enums table, SignalR events, and UI mapping**
