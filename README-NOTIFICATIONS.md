# خطة تنفيذ — Notifications (إرسال من الأدمن + صندوق مستخدم + بث لحظي)

> حالة الملف: خطة تنفيذ معتمدة — لم يُنفَّذ الكود بعد.
> تاريخ: 2026-12-01 (تحديث: قسم الـ Configuration التفصيلي)

## 1) القرارات المحسومة

1. تخزين في DB + بث لحظي عبر SignalR hub مستقل للإشعارات (مش الشات).
2. شاشة "إشعاراتي" بترجع GET واحد مجمّع: القائمة + عدد غير المقروء + actions.
3. الإرسال POST واحد: إنشاء + إرسال فوري (مفيش مسودات).
4. "كل المستخدمين" = كل الحسابات النشطة بكل الأدوار.

## 2) الموديل (جدولين جداد)

**Notifications** — الإشعار نفسه:

| العمود | النوع | ملاحظة |
|---|---|---|
| Id | Guid PK | من BaseEntity\<Guid\> |
| Title | nvarchar(200) مطلوب | الهيدر |
| Body | nvarchar(2000) مطلوب | النص |
| Audience | int (enum) | AllUsers=0, SubAdmins=1, Instructors=2, Learners=3 |
| SentByUserId | Guid? FK Users | SetNull لو الأدمن اتحذف |
| CreatedAt / CreatedBy | من BaseEntity | CreatedAt = وقت الإرسال (audit تلقائي) |

**NotificationRecipients** — سطر لكل مستلم:

| العمود | النوع | ملاحظة |
|---|---|---|
| Id | Guid PK | نمط ConversationParticipant (Id + unique index مركّب) |
| NotificationId + UserId | unique index | يمنع تكرار المستلم للإشعار الواحد |
| IsRead | bit default 0 | |
| ReadAt | datetime? | |
| index | (UserId, IsRead) | للصندوق والعداد |

- الجدولين بيورثوا `BaseEntity` → CreatedBy/Version/IsDeleted والفلتر العام تلقائي، والـ audit بيتطبق في `SaveChangesAsync` المركزي.
- مفيش endpoints تعديل/حذف للإشعار المرسل → سركوت الـ soft-delete موجود بس مش مستخدم (اتساقًا مع باقي الجداول).
- الـ "عدد المستلمين" بيتحسب بـ COUNT وقت العرض — مش عمود مخزّن.
- تواريخ الردود هتطلع bare caller-local تلقائيًا زي باقي الـ endpoints (عقد 11-19).

## 3) تحديد الجمهور

1. الأدمن يبعت `Audience` + `UserIds` اختيارية (null/فاضية = الجمهور كله).
2. `UserIds` موجودة = بس دول (هي اللي بتغطي "subadmin معين / selected users / instructor معين / student معين" — قايمة id واحد أو أكتر).
3. الفحص في الـ Validator (مش الهاندلر): كل id لازم يكون موجود، نشط، وبيحمل دور الجمهور المختار (precedent: validators بتـ inject `ILmsDbContext`).
4. شاشة اختيار المستخدمين مش محتاجة endpoint جديد — هتستخدم الموجود: `GET api/v1/users/pagginated?Role=...` (بصلاحية UsersRead).
5. الهاندلر بيجمع الـ recipients (كل نشط في الدور، أو الـ ids بعد التحقق) → `AddRange` + `SaveChangesAsync` واحد.

## 4) الـ Endpoints

**Admin — `api/v1/admin/notifications`** (بصلاحيات 2501/2502):

| Method | Route | الوظيفة |
|---|---|---|
| POST | `/` | إنشاء + إرسال فوري → يرجع notificationId + recipientCount |
| GET | `/` | سجل المرسل: ترقيم + فلتر Audience + بحث في العنوان، وكل صف فيه عدد المستلمين |
| GET | `/{id}` | التفاصيل + عدد مقروء/غير مقروء |

**المستلم — `api/v1/notifications`** (`[Authorize]` لكل الأدوار الأربعة):

| Method | Route | الوظيفة |
|---|---|---|
| GET | `/` | GET واحد للشاشة: `{ unreadCount, items (PagginatedResult), actions }` |
| POST | `/{id}/read` | تعليم واحد كمقروء (idempotent) |
| POST | `/read-all` | تعليم الكل |

`actions` بنمط `IReadOnlyDictionary<string, NotificationActionDto>` زي learner/home — روابط الـ writes الموجودة (markAsRead / markAllAsRead).

## 5) الصلاحيات

1. بلوك جديد `2501-2504` فاضي — هنستخدم:
   - `NotificationsRead = 2501`
   - `NotificationsAdd = 2502`
2. مفيش Update/Delete — الإشعار المرسل ميتعدلش وميتحذفش في النسخة دي.
3. إضافة مفتاح `Permissions.Features.Notifications` في موارد الترجمة، لأن Features قدامها مفقود لبعض الموديولات القديمة.
4. الـ SubAdmins هيحتاجوا Grant للكودين من شاشة الصلاحيات الموجودة + إعادة تسجيل دخول (مفيش seeding للـ grants — الـ enum هو المصدر).

## 6) البث اللحظي (بدون علاقة بالشات)

1. Hub جديد `NotificationsHub` على المسار `/hubs/notifications` — مستقل عن `/hubs/conversations`.
2. عند الاتصال: يتسجل في group باسم `notif:user:{guid:N}` (بنفس نمط ChatGroups.user).
3. محتاج إضافة المسار للـ whitelist اللي بيقبل `?access_token=` + `MapHub` في Program.cs (التفاصيل في القسم 7).
4. بعد الـ SaveChanges: `IHubContext` يبعت للـ groups حدث `NotificationReceived` بالـ payload `{ id, title, body, createdAt }`.
5. البث best-effort: فشله متكسرش الإرسال (نفس قاعدة CreateSupportTicket).
6. أي عميل متصل بالـ hub — ويب أو موبايل — بيستلم فورًا حتى لو مش في شاشة الشات.
7. **حدود معروفة**: لو التطبيق مقفول مش هيوصل شيء لحظيًا؛ الوصول الفوري في حالة القفل محتاج FCM/APNs ودي مش موجودة في المشروع — خارج النطاق.

## 7) الـ Configuration المطلوب في المشروع (تفصيليًا)

### 7-أ) EF Entity Configurations (ملفين جديدين في `LMS.Persistence\Configurations\`)

**`NotificationConfiguration.cs`:**

```csharp
public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Body).IsRequired().HasMaxLength(2000);
        builder.Property(n => n.Audience).HasConversion<int>();

        builder.Property(n => n.CreatedBy).IsRequired();
        builder.Property(n => n.Version).IsRowVersion();

        builder.HasOne(n => n.SentByUser)
            .WithMany()
            .HasForeignKey(n => n.SentByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(n => n.CreatedAt);

        builder.HasQueryFilter(n => !n.IsDeleted);
    }
}
```

**`NotificationRecipientConfiguration.cs`:**

```csharp
public sealed class NotificationRecipientConfiguration : IEntityTypeConfiguration<NotificationRecipient>
{
    public void Configure(EntityTypeBuilder<NotificationRecipient> builder)
    {
        builder.ToTable("NotificationRecipients");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.CreatedBy).IsRequired();
        builder.Property(r => r.Version).IsRowVersion();

        builder.HasIndex(r => new { r.NotificationId, r.UserId }).IsUnique();
        builder.HasIndex(r => new { r.UserId, r.IsRead });

        builder.HasOne(r => r.Notification)
            .WithMany(n => n.Recipients)
            .HasForeignKey(r => r.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}
```

**ملاحظات:**
1. الـ Configurations بتتسجل تلقائيًا بـ `ApplyConfigurationsFromAssembly` — مفيش تسجيل يدوي.
2. لازم DbSets في `LmsDbContext` + خصائص في `ILmsDbContext` (الاتنين).
3. الـ User FK بـ `Restrict` زي ConversationParticipant — الحذف الصريح مسؤولية `UserAccountDeletionService` (القسم 8).
4. الـ DateTime converter العام هيتطبق على CreatedAt/ReadAt تلقائيًا — مفيش configuration إضافي.

### 7-ب) تسجيلات الـ Runtime / DI (تعديلات صغيرة ومحددة)

| الملف | التعديل | ملاحظة |
|---|---|---|
| `LMS.API\Program.cs` (جانب سطر 480) | `app.MapHub<NotificationsHub>("/hubs/notifications");` | `AddSignalR` بكاميل-كيس موجود بالفعل — صفر تعديل عليه |
| `LMS.Infrastructure\DependencyInjection.cs` سطر 125 | توسيع شرط `OnMessageReceived`: `\|\| Path.StartsWithSegments("/hubs/notifications")` | عشان `?access_token=` يدخل للـ hub الجديد (حاليًا الشات فقط) |
| `LMS.Application\DependencyInjection.cs` (جانب سطر 279) | `services.AddScoped<INotificationRealtimeNotifier, NotificationRealtimeNotifier>();` | نفس سطر `ISupportRealtimeNotifier` الموجود |
| MediatR / FluentValidation | **صفر تعديل** | auto-discovery من الـ assembly |
| CORS (`Program.cs:252-271`) | **صفر تعديل** | السياسة الحالية (Any Origin + Credentials) بتغطي الـ hub تلقائيًا |
| IpRateLimiting (`appsettings.*`) | **صفر تعديل** | القواعد على `*:/api/*` فقط — مسار `/hubs/notifications` خارجها |
| DbContext (`AddDbContext`) | **صفر تعديل** | موجود في `AddPersistence` |

### 7-ج) appsettings — **صفر مفاتيح جديدة**

1. الميزة مالهاش أي secrets أو URLs أو toggles خارجية.
2. عشان كده: مفيش تعديل في أي `appsettings.*.json`، ولا في `ensure-live-config.cjs`، ولا GitHub Secrets.
3. لو حبيت لاحقًا toggles (مثل تعطيل البث)، تتحط في DB خلف Admin endpoint — مش appsettings (قاعدة المشروع).

### 7-د) Migration

1. تتولد بـ: `dotnet ef migrations add AddNotifications --project LMS.Persistence --startup-project LMS.API`
2. **مش هتتطبق على الـ DB غير بموافقة صريحة** (القاعدة المعتادة).

## 8) الملفات

**جديد — Domain/Persistence:**

1. `LMS.Domain\Enums\NotificationAudience.cs`
2. `LMS.Domain\Entities\Notification.cs` + `NotificationRecipient.cs` (بيورثوا `BaseEntity<Guid>`)
3. `NotificationConfiguration` + `NotificationRecipientConfiguration` (القسم 7-أ)
4. DbSets في `LmsDbContext` + `ILmsDbContext`
5. Migration `AddNotifications` — تتولد بس

**جديد — Application:** داخل `Features\Notifications\`

1. `Commands\CreateNotification` (Command/Handler/Validator)
2. `Commands\MarkAsRead` + `Commands\MarkAllAsRead`
3. `Queries\Admin\GetAllNotificationsAdmin` + `GetNotificationById`
4. `Queries\GetMyNotifications` (الرد المجمّع)
5. `DTOs\` + `Hub\NotificationsHub.cs` + `Hub\NotificationsRealtimeNotifier.cs`
6. `Common\Interfaces\INotificationRealtimeNotifier.cs` (جانب ISupportRealtimeNotifier)

**جديد — API:**

1. `AdminNotificationsController` (بنمط AdminSupportTickets: `[RoleAuthorize(Admin, SubAdmin)]` + RequirePermission لكل action)
2. `NotificationsController` (بـ `[Authorize]` عادي)
3. إضافات في `ApiRoutes`

**تعديلات:**

1. `AdminPermission.cs`: +2501/+2502
2. `LocalizationKeys.cs` + `messages.en.json`
3. تعديلات القسم 7-ب الثلاثة (Program.cs + Infrastructure DI + Application DI)
4. `UserAccountDeletionService`: حذف NotificationRecipients الخاصين بالمستخدم + SentByUserId = null — وإلا `--purge-deleted-users` هيكسر على FK

## 9) الاختبارات

1. `AdminNotificationsControllerSecurityTests` — نسخة من قالب Coupons: وجود الـ RoleAuthorize + جدول RequirePermission لكل action + allow/deny للـ SubAdmin + 401.
2. تحديث `AdminPermissionAndCatalogTests` بتثبيت الأكواد 2501/2502.

## 10) خارج النطاق (مقصود)

1. تعديل/حذف إشعارات مرسلة، جدولة إرسال.
2. Email/SMS.
3. Push للموبايل والتطبيق مقفول (FCM).
4. Badges في شاشات تانية (Home مثلاً).

## 11) ترتيب التنفيذ

1. Domain + الصلاحيات
2. Localization
3. Persistence: الـ Configurations (7-أ) + الـ DbSets + migration
4. CQRS + Hub + الـ DI registrations (7-ب)
5. الـ Controllers + MapHub + token whitelist
6. Purge integration
7. Tests + build تحقق (لمجلد temp عشان bin/Debug مقفول)
8. README عربي للفرونت فيه عقد الـ hub (URL + event + payload) وتنبيه إن الواجهة خارج الريبو ومحتاجة تضيف الاتصال.

ملاحظة: `openapi/v1.json` والـ Postman بيتزامنوا تلقائيًا من الـ CI بعد الديبلوي — مش هنعدلهم يدوي.

## مراجع الكود (الأدلة)

- [BaseEntity.cs:5](file:///E:/LMS/LMS.Domain/Common/BaseEntity.cs#L5) — الـ audit والـ soft-delete والـ Id التلقائي
- [LmsDbContext.cs:117](file:///E:/LMS/LMS.Persistence/LmsDbContext.cs#L117) — تطبيق الـ audit المركزي في SaveChangesAsync
- [ConversationParticipantConfiguration.cs:9](file:///E:/LMS/LMS.Persistence/Configurations/ConversationParticipantConfiguration.cs#L9) — نمط unique index + FK Restrict/Cascade المرجعي
- [LMS.Domain/Enums/AdminPermission.cs:93](file:///E:/LMS/LMS.Domain/Enums/AdminPermission.cs#L93) — آخر بلوك مستخدم 2401-2404
- [LMS.Application/Common/Security/PermissionCatalog.cs:23](file:///E:/LMS/LMS.Application/Common/Security/PermissionCatalog.cs#L23) — Features وربط المفاتيح
- [LMS.API/Filters/RequirePermissionAttribute.cs:31](file:///E:/LMS/LMS.API/Filters/RequirePermissionAttribute.cs#L31) — بوابة الصلاحيات و401/403
- [LMS.API/Controllers/V1/AdminSupportTicketsController.cs:25](file:///E:/LMS/LMS.API/Controllers/V1/AdminSupportTicketsController.cs#L25) — نمط Admin controller بـ RoleAuthorize محدود
- [GetUsersPagginatedQueryHandler.cs:48](file:///E:/LMS/LMS.Application/Features/Users/Queries/GetUsersPagginated/GetUsersPagginatedQueryHandler.cs#L48) — فلترة الأدوار عبر UserRoles+Roles
- [SetAvailabilityWindowCommandValidator.cs:15](file:///E:/LMS/LMS.Application/Features/Availability/Commands/SetAvailabilityWindow/SetAvailabilityWindowCommandValidator.cs#L15) — precedent validator بيفحص DB
- [LMS.Application/Features/SupportTickets/Hub/SupportRealtimeNotifier.cs:10](file:///E:/LMS/LMS.Application/Features/SupportTickets/Hub/SupportRealtimeNotifier.cs#L10) — سابقة notifier داخل Application
- [LMS.Application/DependencyInjection.cs:279](file:///E:/LMS/LMS.Application/DependencyInjection.cs#L279) — تسجيل ISupportRealtimeNotifier (نفس السطر هيتكرر للإشعارات)
- [LMS.Application/Features/Conversations/Hub/ConversationsHub.cs:50](file:///E:/LMS/LMS.Application/Features/Conversations/Hub/ConversationsHub.cs#L50) — نمط group لكل مستخدم عند الاتصال
- [LMS.Infrastructure/DependencyInjection.cs:120](file:///E:/LMS/LMS.Infrastructure/DependencyInjection.cs#L120) — whitelist access_token (يتوسع للمسار الجديد)
- [LMS.API/Program.cs:151](file:///E:/LMS/LMS.API/Program.cs#L151) — AddSignalR + camelCase (موجود، صفر تعديل)
- [LMS.API/Program.cs:252](file:///E:/LMS/LMS.API/Program.cs#L252) — سياسة CORS الحالية (Any Origin + Credentials)
- [LMS.API/Program.cs:480](file:///E:/LMS/LMS.API/Program.cs#L480) — MapHub الحالي (سطر الإضافة الجديد جانبه)
- [LMS.API/appsettings.Test.json:9](file:///E:/LMS/LMS.API/appsettings.Test.json#L9) — قواعد IpRateLimiting على /api فقط
- [LMS.Application/Features/Home/DTOs/LearnerHomeDto.cs:30](file:///E:/LMS/LMS.Application/Features/Home/DTOs/LearnerHomeDto.cs#L30) — نمط actions map
- [LMS.Application/Common/Services/UserAccountDeletionService.cs:83](file:///E:/LMS/LMS.Application/Common/Services/UserAccountDeletionService.cs#L83) — purge method اللي لازم تتحدث
- [LmsDbContext.cs:17](file:///E:/LMS/LMS.Persistence/LmsDbContext.cs#L17) و [ILmsDbContext.cs:9](file:///E:/LMS/LMS.Application/Common/Interfaces/ILmsDbContext.cs#L9) — DbSets المزدوجة
- [AdminCouponsControllerSecurityTests.cs:22](file:///E:/LMS/tests/LMS.UnitTests/AdminCouponsControllerSecurityTests.cs#L22) — قالب tests الأمان
- [messages.en.json:625](file:///E:/LMS/LMS.Application/Localization/Resources/messages.en.json#L625) — قسم Permissions.Features
