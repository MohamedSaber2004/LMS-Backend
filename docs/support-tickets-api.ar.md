# Support Tickets API — دليل الفرونت إند بالعربي

التاريخ: 2026-11-25  
الموديول: نظام إدارة تذاكر الدعم الفني للطلاب والمدرسين وفريق الدعم (Learners, Instructors, Admins)  
التصميم: مطابق لشاشة `lms-innovation-bay.vercel.app/support` (Sophia LMS Support & Help Center).

---

## 1) معلومات عامة وروابط الخدمة

- **REST Base URL:** `https://lms-api.runasp.net/api/v1`
- **SignalR Hub URL:** `https://lms-api.runasp.net/hubs/support-tickets`
  - يتم تمرير الـ JWT Token في الـ query string كالمعتاد: `?access_token=...`.
- **التوثيق (Authentication):** جميع المسارات تتطلب Header:
  `Authorization: Bearer <token>`
- **شكل الاستجابة الموحد:**
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": { ... },
  "message": "...",
  "statusCode": 200
}
```

---

## 2) جداول الـ Enums (القيم الرقمية والنصوص والألوان)

### أولاً: حالة التذكرة (`SupportTicketStatus`)
| الرقم | الاسم البرمجي | الوصف العربي | اللون في التصميم |
|---|---|---|---|
| `0` | `Open` | تذكرة مفتوحة جديدة في انتظار المعالجة | أصفر / Amber |
| `1` | `InProgress` | جاري العمل عليها والمتابعة | أزرق / Blue |
| `2` | `Resolved` | تم حل المشكلة | أخضر / Green |
| `3` | `Closed` | تذكرة مغلقة نهائياً | رمادي / Gray |

### ثانياً: أولوية التذكرة (`SupportTicketPriority`)
| الرقم | الاسم البرمجي | التأثير | اللون في التصميم |
|---|---|---|---|
| `0` | `Low` | استفسار عادي | رمادي / Low |
| `1` | `Medium` | مشكلة متوسطة | أزرق فاتح / Medium |
| `2` | `High` | مشكلة هامة تؤثر على الدروس | برتقالي / High |
| `3` | `Urgent` | عطل حرج أو طارئ | أحمر / Urgent |

### ثالثاً: تصنيفات الدعم الديناميكية (Dynamic Categories Managed by Admin)
تم إلغاء التصنيفات الثابتة (`SupportTicketCategory enum`)، وأصبح مسؤول النظام (Admin) هو المتحكم الوحيد في إضافة، تعديل، ترتيب، وتفعيل فئات وتصنيفات الدعم الفني:
- يستعلم الفرونت إند عن قائمة الفئات النشطة المتاحة للطلاب والمدرسين عبر مسار:
  `GET /api/v1/support/categories`
- عند إنشاء تذكرة يتم إرسال معرف التصنيف `categoryId` (Guid).
- تعيد تفاصيل وخلاصة التذكرة معرف واسم الفئة: `categoryId` و `categoryName`.

---

## 3) مسارات الطلاب (Learner Support Endpoints)

المسار الأساسي: `/api/v1/learner/support/tickets`  
الصلاحية المطلوبة: `Learner`

### 1. استعراض تذاكر الطالب (Get My Tickets)
- **Method:** `GET /api/v1/learner/support/tickets`
- **Query Params:**
  - `pageNumber` (int, افتراضي 1)
  - `pageSize` (int, افتراضي 20)
  - `status` (int اختياري: 0=Open, 1=InProgress, 2=Resolved, 3=Closed)
  - `priority` (int اختياري)
  - `categoryId` (Guid اختياري: فلترة بفئة تذاكر محددة)
  - `searchTerm` (string اختياري)
- **Response `data`:**
```json
{
  "items": [
    {
      "id": "e304bfa4-6c30-4ecb-8b5e-49b49fce8f73",
      "ticketNumber": "TICK-1048",
      "subject": "Video playback stalling for Term 2 Biology Lesson 4",
      "categoryId": "4ac88c5d-eebd-41c3-ab6c-f4d3b442d7f9",
      "categoryName": "الدعم الأكاديمي ومشاكل الفيديو",
      "priority": 2,
      "priorityName": "High",
      "status": 0,
      "statusName": "Open",
      "requesterId": "6c28f110-8b1e-4cb2-9bb6-31a8bcbe0c8a",
      "requesterName": "Tariq Mansour",
      "requesterRole": "Learner / Student",
      "assignedToUserId": "d5a2d677-96a8-444f-a4d3-138be7da3b2c",
      "assignedToName": "Dina Farouk",
      "satisfactionRating": null,
      "createdAt": "2026-11-25T08:30:00Z",
      "updatedAt": "2026-11-25T08:55:00Z",
      "messagesCount": 3
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 1,
  "totalCount": 1
}
```

### 2. إنشاء تذكرة جديدة (Create Ticket)
- **Method:** `POST /api/v1/learner/support/tickets`
- **Body:**
```json
{
  "subject": "مشكلة في تشغيل فيديو الدرس الرابع",
  "description": "الفيديو يتوقف عند الدقيقة 04:15 ولا يكتمل التحميل رغم جودة الاتصال.",
  "categoryId": "4ac88c5d-eebd-41c3-ab6c-f4d3b442d7f9",
  "priority": 2,
  "relatedCourseId": "00000000-0000-0000-0000-000000000000",
  "relatedLessonId": "00000000-0000-0000-0000-000000000000",
  "attachments": [
    {
      "fileName": "screenshot.png",
      "fileUrl": "https://lms-api.runasp.net/uploads/...",
      "fileSize": 204800,
      "fileType": "image/png"
    }
  ]
}
```

### 3. تفاصيل التذكرة وسجل المحادثة (Get Ticket Details & Thread)
- **Method:** `GET /api/v1/learner/support/tickets/{id}`
- **Response `data`:** يرجع بيانات التذكرة بالكامل مع قائمة رسائل الردود `messages` وقائمة المرفقات `attachments`.

### 4. إرسال رد على التذكرة (Reply to Ticket)
- **Method:** `POST /api/v1/learner/support/tickets/{id}/messages`
- **Body:**
```json
{
  "content": "تمت تجربة متصفح آخر والمشكلة مستمرة.",
  "attachments": []
}
```

### 5. إغلاق التذكرة وتقييم الخدمة (Close & CSAT Rating)
- **Method:** `POST /api/v1/learner/support/tickets/{id}/rate`
- **Body:**
```json
{
  "rating": 5,
  "feedback": "تم حل المشكلة بسرعة واحترافية، شكراً لكم.",
  "closeTicket": true
}
```

---

## 4) مسارات المدرسين (Teacher Support Endpoints)

المسار الأساسي: `/api/v1/teacher/support/tickets`  
الصلاحية المطلوبة: `Instructor`

يوفر نفس إمكانيات الطالب مخصصة للمدرس:
- `GET /api/v1/teacher/support/tickets`: استعراض تذاكر المدرس فقط.
- `POST /api/v1/teacher/support/tickets`: إنشاء تذكرة جديدة (مناهج، امتحانات، محفظة وأرباح، إلخ).
- `GET /api/v1/teacher/support/tickets/{id}`: عرض تفاصيل التذكرة ومحادثاتها.
- `POST /api/v1/teacher/support/tickets/{id}/messages`: إرسال رد جديد.
- `POST /api/v1/teacher/support/tickets/{id}/rate`: إغلاق التذكرة أو تقييم الخدمة.

---

## 5) مسارات فريق الدعم والإدارة (Admin Support Dashboard)

المسار الأساسي: `/api/v1/admin/support/tickets`  
الصلاحية المطلوبة: `Admin` أو `SubAdmin`

### 1. استعراض كافة التذاكر (مطابق للجدول في الصورة المرفقة)
- **Method:** `GET /api/v1/admin/support/tickets`
- **Query Params:**
  - `pageNumber` (int)
  - `pageSize` (int)
  - `status` (0=Open, 1=InProgress, 2=Resolved, 3=Closed)
  - `priority` (0=Low, 1=Medium, 2=High, 3=Urgent)
  - `category` (0..5)
  - `assignedToUserId` (Guid اختياري)
  - `onlyUnassigned` (bool اختياري: true لعرض التذاكر غير المعينة فقط)
  - `searchTerm` (string: يبحث بكود التذكرة `TICK-XXXX`، العنوان، اسم مقدم التذكرة، بريده).
- **الحقول المعادة في كل تذكرة:**
  - `ticketNumber`: كود التذكرة (مثل `TICK-1048`)
  - `subject`: العنوان
  - `categoryName`: اسم التصنيف (مثل `Curriculum & Video`)
  - `priorityName`: الأولوية (`High`, `Urgent`, ...)
  - `statusName`: الحالة (`Open`, `In Progress`, ...)
  - `requesterName`: اسم العميل (`Tariq Mansour`)
  - `requesterRole`: صفته في المنصة (`Biology Teacher`, `Math Head`, `Learner / Student`)
  - `assignedToName`: الموظف المسؤول (أو `null` في حال `Unassigned`)
  - `updatedAt` / `createdAt`: التوقيت
  - `messagesCount`: عدد الردود

### 2. إحصائيات الـ KPI العلوية (مطابقة لبطاقات الـ Metric Cards في الصورة)
- **Method:** `GET /api/v1/admin/support/tickets/kpi`
- **Response `data`:**
```json
{
  "lifetimeTicketsCount": 142,
  "lifetimeGrowthPercentage": 12.0,
  "currentlyInProgressCount": 8,
  "needsAttention": true,
  "averageResolutionTimeHours": 1.8,
  "resolutionTimeBadge": "Super fast",
  "resolvedTicketsCount": 122,
  "satisfactionPercentage": 99.2
}
```

### 3. تعيين التذكرة لموظف دعم (Assign Ticket)
- **Method:** `POST /api/v1/admin/support/tickets/{id}/assign`
- **Body:**
```json
{
  "assignedToUserId": "d5a2d677-96a8-444f-a4d3-138be7da3b2c"
}
```
*(تمرير `null` لإلغاء التعيين وتحويلها إلى Unassigned)*.

### 4. تحديث حالة التذكرة (Update Status)
- **Method:** `POST /api/v1/admin/support/tickets/{id}/status`
- **Body:**
```json
{
  "status": 1
}
```
*(0=Open, 1=InProgress, 2=Resolved, 3=Closed)*.

### 5. تحديث أولوية التذكرة (Update Priority)
- **Method:** `POST /api/v1/admin/support/tickets/{id}/priority`
- **Body:**
```json
{
  "priority": 3
}
```

### 6. رد الدعم أو كتابة ملاحظة داخلية خاصة بفريق الدعم (Staff Reply / Internal Note)
- **Method:** `POST /api/v1/admin/support/tickets/{id}/messages`
- **Body:**
```json
{
  "content": "تم فحص السيرفر والخلل تم حله من جانب الـ CDN.",
  "isInternalNote": true,
  "attachments": []
}
```
> عندما تكون `isInternalNote: true`، تظهر الرسالة فقط لموظفي الدعم والإدارة، ويتم حجبها تلقائياً عن الطالب أو المدرس.

---

## 6) التنبيهات اللحظية عبر SignalR (Real-time Events)

- **Hub URL:** `/hubs/support-tickets`
- **الانضمام لغرفة تذكرة محددة:**
```javascript
connection.invoke("JoinTicketGroup", ticketId);
```
- **انضمام موظفي الدعم للوحة المركزية:**
```javascript
connection.invoke("JoinSupportStaffGroup");
```

### الأحداث التي يرسلها السيرفر (Server to Client Events):
1. `TicketCreated`: `{ ticketId, ticketNumber }`
2. `TicketStatusChanged`: `{ ticketId, status, statusName }`
3. `TicketAssigned`: `{ ticketId, assignedToUserId }`
4. `TicketMessageReceived`: كائن رسالة كامل `SupportTicketMessageDto` لتحديث المحادثة لحظياً في الفرونت إند.
