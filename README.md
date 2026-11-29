# 🎓 LMS Backend API (Learning Management System)

منصة متكاملة لإدارة التعليم الإلكتروني مبنية باستخدام **.NET 8** ومطبقة لأفضل الممارسات البرمجية عبر **Clean Architecture** ونمط **CQRS**. يوفر النظام بنية تحتية قوية لإدارة الحصص التفاعلية، الجلسات الفردية والجماعية المباشرة عبر الفيديو، الاشتراكات وكوبونات الخصم، محافظ المعلمين المالية، المحادثات اللحظية، ونظام متطور للدعم الفني والتذاكر.

---

## 📑 فهرس المحتويات
1. [نظرة عامة على النظام](#-نظرة-عامة-على-النظام)
2. [معمارية المشروع (Clean Architecture)](#-معمارية-المشروع-clean-architecture)
3. [التقنيات والمكتبات المستخدمة](#-التقنيات-والمكتبات-المستخدمة)
4. [أبرز المزايا والوحدات الوظيفية](#-أبرز-المزايا-والوحدات-الوظيفية)
5. [هيكل المجلدات والمشاريع](#-هيكل-المجلدات-والمشاريع)
6. [المتطلبات المسبقة والتشغيل السريع](#-المتطلبات-المسبقة-والتشغيل-السريع)
7. [تهيئة الإعدادات (Configuration)](#-تهيئة-الإعدادات-configuration)
8. [أوامر تجهيز البيانات (Data Seeding CLI)](#-أوامر-تجهيز-البيانات-data-seeding-cli)
9. [التكاملات اللحظية والمهام الخلفية](#-التكاملات-اللحظية-والمهام-الخلفية)
10. [الأمان والحماية المتقدمة](#-الأمان-والحماية-المتقدمة)
11. [التوثيق وأدوات المطورين (Swagger & Postman)](#-التوثيق-وأدوات-المطورين-swagger--postman)
12. [أدلة وتوثيقات إضافية](#-أدلة-وتوثيقات-إضافية)

---

## 🌟 نظرة عامة على النظام

يهدف هذا النظام لخدمة 4 فئات رئيسية من المستخدمين:
* **الطلاب (Learners):** تصفح المعلمين والدورات، حجز الجلسات الفردية والجماعية، حضور الفصول المباشرة، إدارة الاشتراكات والكوبونات، تقييم الجلسات والمعلمين، والتواصل عبر الشات المباشر وتذاكر الدعم.
* **المعلمون (Teachers / Instructors):** تقديم طلبات الانضمام، تحديد وتخصيص نوافذ التوافر الأسبوعية وتوليدها تلقائياً، إدارة الحصص والطلبات، استلام المستحقات المالية عبر المحفظة الإلكترونية (Teacher Wallet)، والتواصل اللحظي مع الطلاب.
* **المدراء والمدراء الفرعيون (Admins & Sub-Admins):** لوحة تحكم إدارية دقيقة تعتمد على الصلاحيات التفصيلية (Granular Permissions) لإدارة الكوبونات، تذاكر الدعم، سياسات الحظر، الإعلانات والبانرات، سياسات تحديد الأجهزة للطلاب، وتوليد جداول التوافر.
* **نظام الفيديو والدعم اللحظي:** بيئة تواصل عبر الفيديو مع تكامل LiveKit Cloud وشات فوري مبني عبر SignalR.

---

## 🏗 معمارية المشروع (Clean Architecture)

المشروع مبني باتباع نمط المعمارية النظيفة مع فصل تام للمسؤوليات (Separation of Concerns):

```
                   ┌───────────────────────────────┐
                   │            LMS.API            │
                   │ (Controllers, Filters, Hubs)  │
                   └───────┬───────────────┬───────┘
                           │               │
           ┌───────────────▼┐             ┌▼────────────────┐
           │LMS.Infrastructure│             │ LMS.Persistence │
           │ (Email, LiveKit,│             │ (DbContext, EF, │
           │  JWT, Storage)  │             │ Configurations) │
           └───────────────┬┘             └┬────────────────┘
                           │               │
                   ┌───────▼───────────────▼───────┐
                   │        LMS.Application        │
                   │ (CQRS, MediatR, FluentVal.)   │
                   └───────────────┬───────────────┘
                                   │
                   ┌───────────────▼───────────────┐
                   │          LMS.Domain           │
                   │ (Entities, Enums, Interfaces) │
                   └───────────────────────────────┘
```

* **`LMS.Domain`**: يحتوي على الكيانات الأساسية (Entities)، التعدادات (Enums)، القواعد العامة (Base Entities)، الواجهات الأساسية (Interfaces) وخصائص مثل التدقيق (Auditing) والحذف المرن (Soft Delete). لا يعتمد على أي مشروع خارجي.
* **`LMS.Application`**: طبقة منطق الأعمال؛ تعتمد على نمط CQRS عبر مكتبة MediatR، والتحقق من صحة المدخلات عبر FluentValidation، ونظام التعريب وتعدد اللغات (JSON Localization)، ومحولات البيانات المخصصة (ISO UTC DateTime Converters).
* **`LMS.Persistence`**: طبقة التخزين وقواعد البيانات؛ تحتوي على `LmsDbContext`، إعدادات الـ Fluent API، والترحيلات (Migrations)، وبذور البيانات الأولية (Seeding).
* **`LMS.Infrastructure`**: طبقة الخدمات الخارجية؛ تشمل خدمات البريد الإلكتروني (MailKit/MimeKit)، توليد وتدقيق رموز JWT، التكامل مع Google OAuth، تكامل LiveKit للفصول الحية، وتخزين الملفات ورفع الملفات الكبيرة المجزأة (Chunked Upload).
* **`LMS.API`**: واجهة البرمجة التطبيقية (Presentation Layer)؛ تضم المتحكمات (Controllers V1)، والوسائط البرمجية (Middlewares)، ومرشحات Swagger المتقدمة، وإدارة المهام المجدولة (Hangfire)، ونقاط الاتصال اللحظية (SignalR Hubs).
* **`tests/LMS.UnitTests`**: مكتبة اختبارات الوحدة واختبارات الأمان وحماية الصلاحيات.

---

## 💻 التقنيات والمكتبات المستخدمة

| المجال | التقنية / المكتبة | الغرض والاستخدام |
| :--- | :--- | :--- |
| **Framework** | **.NET 8 (ASP.NET Core Web API)** | المنصة البرمجية الأساسية |
| **ORM & Database** | **Entity Framework Core 8 / SQL Server** | إدارة البيانات والعلاقات والترحيلات |
| **Architectural Pattern**| **MediatR (CQRS)** | تنظيم تدفق الأوامر والاستعلامات |
| **Validation** | **FluentValidation** | التحقق الدقيق والمعرّب من صحة المدخلات |
| **Authentication** | **JWT & ASP.NET Core Identity & Google Auth** | الهوية، رموز الدخول والتجديد (Refresh Tokens) |
| **Real-time Engine** | **SignalR** | المحادثات اللحظية وتذاكر الدعم الفني |
| **Live Video/Audio** | **LiveKit Cloud** | بث الحصص المباشرة والفصول الصوتية/المرئية |
| **Background Tasks** | **Hangfire (SQL Server)** | إدارة وجدولة المهام الدورية والخلفية |
| **Logging & Tracking**| **Serilog & NetTracker** | تسجيل السجلات اليومية ومراقبة أداء الـ HTTP |
| **Rate Limiting** | **AspNetCoreRateLimit** | حماية منافذ الدخول والـ API من الهجمات المتكررة |
| **API Versioning** | **Asp.Versioning.Http** | دعم إصدارات الـ API (مثل `v1`) بشكل قياسي |
| **API Docs** | **Swashbuckle / Swagger UI** | التوثيق التفاعلي للـ Endpoints مع تخصيص المخرجات |
| **Email Service** | **MailKit & MimeKit** | إرسال رسائل التفعيل ورموز التحقق OTP |
| **Testing** | **xUnit, FluentAssertions, Moq** | اختبارات الوحدة والأمان وقواعد العمل |

---

## 🚀 أبرز المزايا والوحدات الوظيفية

### 1. إدارة الهوية والمستخدمين (Authentication & Users)
* تسجيل، دخول، استعادة كلمة المرور عبر OTP البريد الإلكتروني.
* دعم تسجيل الدخول المباشر بحساب Google.
* إدارة جلسات الدخول ورموز التحديث (Refresh Tokens).
* سياسة تحديد أجهزة الطلاب (**Learner Device Limit**): تقييد عدد الأجهزة المسجلة للطالب، استعراض أجهزة الطالب وحذف أجهزة معينة بواسطة الطالب أو المدير.
* دعم الحذف المرن للمستخدمين مع إمكانية التنظيف النهائي الصلب (Hard Delete / Purge).

### 2. نظام الصلاحيات المتقدم (Granular Permissions)
* دعم أدوار النظام: `Admin`, `SubAdmin`, `Teacher`, `Learner`.
* نظام دقيق لصلاحيات المدراء الفرعيين (Permission Codes بالأرقام)، مثل صلاحيات الكوبونات (`2401`-`2404`) وتذاكر الدعم ونوافذ التوافر.

### 3. الجدولة والحصص المباشرة (Scheduling & Live Classes)
* **نوافذ التوافر الأسبوعية (Weekly Availability Windows)** للمعلمين.
* **توليد المواعيد المؤرخة (Availability Materialization Service)** وفق سياسات ذكية تحسب أوقات الاستراحة بين الحصص (Break Minutes)، ومهلة الانضمام، وأيام الحجز المستقبلية.
* دعم الجلسات الفردية والجماعية مع سعة المقاعد المحددة.
* تتبع الحضور والغياب وكشف تخلف المعلم عن الحضور (Host No-Show Grace Detection).
* دورة طلبات إعادة الجدولة (Reschedule Requests Flow) مع دورات موافقة/رفض بين المعلم والطالب.
* تكامل LiveKit لتوليد غرف وتوكنات الاتصال المرئي الفوري.

### 4. الاشتراكات وكوبونات الخصم (Subscriptions & Coupons)
* خطط اشتراك متنوعة للطلاب (شهرية، سنوية، حزم مخصصة).
* محرك كوبونات متكامل:
  * دعم الخصم النسبي (%) أو المبلغ الثابت.
  * تخصيص الكوبون لجميع الخطط أو لخطة محددة.
  * تحديد حد أقصى للاستخدام الإجمالي والحد الأقصى لكل مستخدم مع تواريخ البداية والنهاية.
  * فحص صلاحية الكوبون وحساب السعر النهائي عبر الـ API قبل الدفع.

### 5. المحفظة المالية للمعلمين (Teacher Wallet)
* تتبع رصيد المعلم الإجمالي والمعلق والقابل للسحب.
* تسجيل سجل العمليات المالية (Transactions History) الناتجة عن إتمام الجلسات.

### 6. التواصل اللحظي والدعم الفني (Chat & Support Tickets)
* **SignalR Chat Hub (`/hubs/conversations`):** محادثات فورية بين الطلاب والمعلمين مع دعم إرسال الرسائل والمرفقات وتأكيد القراءة.
* **Support Tickets System & Hub (`/hubs/support-tickets`):** إدارة كاملة لتذاكر الدعم الفني، تصنيف التذاكر، إرفاق ملفات، محادثات لحظية بين المستخدم وفريق الدعم.
* **مركز المساعدة (Help Center):** مقالات وأسئلة شائعة مصنفة قابلة للإدارة بالكامل من لوحة التحكم.

### 7. رفع الملفات الكبيرة والمجزأة (Chunked Upload)
* دعم رفع الفيديوهات والملفات الضخمة عبر التجزئة (Chunks) لتفادي انقطاع الاتصال ومشاكل حدود أحجام الـ HTTP.
* إمكانية استئناف الرفع ودمج الأجزاء بأمان.
* مجلد ملفات ثابت موثق عبر الرابط `/files/`.

---

## 📁 هيكل المجلدات والمشاريع

```
LMS/
├── LMS.API/                  # واجهة الويب ومتحكمات الـ API والإعدادات
│   ├── Controllers/V1/       # جميع متحكمات الإصدار الأول (Admin, Learner, Teacher)
│   ├── Middlewares/          # وسائط الأمان والمنطقة الزمنية ومعالجة الأخطاء
│   ├── Hangfire/             # تعريف وجدولة المهام الدورية
│   └── Swagger/              # تخصيص واجهة وعوامل تصفية توثيق Swagger
├── LMS.Application/          # منطق التطبيق وحالات الاستخدام (Use Cases)
│   ├── Features/             # وحدات الأعمال (Coupons, Sessions, Users, etc.)
│   ├── Common/               # الواجهات العامة، النماذج، ومحولات البيانات
│   └── Localization/         # ملفات الترجمة والتعريب JSON
├── LMS.Domain/               # النواة المعرفية (Entities, Enums, Interfaces)
│   ├── Entities/             # كيانات قواعد البيانات
│   ├── Enums/                # التعدادات والقيم الثابتة
│   └── Repositories/         # واجهات المستودعات الأساسية
├── LMS.Infrastructure/       # الخدمات الخارجية والاتصالات
│   ├── Services/             # خدمات البريد، التوكنات، التخزين، LiveKit
│   └── Repositories/         # تطبيق واجهات المستودعات
├── LMS.Persistence/          # إعدادات قاعدة البيانات والتخزين
│   ├── Configurations/       # إعدادات EF Core Entity Type Configurations
│   ├── Migrations/           # ترحيلات قاعدة البيانات EF Migrations
│   └── Seeding/              # كود ومحركات تجهيز البيانات الأولية
├── tests/
│   └── LMS.UnitTests/        # اختبارات الوحدة والأمان
├── docs/                     # أدلة وتوثيقات الـ API للفرونت إند والموبايل
├── openapi/                  # ملف مواصفات OpenAPI المحدث (v1.json)
├── postman/                  # مجموعة Postman الجاهزة للاستيراد
└── scripts/                  # سكربتات PowerShell المؤتمتة لإدارة الـ API والـ Postman
```

---

## ⚡ المتطلبات المسبقة والتشغيل السريع

### المتطلبات المسبقة:
1. تثبيت **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** أو أحدث.
2. تثبيت وتجهيز خادم **Microsoft SQL Server** (أو LocalDB).
3. أداة سطر الأوامر `dotnet-ef` لإدارة الترحيلات:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

### خطوات التشغيل:

1. **استنساخ المستودع (Clone):**
   ```bash
   git clone <REPO_URL>
   cd LMS
   ```

2. **استعادة الحزم وبناء المشروع:**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **تحديث قاعدة البيانات (Apply Migrations):**
   ```bash
   dotnet ef database update --project LMS.Persistence --startup-project LMS.API
   ```

4. **تشغيل المشروع:**
   ```bash
   dotnet run --project LMS.API
   ```
   عند بدء التشغيل، ستتم إعادة توجيهك تلقائياً إلى صفحة Swagger التفاعلية:
   👉 `https://localhost:5001/swagger` أو `http://localhost:5000/swagger`

5. **تشغيل الاختبارات:**
   ```bash
   dotnet test
   ```

---

## ⚙ تهيئة الإعدادات (Configuration)

يتم ضبط الإعدادات عبر ملف `LMS.API/appsettings.json` أو ملفات البيئات الخاصة مثل `appsettings.Development.json` أو **User Secrets**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LmsDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;",
    "LMSConnectionString": "Server=localhost;Database=LmsDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Issuer": "LmsAPI",
    "Audience": "LmsMobile,LmsDashboard",
    "ExpiryInDays": 7,
    "RefreshTokenExpiryDays": 30,
    "Secret": "YOUR_STRONG_SECRET_KEY_AT_LEAST_32_CHARS_LONG"
  },
  "EmailSettings": {
    "Email": "noreply@domain.com",
    "Name": "LMS Team",
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your_email@gmail.com",
    "Password": "your_app_password",
    "VerificationCodeExpiryMinutes": 10
  },
  "LiveKit": {
    "Url": "wss://your-subdomain.livekit.cloud",
    "ApiKey": "YOUR_LIVEKIT_API_KEY",
    "ApiSecret": "YOUR_LIVEKIT_API_SECRET",
    "TokenLifetimeMinutes": 1440,
    "JoinLeadMinutes": 15
  },
  "Scheduling": {
    "DaysAhead": 30,
    "MinimumBreakMinutes": 15,
    "AttendanceLateGraceMinutes": 15,
    "HostNoShowGraceMinutes": 15,
    "InstructorLockHours": 24,
    "LearnerLockHours": 24
  }
}
```

---

## 🌱 أوامر تجهيز البيانات (Data Seeding CLI)

يوفر المشروع علامات سطر أوامر (CLI Flags) جاهزة وسهلة لتغذية قاعدة البيانات بالبيانات الافتراضية والتجريبية:

| الأمر (Command Flag) | الوصف |
| :--- | :--- |
| `dotnet run --project LMS.API -- --seed` | بذر المستخدمين الأساسيين، الأدوار، والصلاحيات الافتراضية |
| `dotnet run --project LMS.API -- --seed-course-categories` | بذر تصنيفات وتصنيفات الدورات التعليمية |
| `dotnet run --project LMS.API -- --seed-subscription-plans` | بذر خطط وباقات الاشتراكات الافتراضية |
| `dotnet run --project LMS.API -- --seed-courses` | بذر نماذج للدورات والمواد التعليمية |
| `dotnet run --project LMS.API -- --seed-package-tiers` | بذر فئات الحزم وساعات التدريب |
| `dotnet run --project LMS.API -- --seed-availability` | بذر نوافذ توافر المعلمين وتوليد المواعيد المؤرخة |
| `dotnet run --project LMS.API -- --seed-sessions` | بذر جلسات تجريبية، حجوزات، وطلبات إعادة جدولة |
| `dotnet run --project LMS.API -- --seed-policies` | بذر نصوص وبنود سياسات المنصة والشروط والأحكام |
| `dotnet run --project LMS.API -- --seed-help-center` | بذر أقسام ومقالات مركز المساعدة والأسئلة الشائعة |
| `dotnet run --project LMS.API -- --purge-deleted-users` | حذف نهائي صلب (Hard Delete) لجميع المستخدمين المؤشرين كمحذوفين |

---

## 📡 التكاملات اللحظية والمهام الخلفية

### 1. نقاط اتصال SignalR Hubs
* **محادثات الطلاب والمعلمين:**
  * Endpoint: `/hubs/conversations`
  * الغرض: إرسال واستقبال الرسائل، مؤشرات الكتابة، إشعارات القراءة الفورية.
* **تذاكر الدعم الفني:**
  * Endpoint: `/hubs/support-tickets`
  * الغرض: المحادثة المباشرة بين صاحب التذكرة وفريق الدعم الفني وتحديث حالة التذكرة آنياً.

### 2. مهام Hangfire المجدولة
* **`MaterializeAvailabilityJob`**: فحص وتوليد فترات التوافر اليومية والمستقبلية للمعلمين تلقائياً.
* **`SessionAttendanceAuditJob`**: فحص حضور الجلسات وتحديث الحالات تلقائياً في حال غياب المعلم أو انتهاء وقت الجلسة.
* **`CouponExpirationJob`**: مراجعة صلاحية الكوبونات وتعطيل الكوبونات المنتهية.

---

## 🔒 الأمان والحماية المتقدمة

* **نظام حماية الطلبات المتكررة (Rate Limiting):** تقييد عدد محاولات الدخول والتسجيل وطلب رموز التحقق لكل IP وعميل لمنع هجمات التخمين والحرمان من الخدمة (DDoS).
* **Security Headers & CSP:** تفعيل ترويسات الأمان الصارمة مثل `X-Frame-Options`, `X-Content-Type-Options`, `Content-Security-Policy`, `Strict-Transport-Security (HSTS)`.
* **CORS Policy:** سياسة مرنة ومحكمة لدعم مختلف عملاء الويب (Dashboard) وتطبيقات الهواتف (Flutter/Mobile).
* **إدارة المناطق الزمنية (Timezone Middleware):** تتبع المنطقة الزمنية للعميل تلقائياً عبر الترويسات لضمان دقة مواعيد الحصص والتوافر مهما اختلفت دول الطلاب والمعلمين.

---

## 📑 التوثيق وأدوات المطورين (Swagger & Postman)

### 1. Swagger UI
* متاح عند تشغيل السيرفر على الرابط: `https://localhost:5001/swagger`
* يدعم مصادقة JWT مباشرة عبر زر **Authorize** (`Bearer <your_token>`).
* يدعم التبديل بين اللغات عبر Header `Accept-Language` (`ar` أو `en`).
* يدعم حقن المنطقة الزمنية تلقائياً عبر `X-Timezone-Id`.

### 2. مزامنة مجموعة Postman تلقائياً
يحتوي مجلد `scripts/` على سكربتات PowerShell مؤتمتة لتحويل مستند الـ OpenAPI (`v1.json`) مباشرة إلى مجموعة Postman جاهزة ومحدثة بكافة الـ Endpoints والمتغيرات:
```powershell
./scripts/Update-PostmanCollection.ps1
```
الملفات الناتجة تتوفر في المجلدين:
* `openapi/v1.json`
* `postman/LMS.postman_collection.json`

### 3. لوحة مراقبة الطلبات (NetTracker Dashboard)
* تم دمج أداة NetTracker لمراقبة أداء واجهات البرمجة التطبيقية وزمن الاستجابة وسجلات الأخطاء تفاعلياً.
* يمكن الوصول إليها على المسار: `/net-tracker/dashboard`

---

## 📚 أدلة وتوثيقات إضافية

للمزيد من الشروحات التفصيلية الموجهة لمطوري الواجهات (Flutter & Web)، يرجى مراجعة الأدلة الموجودة في مجلد `docs/`:

| التوثيق | الموضوع المشروح |
| :--- | :--- |
| 📖 [chunked-upload-api.ar.md](file:///chunked-upload-api.ar.md) | دليل رفع الملفات الكبيرة والمجزأة (Chunked Upload) |
| 🎟 [subscription-coupons-api.ar.md](file:///docs/subscription-coupons-api.ar.md) | دليل الكوبونات وحساب الخصومات للفرونت والموبايل |
| 💬 [conversations-chat-api.ar.md](file:///docs/conversations-chat-api.ar.md) | دليل المحادثات والشات الفوري وربط SignalR |
| 🎫 [support-tickets-api.ar.md](file:///docs/support-tickets-api.ar.md) | دليل نظام تذاكر الدعم الفني الكامل |
| 📱 [learner-device-limit.ar.md](file:///docs/learner-device-limit.ar.md) | دليل سياسة تحديد أجهزة الطلاب |
| 📅 [instructor-availability-admin.ar.md](file:///docs/instructor-availability-admin.ar.md) | دليل نوافذ توافر المعلمين والتوليد للإدارة |
| 👤 [learner-profile-api.ar.md](file:///docs/learner-profile-api.ar.md) | دليل الملف الشخصي للطالب وحزم الساعات |
| ⭐ [session-ratings-api.ar.md](file:///docs/session-ratings-api.ar.md) | دليل تقييمات الجلسات والمراجعات |
| 📢 [banners-ads-api.ar.md](file:///docs/banners-ads-api.ar.md) | دليل الإعلانات والبانرات |

---

> تم إعداد هذا الملف لتسهيل عملية التطوير، النشر، ودمج الواجهات الأمامية وتطبيقات الموبايل مع منصة الـ LMS.
