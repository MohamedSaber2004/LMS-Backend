# Instructor ⇄ Learner Conversation (Real-Time Chat) — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use subagent-driven-development (recommended) or executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** محادثة one-to-one بين المدرس والطالب، **فورية بالكامل عبر SignalR** بشوية hubs، برسائل نصية ومرفقات (`Image` / `Video` / `Audio` / `Document`)، مع عدّاد غير مقروء، وقائمة محادثات تتحدّث من بره، و`join`/`leave` للمحادثة نفسها.

**Architecture:** ASP.NET Core 8 + Clean Architecture / CQRS (MediatR). **نفس الـ Commands والـ Queries بتاعة الـ REST هي اللي الـ Hubs بتنادي عليها** — فالـ validation والـ gating في مكان واحد مهما اختلف النقل. EF Core / SQL Server، رسائل localized بالكامل، والردود كلها مغلفة في `ApiResponse<T>`.

**Tech Stack:** .NET 8, C#, EF Core 8.0.33, MediatR 8.1.0, FluentValidation 8.6.3, **ASP.NET Core SignalR**, Asp.Versioning, JWT Bearer.

**باكدج مطلوب:** مفيش. `SignalR` جوه الـ shared framework — `LMS.API.csproj` بـ `Sdk="Microsoft.NET.Sdk.Web"` و`LMS.Application.csproj` فيه `<FrameworkReference Include="Microsoft.AspNetCore.App" />` ([LMS.Application.csproj:12](file:///E:/LMS/LMS.Application/LMS.Application.csproj#L12)). فكل اللي محتاجينه `AddSignalR()` و`MapHub<>()` من غير أي `PackageReference`.

---

## 1. القرارات

| القرار | الاختيار |
| :--- | :--- |
| النقل | **SignalR كامل** (`AddSignalR` + `MapHub`)، والـ REST يفضل موجود للتحميل الأولي ولرفع المرفقات وللـ recovery |
| عدد الـ Hubs | **اتنين**: `ConversationsHub` للقائمة من بره + `ConversationHub` للمحادثة نفسها |
| الحالة الحيّة للاتصالات | **Singleton services فيها dictionaries** (`ConcurrentDictionary`) — للـ presence والـ typing والـ targeted push |
| المرفقات | من الـ enum الموجود `MediaKind` — والرفع بيحصل على الـ endpoint الموجود **قبل** إرسال الرسالة (مش multipart فوق WebSocket) |
| الـ gating | لسه مشتق من دورة حياة الجلسة (بند 3)، ومش مرتبط بـ `BookingStatus` |

> ⚠️ **التكلفة المقبولة من قرار SignalR** (مش اعتراض، بس لازم تكون مكتوبة): الـ dictionaries هتتفرط مع كل app-pool recycle، ومع أي scale-out هتبقى كل نسخة سيرفر شايفة نص المستخدمين. لحد اللحظة دي نشر on-node (IIS In-Process على `lms-api.runasp.net`) فمش محتاج backplane — لكن أي إضافة نسخة تانية لازم تجبر Redis backplane. راجع بند 10.

**تصحيح لازم للوثيقة الأصلية** في [docs/TEACHER-APP-BACKEND-IMPLEMENTATION-PLAN.md:142](file:///E:/LMS/docs/TEACHER-APP-BACKEND-IMPLEMENTATION-PLAN.md#L142): هي بتعرّف الحجز الساري بأنه "حصة مستقبلية **مؤكدة**". في الكود `booking.Confirm()` بيتنادى لحظة الإنشاء ([CreateBookingCommandHandler.cs:109](file:///E:/LMS/LMS.Application/Features/Sessions/Commands/CreateBooking/CreateBookingCommandHandler.cs#L109))، و`session.Confirm()` بيحصل في تلات حالات بس: الحصة التجريبية (`:113`)، الدفع ([PaySessionCommand.cs:88](file:///E:/LMS/LMS.Application/Features/Sessions/Commands/PaySession/PaySessionCommand.cs#L88))، وجدولة الأدمن للدرس ([ScheduleLessonSessionCommandHandler.cs:60](file:///E:/LMS/LMS.Application/Features/Courses/Commands/Admin/ScheduleLessonSession/ScheduleLessonSessionCommandHandler.cs#L60)). يعني الحجز اللي لسه مدفوعش بيفضل `Pending`، فبناء البوابة على `Confirmed` هيدي محادثات مقفولة بالغلط.

---

## 2. الموديل العام للطبقات

```
Hubs (LMS.API/Hubs)                REST (LMS.API/Controllers/V1)
   │  same MediatR IRequest/IQuery  │
   └───────────────┬────────────────┘
                   ▼
   Handlers + Validators (LMS.Application/Features/Conversations)
                   │  كل التحقق هنا، مش في الـ Hub
                   ▼
   ILmsDbContext (Conversations / ConversationMessages / ConversationParticipants)
                   │
                   ▼
   IConversationNotifier  ──► GroupService (Singleton, dictionaries) ──► IHubContext<...>
```

**القاعدة الذهبية:** الـ Hub أعمى منطقياً. وظيفته تلات حاجات بس: يبني `ClaimsPrincipal` الصح، ينادي `Mediator.Send(...)`، ويحوّل الـ `Result<T>`/الـ Exceptions لـ `ApiResponse<T>`. أي `if` بيعرف معناه "المحادثة دي مقفولة" = غلط، ده مكانه في الـ validator.

---

## 3. قاعدة الفتح / الإغلاق: مشتقة (Derived) مش مخزّنة

**مفيش عمود `Status` على `Conversations` ومفيش Hangfire job للمحادثة.** الحالة تتحسب جوه الاستعلام:

```
Active(conversation) = EXISTS
    SessionBooking b JOIN Session s ON b.SessionId = s.Id
    WHERE b.LearnerId    = conversation.LearnerId
      AND s.InstructorId = conversation.InstructorId
      AND b.HoldsSeat()                        -- Pending أو Confirmed (SessionBooking.cs:50)
      AND s.Status NOT IN (Cancelled, NoShow)
      AND s.EndsAtUtc > @now                   -- لسه جاية أو شغّالة
```

- الحصة اكتملت/أُلغيت ومفيش غيرها حية → `Closed` أوتوماتيك ومن غير أي write.
- حجز جديد لنفس الثنائي → رجع `Active` أوتوماتيك.
- `Closed` بيمنع **الإرسال والتعديل** (`403`)؛ القراءة والـ hubs شغّالة عادي.
- بيتحسب في دالة واحدة `ConversationValidation.ResolveStateAsync(...)` — أي تكرار ليها في أكتر من هاندلر = غلط.

> **قرار مفتوح (A):** هل `LearnerPackage` النشط (`IsActive && RemainingHours > 0`) لنفس الثنائي يُعدّ علاقة حية؟ الترجيح أيوه، لأن كشف "طلابي" بيحتسب مشتركي الباكج كطلاب أصلاً ([GetTeacherLearnersQueryHandler.cs](file:///E:/LMS/LMS.Application/Features/InstructorProfile/Queries/GetTeacherLearners/GetTeacherLearnersQueryHandler.cs)).

---

## 4. نموذج البيانات (3 جداول)

كل الكيانات ترث `BaseEntity<Guid>` ([BaseEntity.cs:6](file:///E:/LMS/LMS.Domain/Common/BaseEntity.cs#L6)) فتاخد بالمجان `CreatedAt/CreatedBy/UpdatedAt/DeletedAt/IsDeleted/IsActive` + `Version` كـ `[Timestamp]`، والـ audit بيكتب مركزياً في [LmsDbContext.cs:92](file:///E:/LMS/LMS.Persistence/LmsDbContext.cs#L92).

### 4.1 `Conversation`

| العمود | النوع | FK | ملاحظة |
| :--- | :--- | :--- | :--- |
| `InstructorId` | `Guid` | `Instructors.Id` | `DeleteBehavior.Restrict` |
| `LearnerId` | `Guid` | `Learners.Id` | `DeleteBehavior.Restrict` |

Index: `UNIQUE (InstructorId, LearnerId) WHERE IsDeleted = 0`. Navigation: `Messages`, `Participants`.

### 4.2 `ConversationMessage`

| العمود | النوع | FK / ملاحظة |
| :--- | :--- | :--- |
| `Seq` | `bigint` IDENTITY | عدّاد عالمي تصاعدي = الـ cursor الوحيد. `Id` **مش صالح** لأنه `Guid.NewGuid()` في [BaseEntity.cs:69](file:///E:/LMS/LMS.Domain/Common/BaseEntity.cs#L69) |
| `ConversationId` | `Guid` | → `Conversations.Id`، `Cascade` |
| `SenderUserId` | `Guid` | → `ApplicationUsers.Id`، `Cascade` (المرسل مستخدم، مش Instructor/Learner id) |
| `Body` | `nvarchar(2000)` | `null` لو الرسالة مرفق بس |
| `MediaKind` | `int?` | من [MediaKind.cs](file:///E:/LMS/LMS.Domain/Enums/MediaKind.cs): `Image=0, Video=1, Audio=2, Document=3`. **مفيش قيمة اسمها `File`** — "الملف العادي" هو `Document`، ومش ه نضيف قيمة جديدة للـ enum الموجود |
| `AttachmentUrl` | `nvarchar(1000)` nullable | المسار اللي رجّعته خدمة الـ attachments الجاهزة |
| `AttachmentName` | `nvarchar(255)` nullable | للاسم المعروض |
| `EditedAt` | `DateTime?` | للتعديل (`update message`) |

فهارس: `(ConversationId, Seq)` — بيخدم الـ pagination والـ unread والـ sync.

**مفيش عمود `Deleted` خاص بالرسالة** — الـ soft delete الجاهز في `BaseEntity.IsDeleted` + `MarkAsDeleted()` ([BaseEntity.cs:39](file:///E:/LMS/LMS.Domain/Common/BaseEntity.cs#L39)) كفاية، مع `HasQueryFilter(!IsDeleted)` فالرسالة المحذوفة بتختفي من كل الاستعلامات والـ `sync` أوتوماتيك. الـ DTO بيعرض `IsDeleted` للـ realtime event بس (عشان الفرونت يشيل البلونة) من `MarkAsDeleted` metadata.

### 4.3 `ConversationParticipant`

| العمود | النوع | ملاحظة |
| :--- | :--- | :--- |
| `ConversationId` | `Guid` | → `Conversations.Id`، `Cascade` |
| `UserId` | `Guid` | → `ApplicationUsers.Id`، `Cascade` |
| `LastReadSeq` | `bigint` | آخر `Seq` قرأه العضو → منه الـ unread |
| `LastReadAt` | `DateTime` | `AppNow` |

Index: `UNIQUE (ConversationId, UserId)` — صفين لكل محادثة.

```
UnreadCount(conversation, me) = COUNT(Messages)
    WHERE ConversationId = x AND Seq > me.LastReadSeq AND SenderUserId <> me
```

**التوقيت:** كل `DateTime` بيعدي على الـ `ValueConverter` في [LmsDbContext.cs:68-89](file:///E:/LMS/LMS.Persistence/LmsDbContext.cs#L68) اللي بيوحّد لـ UTC — نفس باقي المشروع، مفيش convention جديدة.

---

## 5. المرفقات: إعادة استخدام الموجود من غير أي سطر رفع جديد

رفع الملف **مش بيتم فوق الـ Hub**. الترتيب المعتمد:

1. الفروند ينادي `POST /api/v1/attachments/upload` الموجود أصلاً ([AttachmentsController.cs:34](file:///E:/LMS/LMS.API/Controllers/V1/AttachmentsController.cs#L34)) بـ `{ File, MediaType, Place }` → بيرجّع `Result<string>` فيه المسار المخزّن.
2. الفروند يبعت الـ `SendMessage` فوق الـ Hub وفيه `{ Body, MediaKind, AttachmentUrl, AttachmentName }`.

الأسباب: `IFormFile` مش بيسافر JSON فوق WebSocket، والـ validators/الـ MIME checks في [BaseFileService.cs](file:///E:/LMS/LMS.Infrastructure/Services/Attachments/BaseFileService.cs) و`ImageValidator`/`VideoValidator`/`AudioValidator`/`FileValidator` جاهزة ومتغطّية بـ `UploadAttachmentCommandValidator`، وسقف الحجم مضبوط خلاص في [Program.cs:303-307](file:///E:/LMS/LMS.API/Program.cs#L303) (`FormOptions` + Kestrel = 4 GB).

`Place` = `(int)MediaKind` — ده الإتفاق المستخدم في كل المشروع ([UserAccountDeletionService.cs:12-14](file:///E:/LMS/LMS.Application/Common/Services/UserAccountDeletionService.cs#L12)، [AddLessonCommandHandler.cs:15-16](file:///E:/LMS/LMS.Application/Features/Courses/Commands/Admin/AddLesson/AddLessonCommandHandler.cs#L15)) وبيحوّل لـ مجلد في [UploadPaths.GetPath](file:///E:/LMS/LMS.Application/Common/Services/UploadPaths.cs): `0=Images 1=Videos 2=Audios 3=Documents`. فمحتاجين سطر واحد في الـ validator: `Place == (int)MediaType`.

قواعد إضافية في `SendMessage` validator: `Body` أو `AttachmentUrl` (واحد منهم على الأقل)؛ لو `MediaKind` = `Document` يبقى الاسم مطلوب؛ الـ URL لازم يبدأ بمسار الـ uploads المعتمد (منع أي رابط خارجي = منع phishing داخل المحادثة).

---

## 6. طبقة الـ SignalR

### 6.1 التسجيل — [Program.cs](file:///E:/LMS/LMS.API/Program.cs)

- [ ] `builder.Services.AddSignalR(options => ...)` بعد `AddApplication/AddInfrastructure/AddPersistence` (حوالي [Program.cs:146](file:///E:/LMS/LMS.API/Program.cs#L146)).
- [ ] `options.KeepAliveInterval` / `ClientTimeoutInterval` من `ConversationOptions` بدل الـ hardcoded.
- [ ] **مهم:** `.AddJsonProtocol(p => { p.PayloadSerializerOptions.Converters.Add(new IsoUtcDateTimeConverter()); p.PayloadSerializerOptions.Converters.Add(new IsoUtcNullableDateTimeConverter()); })` — لأن الـ `AddJsonOptions` بتاع MVC ([Program.cs:268](file:///E:/LMS/LMS.API/Program.cs#L268)) **ما بيطبّقش** على payloads الـ Hub. من غيره، التاريخ فوق الـ Hub هيرجع بكسور عشرية بينما الـ REST بيرجع `yyyy-MM-dd'T'HH:mm:ss'Z'` ([DateTimeHelper.cs:7](file:///E:/LMS/LMS.Application/Common/Helpers/DateTimeHelper.cs#L7)) — اختلاف شكل نفس الحقل بين نقلين.
- [ ] تسجيل الـ registries كـ **Singleton** (بند 6.5).
- [ ] `app.MapHub<ConversationsHub>("/hubs/conversations")` و`app.MapHub<ConversationHub>("/hubs/conversation")` **قبل** `app.RunAsync()` جنب `app.MapControllers()` ([Program.cs:460](file:///E:/LMS/LMS.API/Program.cs#L460)).
- [ ] مسارات الـ hubs تتحط في `ApiRoutes` كـ class `Conversations.Hub` عشان ما تتكرّرش كـ strings في 4 أماكن.

### 6.2 ربط الـ JWT — [LMS.Infrastructure/DependencyInjection.cs](file:///E:/LMS/LMS.Infrastructure/DependencyInjection.cs) (`AddJwtBearer`)

الـ JS client ما يقدرش يحط `Authorization` header فوق WebSocket handshake، فلازم:

- [ ] `OnMessageReceived` قبل الـ `OnAuthenticationFailed` الموجود: لو المسار بيبدأ بـ `/hubs/` وخد الـ `access_token` من `context.Request.Query`، يعيّنه في `context.Token`. من غير الخطوة دي كل اتصالات الـ Hub هتترفض `401` حتى مع توكن سليم.
- [ ] `[Authorize]` على الـ hubs — بيشتغل لأن الـ Hub بيمرّ على auth middleware بعد `app.UseAuthentication()` ([Program.cs:443](file:///E:/LMS/LMS.API/Program.cs#L443)).
- [ ] **فخ:** `OnTokenValidated` الموجود بيعمل `userManager.FindByIdAsync` + مقارنة `TokenVersion` على **كل طلب**. مع WebSockets ده مرة واحدة للـ handshake (رخيص)، لكن مع **long-polling fallback** بيحصل كل poll → استعلام على `AspNetUsers` كل 15 ثانية لكل مستخدم متصل. لازم نراقب وبعدين نفكر في cache. مسجّل في بند 10.
- [ ] `OnChallenge` بيكتب JSON body ([DependencyInjection.cs](file:///E:/LMS/LMS.Infrastructure/DependencyInjection.cs) — `context.HandleResponse()` + `WriteAsync`) — ده تمام على `/negotiate` لكنه ما بيقدرش على WebSocket upgrade؛ الـ connection هتتقفل `1008` من غير payload. الفرونت يقرأ الخطأ من `/negotiate` مش من الـ socket.
- [ ] `SecurityHeaders` middleware وCORS: الـ policy أصلًا `SetIsOriginAllowed(_ => true) + AllowAnyHeader + AllowCredentials` ([Program.cs:248-262](file:///E:/LMS/LMS.API/Program.cs#L248)) فمطلوبش تعديل — لكن `UseCors` لازم يفضل **قبل** `UseRouting`/map بتاع الـ hubs، وهو كده فعلاً ([Program.cs:438](file:///E:/LMS/LMS.API/Program.cs#L438)).

### 6.3 الأدوار: `RoleAuthorizeAttribute` **ما بيخدمش على الـ Hubs**

[RoleAuthorizeAttribute.cs:14](file:///E:/LMS/LMS.API/Filters/RoleAuthorizeAttribute.cs#L14) بيطبّق `IAuthorizationFilter` وبيشتغل على `AuthorizationFilterContext` بتاع MVC — أي حاجة على الـ Hub ما ليهاش effect. فالمنطق لازم يتنقل:

- [ ] استخراج `UserTypeGuard.HasAccess(ClaimsPrincipal user, params UserType[] required)` في `LMS.Application/Common/Security/` — بتنسخ منطق فحص الـ bit flag من `RoleAuthorizeAttribute.OnAuthorization` بالضبط (بما فيهم حالة `Learner = 0` و`SubAdmin` كـ flag).
- [ ] `RoleAuthorizeAttribute` يتنادي عليها (refactor مش إعادة كتابة، والسلوك ثابت).
- [ ] الـ hubs بينادوها في `OnConnectedAsync` وعلى كل method حساسة، والرفض `context.AbortAsync()` / `throw new HubException(localized Forbidden)`.

### 6.4 جسر `HttpContext` — من غير ده كل الـ Handlers هتشتغل بـ `UserId = Guid.Empty`

[CurrentUserService.cs:18](file:///E:/LMS/LMS.API/Services/CurrentUserService.cs#L18) بيقرأ `_httpContextAccessor.HttpContext?.User`. جوه الـ Hub (خصوصاً فوق WebSocket وفي أي broadcast من بره الـ invocation) الـ AsyncLocal تبع الـ accessor مش مضمون، وكل هاندلر بيعتمد على `ActorOwnership.ResolveLearnerIdAsync(_context, _currentUserService.UserId, ...)` هيرمي `ForbiddenException(LearnerProfileMissing)` من غير ما يفهم حد. الحل:

- [ ] `SignalRContextFilter : IHubFilter` في `LMS.API/Hubs/Filters/`: قبل كل method invocation يعمل `accessor.HttpContext = context.GetHttpContext()` ويرجّعها `null` في `finally`.
- [ ] تسجيله: `options.AddHubFilter<SignalRContextFilter>()` جوه `AddSignalR`.
- [ ] **ممنوع** الاعتماد على `CorrelationId` أو `Device` الجايين من الـ accessor جوه الـ Hub — على WebSocket بيروحوا لطلب الـ upgrade القديم. أي logging للحلقة دي ياخد `Context.ConnectionId`.

### 6.5 الـ Services اللي فيها dictionaries (Singletons)

`LMS.API/Hubs/GroupService.cs` + `PresenceService.cs` — كلهم `ConcurrentDictionary`، مسجّلين `AddSingleton` في `Program.cs`:

| الـ Service | الـ Dictionary | الاستخدام |
| :--- | :--- | :--- |
| `IUserConnectionRegistry` | `ConcurrentDictionary<Guid userId, ConcurrentDictionary<string connectionId, byte>>` + عكسها `ConcurrentDictionary<string connectionId, Guid userId>` | `user:{userId}` group + معرفة المستخدم أونلاين ولا لأ + إرسال موجّه |
| `IConversationMemberRegistry` | `ConcurrentDictionary<Guid conversationId, ConcurrentDictionary<string connectionId, Guid userId>>` | مين جوه المحادثة دي دلوقتي (للـ typing وللـ read receipt الفوري) |
| `ITypingThrottle` | `ConcurrentDictionary<(Guid,Guid), DateTime>` | آخر typing ping لكل عضو في كل محادثة (منع إغراق الـ group) |

APIs المطلوبة: `TrackConnection/UntrackConnection/IsOnline/OnlineUserIds/TrackMember/UntrackMember/Throttletyping`.

- [ ] `OnConnectedAsync` يسجّل، `OnDisconnectedAsync` يشيل، ولو الـ dictionary اتفرّغ يشيل الـ key نفسه (منع تسرّب الذاكرة — ده singleton عاش طول عمر العملية).
- [ ] **فخ DI:** Singleton ما بيقدرش يأخذ `ILmsDbContext` (scoped). فلو عايز تقرأ من الـ DB جوه الـ registry لازم `IServiceScopeFactory`. الأفضل خالص: الـ registry **مش بيلمس الـ DB** — القراءة تتعمل في الـ handlers، والـ registry مجرد حالة لحظية.
- [ ] الـ push بعد نجاح أي command بيتم من خلال abstraction في الـ Application: `IConversationNotifier` (interface) و`SignalRConversationNotifier` (تطبيقها في `LMS.API` بيستخدم `IHubContext<...>`). السبب: الـ Handlers ساكنة في `LMS.Application` وما ينفعش ترجع تعتمد على `LMS.API`.

### 6.6 `ConversationsHub` — `/hubs/conversations` (القائمة من بره)

`[Authorize]` + فحص `UserType.Instructor | UserType.Learner`. في `OnConnectedAsync`: `Groups.AddToGroupAsync("user:" + userId)` و`IConversationNotifier` بتنادي على الـ group ده.

| Hub method | بينادي | Server event للطرف التاني |
| :--- | :--- | :--- |
| `StartConversation(StartConversationCommand)` | نفس الـ command بتاع `POST /conversations` | `conversationStarted` |
| `GetConversations(GetConversationsQuery)` | Pagination + بحث + فلتر الحالة | — |
| `GetConversationById(GetConversationByIdQuery)` | تفاصيل محادثة واحدة | — |
| `DeleteConversation(DeleteConversationCommand)` | soft delete للثنائي | `conversationDeleted` |
| `GetUnreadCount(GetConversationsUnreadCountQuery)` | إجمالي الجرس | `unreadChanged` |

**أحداث صادرة من الـ hub ده:** `conversationStarted`, `conversationUpdated` (آخر رسالة غيّرت الـ preview), `conversationDeleted`, `unreadChanged`, `presenceChanged` (أونلاين/أوفلاين للطرف التاني، من `IUserConnectionRegistry`).

### 6.7 `ConversationHub` — `/hubs/conversation` (المحادثة نفسها)

`OnConnectedAsync` ما بينضمش لأي حاجة — الانضمام صريح:

| Hub method | بينادي | ملاحظات |
| :--- | :--- | :--- |
| `Join(Guid conversationId)` | فحص العضوية (`ConversationParticipant`) ثم `Groups.AddToGroupAsync("conversation:" + id)` | الرفض `HubException` بنص localized |
| `Leave(Guid conversationId)` | `Groups.RemoveFromGroupAsync` + تحديث الـ registry | |
| `SendMessage(SendConversationMessageCommand)` | `{ Body, MediaKind?, AttachmentUrl?, AttachmentName? }` | `messageReceived` للعضو التاني + `unreadChanged` + `conversationUpdated` |
| `UpdateMessage(UpdateConversationMessageCommand)` | تعديل نص في حدود `Conversation:EditWindowMinutes` | `messageUpdated` |
| `DeleteMessage(DeleteConversationMessageCommand)` | soft delete | `messageDeleted` |
| `GetMessages(GetConversationMessagesQuery)` | `?beforeSeq` / `pageSize` | الـ pagination التنازلي الجاهز |
| `GetMessageDetails(GetConversationMessageByIdQuery)` | رسالة واحدة بالتفاصيل والمرفق | |
| `MarkRead(MarkConversationReadCommand)` | `{ lastReadSeq }` | `readChanged` للطرف التاني في نفس اللحظة |
| `NotifyTyping(Guid conversationId)` | لا ينادي handler — بينشر `typing` للغيره فقط | من `ITypingThrottle` |

**الـ group naming:** `conversation:{conversationId}` — العضوية بتتتحقق في `Join` وفي كل method بتاخد `conversationId` (من `Context.User` + الـ DB، مش من الـ client). أي method بتستقبل `conversationId` **لازم** تعدي على فحص العضوية؛ الاعتماد على إن العميل "منضمش" = ثغرة.

### 6.8 تحويل الأخطاء — من غير كده العميل يستقبل `HubException` غامضة

كل الـ validation والـ gating بترمي Exceptions ([ValidationBehaviour.cs:33](file:///E:/LMS/LMS.Application/Common/Behaviours/ValidationBehaviour.cs#L33) بترمي `FluentValidation.ValidationException`، والـ handlers بترمي `NotFoundException`/`ForbiddenException`/`BadRequestException`) والترجمة لـ JSON بتتم في [CustomExceptionHandlerMiddleware.cs:73-259](file:///E:/LMS/LMS.API/Middlewares/CustomExceptionHandlerMiddleware.cs#L73) — **وده middleware تبع الـ HTTP pipeline ولا يعمل على invocation بتاع SignalR**. لو سِبناها، الفرونت ياخد exception خام بنصها الإنجليزي ومفيش `ApiResponse` envelope.

- [ ] استخراج `IErrorResponseMapper` (أو static `ExceptionResponseMapper`) بنفس switch cases الموجود في الـ middleware، مكانه `LMS.Application/Common/Models/` أو `LMS.API/Services/`.
- [ ] `CustomExceptionHandlerMiddleware` يتنادي عليها (مش إعادة كتابة، توحيد مصدر).
- [ ] `ConversationHubBase : Hub` فيه `protected async Task<ApiResponse<T>> Invoke<T>(Func<Task<Result<T>>>)` بيلف الـ call في `try/catch` → الـ mapper. كل الـ hub methods بيرجعوا `ApiResponse<T>` — **نفس شكل الـ REST بالظبط**، فالفرونت ياكلد parse واحد.

---

## 7. سطح الـ REST (نفس الـ Commands، للتحميل الأولي والمرفقات والـ recovery)

`/api/v1/conversations` بـ `[RoleAuthorize(UserType.Instructor, UserType.Learner)]` — سطح واحد للدورين زي [LiveClassesController.cs](file:///E:/LMS/LMS.API/Controllers/V1/LiveClassesController.cs)؛ ممنوع توأم `teacher/conversations` + `learner/conversations` لأن البيانات والشكل واحد.

| Method | Route | المقابل في الـ Hub |
| :--- | :--- | :--- |
| `GET` | `/api/v1/conversations` | `GetConversations` |
| `POST` | `/api/v1/conversations` | `StartConversation` |
| `GET` | `/api/v1/conversations/{id:guid}` | `GetConversationById` |
| `DELETE` | `/api/v1/conversations/{id:guid}` | `DeleteConversation` |
| `GET` | `/api/v1/conversations/{id:guid}/messages?beforeSeq=&pageSize=` | `GetMessages` |
| `POST` | `/api/v1/conversations/{id:guid}/messages` | `SendMessage` |
| `GET` | `/api/v1/conversations/{id:guid}/sync?sinceSeq=` | **REST فقط** — catch-up بعد انقطاع الـ socket |
| `GET` | `/api/v1/conversations/messages/{messageId:guid}` | `GetMessageDetails` |
| `PUT` | `/api/v1/conversations/messages/{messageId:guid}` | `UpdateMessage` |
| `DELETE` | `/api/v1/conversations/messages/{messageId:guid}` | `DeleteMessage` |
| `POST` | `/api/v1/conversations/{id:guid}/read` | `MarkRead` |
| `GET` | `/api/v1/conversations/unread-count` | `GetUnreadCount` |

`sync?sinceSeq=` مطلوب حتى مع SignalR: الـ socket بينقطع (recycle، انتقال شبكة) والفرونت لازم يلحق الفرق باستخدام `Seq`. ده سعره استعلام واحد بـ `WHERE Seq > @since`.

**Pagination:** `PagginatedResult<T>` الجاهز ([PagginatedResult.cs](file:///E:/LMS/LMS.Application/Common/Models/PagginatedResult.cs) — سقف 50). **الردود:** `Result<T>` → `FromResult` ([BaseController.cs:32](file:///E:/LMS/LMS.API/Controllers/BaseController.cs#L32)).

---

## 8. التحقق (كله في الـ Validators، حتى للطلبات الجاية من الـ Hub)

`ValidationBehaviour` مسجّل في الـ pipeline ([DependencyInjection.cs:123](file:///E:/LMS/LMS.Application/DependencyInjection.cs#L123)) فبيتنفذ تلقائياً مهما كان المصدر — REST أو Hub. الترتيب بـ `Cascade(CascadeMode.StopOnFirstFailure)`:

1. `Body` ≤ `Conversation:MaxBodyLength` (2000)؛ `Body` أو `AttachmentUrl` أحدهما موجود.
2. `MediaKind` ∈ `Enum.GetValues<MediaKind>()` — أي قيمة بره `Image/Video/Audio/Document` ترفض، **من غير ما نضيف قيمة جديدة للـ enum**.
3. لو فيه `AttachmentUrl`: `Place` مطابق لـ `(int)MediaKind`، والمسار من مسار الـ uploads المعتمد.
4. **العضوية:** المستخدم الحالي في `ConversationParticipants` → و إلا `ForbiddenException`.
5. **الحالة:** لو `Closed` → `403` بنص يسمّي الحالة الحقيقية والـ timestamp الفعلي:
   `Conversations.SendMessageBlockedSessionEnded` → `"This chat is read-only: the last session with {0} ended at {1} and there is no upcoming session. Book a new session to resume the conversation."`
6. **Anti-spam:** `Conversation:MaxMessagesPerMinute` + `Conversation:MinSecondsBetweenMessages` بقراءة آخر رسائل المرسل. ما نعتمدش على `UseIpRateLimiting()` ([Program.cs:458](file:///E:/LMS/LMS.API/Program.cs#L458)) لأنه بالـ IP — ومستخدمين ورا نفس الـ NAT بيتعاقبوا مع بعض.
7. `UpdateMessage`: المرسل = المالك، وداخل `EditWindowMinutes`، والمحادثة لسه `Active`.
8. `DeleteMessage`: المرسل أو علاقة حية؛ الـ soft delete عبر `MarkAsDeleted(userId)` ([BaseEntity.cs:39](file:///E:/LMS/LMS.Domain/Common/BaseEntity.cs#L39)).
9. `DeleteConversation`: من الطرفين واحد بس يكفى، وده `MarkAsDeleted` على الـ `Conversation` + الـ participants، والرسائل يفضلوا للمرجعية القانونية؟ → **قرار مفتوح (F)**.

كل رسالة جديدة = constant في `LocalizationKeys.Conversations` + مدخل في [messages.en.json](file:///E:/LMS/LMS.Application/Localization/Resources/messages.en.json). ⚠️ `messages.ar.json` مش موجود في الريبو فالإضافة هتروح في `en` بس لحد ما تقرر ترجّعه — ولو رجعناه يبقى نفس النص الإنجليزي في الملفين.

---

## 9. File Structure Map

### LMS.Domain
- Create: `Entities/Conversation.cs`, `Entities/ConversationMessage.cs`, `Entities/ConversationParticipant.cs`
- مفيش enum جديد: `MediaKind` موجود، و`ChatState` بيتعبّر عنه بـ `ConversationState { Closed = 0, Active = 1 }` في `Enums/ConversationState.cs` للـ DTO بس (مش عمود في القاعدة).

### LMS.Persistence
- Create: `Configurations/ConversationConfiguration.cs`, `ConversationMessageConfiguration.cs`, `ConversationParticipantConfiguration.cs`
- Modify: `LmsDbContext.cs` → 3 `DbSet`
- Create: `Migrations/<ts>_AddConversations.cs` (إضافة محضة)

### LMS.Application
- Modify: `Common/Interfaces/ILmsDbContext.cs` → 3 `DbSet`
- Create: `Common/Options/ConversationOptions.cs` (`SectionName="Conversation"`: MaxBodyLength, MaxMessagesPerMinute, MinSecondsBetweenMessages, EditWindowMinutes, KeepAliveSeconds, ClientTimeoutSeconds)
- Create: `Common/Security/UserTypeGuard.cs` (منطق فحص الـ `UserTypes` bit flag المستخرج من `RoleAuthorizeAttribute`)
- Create: `Common/Interfaces/IConversationNotifier.cs`
- Create: `Features/Conversations/DTOs/*.cs` (`ConversationDto`, `ConversationListItemDto`, `ConversationMessageDto`, `ConversationSyncDto`, `UnreadCountDto`, `SendMessageResultDto`)
- Create: `Features/Conversations/ConversationValidation.cs` (الحالة المشتقة + فحص العلاقة + العضوية)
- Create: `Features/Conversations/Commands/{StartConversation,SendConversationMessage,UpdateConversationMessage,DeleteConversationMessage,MarkConversationRead,DeleteConversation}/*`
- Create: `Features/Conversations/Queries/{GetMyConversations,GetConversationById,GetConversationMessages,GetConversationMessageById,SyncConversations,GetConversationsUnreadCount}/*`
- Modify: `DependencyInjection.cs` → سطور `AddTransient<IValidator<...>>` اليدوية + `Configure<ConversationOptions>`
- Modify: `Localization/LocalizationKeys.cs` + `Localization/Resources/messages.en.json`
- Modify: **`Common/Services/UserAccountDeletionService.cs`** (بند 11 Task 7.8)

### LMS.Infrastructure
- Modify: `DependencyInjection.cs` → `OnMessageReceived` للـ `access_token` جوه `AddJwtBearer`

### LMS.API
- Create: `Hubs/ConversationsHub.cs`, `Hubs/ConversationHub.cs`, `Hubs/ConversationHubBase.cs`
- Create: `Hubs/Filters/SignalRContextFilter.cs`
- Create: `Hubs/Services/{IUserConnectionRegistry,IConversationMemberRegistry,ITypingThrottle}.cs` + implementations
- Create: `Services/ConversationNotifier.cs` (تطبيق `IConversationNotifier` على `IHubContext`)
- Modify: `Program.cs` → `AddSignalR` + `AddJsonProtocol` + `AddHubFilter` + Singleton registries + `MapHub` × 2
- Modify: `Filters/RoleAuthorizeAttribute.cs` → ينادي `UserTypeGuard`
- Modify: `Middlewares/CustomExceptionHandlerMiddleware.cs` → ينادي `ExceptionResponseMapper`
- Modify: `Routes/V1/ApiRoutes.cs` → `public static class Conversations` (routes + `Hub` + `/hubs/...` paths)
- Create: `Controllers/V1/ConversationsController.cs`

### docs
- Create: `docs/plans/README-CONVERSATIONS-FRONTEND.md` — تسليم الفرونت بالعربي (بند 13)

---

## 10. Tasks

### Task 1: الكيانات + الـ Configurations + الـ DbSets
- [ ] `Conversation.cs`: `InstructorId`/`LearnerId` بـ `private set` + `static Create(...)` + navigations، بنفس نمط [CourseEnrollment.cs](file:///E:/LMS/LMS.Domain/Entities/CourseEnrollment.cs).
- [ ] `ConversationMessage.cs`: `public long Seq { get; private set; }` (مفيش setter — القاعدة بتولّده) + `MarkAsEdited` + `Body`/`MediaKind`/`AttachmentUrl`/`AttachmentName`.
- [ ] `ConversationParticipant.cs`: `MarkRead(long seq)` يحدّث لو أكبر بس.
- [ ] `Enums/ConversationState.cs`.
- [ ] 3 Configuration classes بنفس قالب [SessionBookingConfiguration.cs](file:///E:/LMS/LMS.Persistence/Configurations/SessionBookingConfiguration.cs): `ToTable` + `HasKey` + `HasMaxLength` + `IsRequired` على `CreatedBy` + `Version.IsRowVersion()` + الفهارس + `HasQueryFilter(x => !x.IsDeleted)`. الـ `Seq` → `.ValueGeneratedOnAdd().UseIdentityColumn(1, 1)`. الـ `MediaKind` → `.HasConversion<int>()`.
- [ ] **الـ namespace يخلص بـ `.Configurations`** وإلا فلتر `ApplyConfigurationsFromAssembly` في [LmsDbContext.cs:65](file:///E:/LMS/LMS.Persistence/LmsDbContext.cs#L65) ما يلحقهم.
- [ ] 3 `DbSet` في `ILmsDbContext.cs` + `LmsDbContext.cs`.
- [ ] `dotnet build LMS.slnx -p:OutputPath=bin/verify` → 0 errors.

### Task 2: البنية التحتية للـ SignalR (من غير features)
- [ ] `ConversationOptions` + ربطه في `DependencyInjection.cs` جنب [السطر 116](file:///E:/LMS/LMS.Application/DependencyInjection.cs#L116).
- [ ] `Program.cs`: `AddSignalR(...)` + `AddJsonProtocol(IsoUtcDateTimeConverter)` + `MapHub` × 2 + registries singleton.
- [ ] `Infrastructure/DependencyInjection.cs`: `OnMessageReceived` لـ `/hubs/` من `access_token`.
- [ ] `Hubs/Filters/SignalRContextFilter.cs` + تسجيله، و`AddSignalR` بـ `KeepAlive/ClientTimeout` من الـ Options.
- [ ] `Common/Security/UserTypeGuard.cs` + تعديل `RoleAuthorizeAttribute` يستدعيها + استخدام نفس الـ guard في الـ hubs.
- [ ] `Services/ExceptionResponseMapper` (منطق الـ middleware) + `ConversationHubBase.Invoke<T>`.
- [ ] **فحص القبول:** hub تجريبي فاضي `[Authorize]` فيه `Ping()` — اتّصال من `wwwroot/livekit-test.html` style صفحة اختبار بسيطة، ونتأكد إن `Context.User.Identifier` مش فاضي وإن `ICurrentUserService.UserId` رجع الـ Guid الحقيقي. ده يقيس جسر الـ HttpContext قبل ما نبني عليه 9 features.

### Task 3: `ConversationValidation` + فتح المحادثة + القائمة
- [ ] `ResolveStateAsync(context, conversation, now, ct)` → `(ConversationState, DateTime? LastEndedAtUtc, string CounterpartName)` للتلات قيم في رسالة الـ 403.
- [ ] `ResolvePairAsync(context, currentUserId, counterpartUserId, ct)` → `(instructorId, learnerId)` من [ActorOwnership.cs:21](file:///E:/LMS/LMS.Application/Common/Helpers/ActorOwnership.cs#L21) مع رفض لو الدور مش مطابق.
- [ ] `HasLiveRelationshipAsync(...)` — نفس الـ predicate على ثنائي لسه ما فتحش محادثة.
- [ ] `StartConversationCommand/Validator/Handler` (upsert على الثنائي) + إنشاء `ConversationParticipant` للعضوين.
- [ ] `GetMyConversationsQuery` → `PagginatedResult<ConversationListItemDto>` فيه: `ConversationId`, `Counterpart {UserId, FullName, ProfilePictureUrl, IsOnline}`, `State`, `CanSend`, `LastMessage`, `UnreadCount`.
- [ ] **منع N+1:** الحالة + الـ unread + آخر رسالة يتحسبوا في استعلامات مجمّعة لكل محادثات المستخدم مرة واحدة، مش `foreach` بيضرب الـ DB.

### Task 4: الرسائل (إرسال / سجل / تفاصيل / تعديل / حذف)
- [ ] `SendConversationMessageCommand { Guid ConversationId, string? Body, MediaKind? MediaKind, string? AttachmentUrl, string? AttachmentName }` → `Result<SendMessageResultDto>`.
- [ ] الهاندلر: add → `SaveChangesAsync` (الـ `Seq` يطلع من الـ DB) → `MarkRead` للمرسل → notify `messageReceived` على group `conversation:{id}` + `unreadChanged` + `conversationUpdated` على `user:{other}`.
- [ ] `GetConversationMessagesQuery { ConversationId, long? BeforeSeq, int PageSize }` فرز تنازلي على `Seq` ثم قلب للعرض.
- [ ] `GetConversationMessageByIdQuery` → تفاصيل الرسالة + المرفق + حالة القراه من الطرف التاني.
- [ ] `UpdateConversationMessageCommand` (نص في حدود `EditWindowMinutes` + `EditedAt`).
- [ ] `DeleteConversationMessageCommand` (`MarkAsDeleted`) + `messageDeleted` event.
- [ ] **مرفق:** مفيش أي كود رفع — الـ validator يتحقق من الـ URL/الـ kind/الـ place بس، والـ handler ما بيفتحش الـ filesystem.

### Task 5: القراءة + الـ sync
- [ ] `MarkConversationReadCommand` التنفيذ `ExecuteUpdateAsync` بشرط حماية بدل load/save (بيمنع رجوع العدّاد لورا وبيلغي سباق الـ rowversion):

```csharp
await _context.ConversationParticipants
    .Where(p => p.ConversationId == request.ConversationId
             && p.UserId == userId
             && p.LastReadSeq < request.LastReadSeq)
    .ExecuteUpdateAsync(s => s
        .SetProperty(p => p.LastReadSeq, request.LastReadSeq)
        .SetProperty(p => p.LastReadAt, now), cancellationToken);
```

- [ ] `SyncConversationsQuery { long SinceSeq }` → `NewMessages` (كل محادثاتي بعد `since`) + `Conversations[{State, UnreadCount, LastMessageSeq}]` + `LatestSeq`.
- [ ] `GetConversationsUnreadCountQuery` → إجمالي للجرس.

### Task 6: الـ Hubs نفسها (الـ 9 عمليات فوق الـ socket)
- [ ] `ConversationsHub` بالمودات البند 6.6 — كلها بتنادي نفس `IRequest` objects.
- [ ] `ConversationHub` بالمودات البند 6.7 + `Join`/`Leave` + فحص العضوية جوه كل method.
- [ ] `OnDisconnectedAsync` يشيل من `IUserConnectionRegistry` وينشر `presenceChanged` لو آخر connection.
- [ ] `NotifyTyping` من `ITypingThrottle` — `Clients.OthersInGroup(...)`، مش loop يدوي على الـ connections.
- [ ] مفيش أي منطق حالة/تحقق داخل الـ hubs (بند 2).

### Task 7: الـ Controller + الـ Routes
- [ ] `ApiRoutes.Conversations` بكل الـ routes + ثوابت مسارات الـ hubs.
- [ ] `ConversationsController : BaseController` بكل الـ verbs، `[ProducesResponseType]` للـ 200/201/400/403/404 زي [LiveClassesController](file:///E:/LMS/LMS.API/Controllers/V1/LiveClassesController.cs).
- [ ] سطور `AddTransient<IValidator<...>>` لكل الأوامر والاستعلامات في `DependencyInjection.cs` (بعد [السطر 213](file:///E:/LMS/LMS.Application/DependencyInjection.cs#L213)).

### Task 8: الـ Notifier + الـ dictionaries
- [ ] `ConversationNotifier : IConversationNotifier` في `LMS.API/Services` بيستخدم `IHubContext<ConversationHub>` و`IHubContext<ConversationsHub>` والـ registries.
- [ ] الـ handlers بتعتمد على `IConversationNotifier` (interface في `LMS.Application`) — **مفيش `IHubContext` جوه الـ Application**.
- [ ] تنقية الـ registries: حذف الـ keys الفاضية، واختبار تسرّب بعد 1000 دورة connect/disconnect (من غير unit tests — بنفحص الـ Count من log أو debug endpoint).

### Task 9: localization + حذف الحساب
- [ ] باقة `LocalizationKeys.Conversations.*`: `NotFound`, `NotAMember`, `AlreadyMember`, `CounterpartNotFound`, `CounterpartIsNotInstructor`, `CounterpartIsNotLearner`, `NoActiveRelationship`, `BodyOrAttachmentRequired`, `BodyTooLong`, `ReadOnlyChat`, `MessageTooFast`, `MessageRateLimited`, `AttachmentKindMismatch`, `AttachmentUrlNotAllowed`, `EditWindowExpired`, `NotMessageOwner`, `Deleted`, `MarkedRead`, `Started`.
- [ ] `dotnet build LMS.slnx -p:OutputPath=bin/verify`.
- [ ] مراجعة: مفيش string hardcoded في أي handler أو validator أو hub.
- [ ] `UserAccountDeletionService.HardDeleteUserAsync` ([السطر 39](file:///E:/LMS/LMS.Application/Common/Services/UserAccountDeletionService.cs#L39)) — الخدمة دي بتمسح كل الصفوف التابعة يدوياً بـ `ExecuteDeleteAsync` وبعدين الـ user، **والـ purge ده بيشتغل كل مرة إقلاع** على أي مستخدم `IsDeleted`. الترتيب قبل حذف الـ Learner/Instructor/ApplicationUser:

```csharp
ConversationParticipants (UserId == userId)
ConversationMessages     (SenderUserId == userId)
Conversations            (InstructorId == instructor.Id || LearnerId == learner.Id)
```

نسيانه = كسر FK عند أول إقلاع بعد التشغيل.
- [ ] كمان: ملفات المرفقات المرجّعة في الرسائل تتمسح بالـ نمط الموجود (`_fileValidator.DeleteFile(path, place)`) زي [RegisterCommandHandler.cs:240](file:///E:/LMS/LMS.Application/Features/Authentication/Commands/Register/RegisterCommandHandler.cs#L240).

### Task 10: الـ Migration والتحقق والاختبار الحي
- [ ] `dotnet build LMS.slnx -p:OutputPath=bin/verify` (الـ debugger بتاع VS بيقفل `bin/Debug` — MSB3027/3021).
- [ ] `dotnet ef migrations add AddConversations -p LMS.Persistence -s LMS.API` (**من غير** `--no-build`).
- [ ] مراجعة ملف الـ migration: 3 `CreateTable` + فهارس + FKs **بس**. أي `AlterColumn`/`Drop*` على جدول موجود = رجوع.
- [ ] **لا** `dotnet ef database update` إلا بطلب صريح — الـ Development connection بتشاور على نفس SQL Server الإنتاجي.
- [ ] **اختبار النقل الحي (لازم فعلياً، مش كفاية build):** نتأكد إن `wss://lms-api.runasp.net/hubs/conversations/negotiate` بيرجع 200، وإن الـ transport اللي اختارته المكتبة `WebSockets` ولا رجعت `LongPolling`. لو رجع LongPolling فمعناها الـ WebSocket module مش مفعّل على الاستضافة، ونعيد تقييم القرار (بند 11/1).
- [ ] سيناريوهات الاختبار اليدوي (توكن مدرس + توكن طالب من نفس الحجز):
  - اتصالين متزامنين → رسالة من واحد توصل التاني **في نفس الثانية** بحجم `Seq` طالع.
  - طالب تاني ينادي `GetMessages` على محادثة مش عضو فيها → `403` بنص localized جوه `ApiResponse` (مش `HubException` خام) → ده بيقيس Task 2 (mapper).
  - محادثة `Closed` → `SendMessage` مرفوض والنص فيه تاريخ انتهاء الحصة.
  - حجز جديد لنفس الثنائي → الإرسال اشتغل من غير أي تدخل ولا إعادة تشغيل.
  - رفع صورة من `attachments/upload` ثم إرسالها كـ `MediaKind=Image` → الفرونت يستلم `attachmentUrl` ويعرضها.
  - `MediaKind=4` (بره الـ enum) من عميل خبيث → رفض من الـ validator.
  - `sync?sinceSeq=0` بعد انقطاع → يرجّع الرسالة اللي فاتته بالضبط.
  - عدّاد غير المقروء: رسالة من المدرس → عدّاد الطالب 1 → `MarkRead` → صفر + `readChanged` عند المدرس.
  - قطع الـ socket ونشوف `presenceChanged` وصل للطرف التاني، وإعادة الاتصال بيلحق الفرق من `sync`.
- [ ] `pwsh scripts/Update-OpenApi.ps1` ثم `pwsh scripts/Update-PostmanCollection.ps1` (الـ hubs ما بتدخلش في الـ OpenAPI — بنوثّقها في الـ README).
- [ ] تحديث حالة المرحلة 6 في [docs/TEACHER-APP-BACKEND-IMPLEMENTATION-PLAN.md](file:///E:/LMS/docs/TEACHER-APP-BACKEND-IMPLEMENTATION-PLAN.md).

---

## 11. المخاطر والفخاخ

| # | الخطر | التعامل |
| :--- | :--- | :--- |
| 1 | **الـ WebSocket مش مضمون على shared IIS** (`hostingModel="InProcess"`). من غيره SignalR بيقع على Long Polling | نتحقق من `/negotiate` فعلياً قبل ما نعلن إنها "full real-time" (Task 10). لو Long Polling: الـ polling per-request داخل `OnTokenValidated` بيبقى استعلام `AspNetUsers` كل poll، فلازم نرفع `KeepAlive` ونراقب الحمل |
| 2 | `RoleAuthorizeAttribute` فلتر MVC → **ما بيشتغلش على الـ hubs** | `UserTypeGuard` مشترك (بند 6.3). نسيانه = أي مستخدم (أدمن/غيره) يقدر ينضم لمحادثة |
| 3 | `ICurrentUserService` بتقرأ من `IHttpContextAccessor` → جوه الـ Hub ممكن يرجع `Guid.Empty` وكل الهاندلرز ترمي `LearnerProfileMissing` | `SignalRContextFilter` (بند 6.4) + اختبار Task 2 قبل البناء عليه |
| 4 | `CustomExceptionHandlerMiddleware` ما بيلفّش على الـ hubs → العميل يشوف `HubException` خام بنص غير localized | `ExceptionResponseMapper` مشترك (بند 6.8) — نفس الـ switch، مصدر واحد |
| 5 | تاريخ الـ payloads فوق الـ Hub differs عن الـ REST (convters بتاعة MVC ما تنطبقش) | `AddJsonProtocol` بـ `IsoUtcDateTimeConverter` (بند 6.1) |
| 6 | `Id` بتاع الرسائل `Guid.NewGuid()` → غير قابل للترتيب | `Seq bigint IDENTITY` + كل الـ paging/sync/unread عليه |
| 7 | **الـ dictionaries حالة في الذاكرة**: بتروح مع app-pool recycle، ومتشاركة، ومش بتعرف الـ connection ownership بين نسختين | مفهومة لحد هنا لأنها single-node. أي scale-out = Redis backplane + نقل الـ registries لـ Redis. مسجّل كـ شرط، مش كـ TODO |
| 8 | Singleton registry + scoped `ILmsDbContext` | الـ registry ما بيلمسش الـ DB؛ اللوجيك كله في الـ handlers (بند 6.5) |
| 9 | الفرونت يفتكر إن الانضمام لـ group بيأذَن له | كل method بتستقبل `conversationId` بتعمل فحص عضوية من الـ DB، مستقلة عن حالة الـ group |
| 10 | رفع مرفق ونجاحه ما بيضمنش الرسالة بعتت | الملفات المعزولة (orphaned) تتنضّف بـ job لاحق أو تتسجّل بحالة pending؛ مسجّل كقرار مفتوح (G) |
| 11 | حصة غير مدفوعة بتلغى نفسها عند `StartsAtUtc` ([SessionLifecycleService.cs](file:///E:/LMS/LMS.Infrastructure/Services/Scheduling/SessionLifecycleService.cs)) | محادثة مرتبطة بحجز غير مدفوع هتقفل في وقت بداية الحصة بالظبط — راجع قرار مفتوح (B) |
| 12 | `HasQueryFilter(!IsDeleted)` + `UNIQUE ... WHERE IsDeleted = 0` | إعادة فتح نفس الثنائي بعد soft delete شغالة. أي استعلام إداري لاحق محتاج `IgnoreQueryFilters()` بوعي |
| 13 | نص الرسالة بيتخزن raw | نفس سلوك باقي المشروع — التعقيم مسؤولية الفرونت، ويُذكر صراحة في README التسليم |
| 14 | مفيش أي test project في الحل | التحقق يدوي بالكامل، ومفيش تجربة UI من هنا لأن الفرونت بره `E:\LMS` |

---

## 12. قرارات مفتوحة

- **(A)** `LearnerPackage` النشط يفتح المحادثة زي الحجز الحي؟ — الترجيح: أيوه.
- **(B)** الحجز غير المدفوع بيلغي نفسه آلياً عند `StartsAtUtc` فمحادفته بتقفل في وقت الحصة — مقبول لحد ما الدفع يكتمل، ولا الحالة المشتقة تستثني غير المدفوع؟
- **(C)** مين يبدأ المحادثة؟ الافتراضي في الخطة: الطرفان بس لو فيه علاقة حية. بديل: الطالب يبدأ من بروفايل المدرس قبل الحجز (lead generation) — محتاج سطر في المواصفة.
- **(D)** `messages.ar.json` مش موجود — نرجّعه ولا نكتفي بـ `en`؟
- **(E)** "delete conversation": soft delete وإخفاء من الطرفين، ولا حذف نهائي للرسائل كمان؟ والفرق بين "حذف عند واحد" و"حذف عند الاثنين".
- **(F)** الملفات المرفوعة وما اتبعتتش في رسالة (orphaned) — تنضّف إمتى؟

---

## 13. عقد تسليم الفرونت (`docs/plans/README-CONVERSATIONS-FRONTEND.md`)

يتكتب من الكود بعد التنفيذ ويشمل:

- مسار الـ hubs (`/hubs/conversations`, `/hubs/conversation`) وطريقة التوثيق `accessTokenFactory: () => jwt` (أو `access_token` query) + `withCredentials`.
- جدول كامل بكل **method → event → شكل الـ payload** (كل الردود `ApiResponse<T>` بنفس شكل الـ REST: `isSuccess/statusCode/message/errors/data`).
- الترتيب **دايماً** على `Seq`، وممنوع الاعتماد على `Id`.
- خوارزمية الاستعادة: `onclose` → `sync?sinceSeq=<آخر Seq>` → رجّع `latestSeq` → اتّصال تاني → `Join(conversationId)` لو شاشة المحادثة مفتوحة.
- المرفقات: ارفع على `POST /api/v1/attachments/upload` بـ `{ File, MediaType, Place=(int)MediaType }` وبعدين ابعت `{ MediaKind, AttachmentUrl, AttachmentName }`.
- الـ typing: `NotifyTyping` كل ≥2 ثانية، وتجاهل `typing` بعد 5 ثواني صمت.
- `CanSend == false` → تعطيل الإرسال مع نص "read-only"، مع العلم إن `403` لسه واردة من السيرفر (الحالة ممكن تتغيّر بين الطلبين) فلازم يعرض رسالة السيرفر نفسها.
- الـ `403` فيها تاريخ انتهاء الحصة — تُستخدم مباشرة في الـ empty state.
- **تنبيه:** الـ presence و`typing` مشتقين من اتصالات حية في ذاكرة السيرفر، فأي إعادة نشر تفرّغهم لحد العملاء يعاودوا الاتصال.
