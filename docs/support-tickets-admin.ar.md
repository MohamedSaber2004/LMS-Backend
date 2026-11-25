# دليل الفرونت إند: لوحة تحكم إدارة الدعم الفني (Admin Support Dashboard)

**الجمهور المستهدف:** مطورو فرونت إند لوحة تحكم الإدارة (Admin Dashboard / Sophia LMS Portal).  
**المرجع البصري:** شاشة `lms-innovation-bay.vercel.app/support` المرفقة.  
**الصلاحيات المطلوبة:** `Admin` أو `SubAdmin` مع تصريح `SupportTicketsRead`.

---

## 1. مكونات شاشة لوحة التحكم (Matching the Screenshot UI)

تتكون الشاشة من 4 مناطق رئيسية:

```
+-------------------------------------------------------------------------------------------------------+
|  Sophia LMS  |  [Support Tickets (4)]  [Knowledge Base & FAQs (7)]  [System Health (99.98%)]  ...       |
+-------------------------------------------------------------------------------------------------------+
|  [ 142 Lifetime Tickets (+12%) ]  [ 8 In Progress (Needs Attention) ]  [ < 2h SLA (Super Fast) ]  ... |
+-------------------------------------------------------------------------------------------------------+
|  [ Search by ID, subject, requester... ]      [ All Statuses v ]   [ All Priorities v ]  [+ Create]  |
+-------------------------------------------------------------------------------------------------------+
|  TICKET & SUBJECT  |  REQUESTER        |  PRIORITY  |  STATUS       |  ASSIGNED TO    |  UPDATED  |   |
|  TICK-1048         |  Tariq Mansour    |  High      |  * Open       |  Dina Farouk    |  25m ago  | 👁|
|  Curriculum & Video|  Biology Teacher  |            |               |                 |           |   |
+-------------------------------------------------------------------------------------------------------+
```

---

## 2. المسارات وتفاصيل الـ API (Admin Endpoints)

> **Base URL:** `https://lms-api.runasp.net/api/v1/admin/support/tickets`  
> **Headers:** `Authorization: Bearer <token>`

---

### أولاً: بطاقات المؤشرات الإحصائية (Top 4 KPI Metric Cards)

- **Endpoint:** `GET /api/v1/admin/support/tickets/kpi`
- **الغرض:** تغذية البطاقات الإحصائية الأربع العلوية في الشاشة.
- **مثال الاستجابة:**
```json
{
  "success": true,
  "statusCode": 200,
  "data": {
    "lifetimeTicketsCount": 142,
    "lifetimeGrowthPercentage": 12.0,
    "currentlyInProgressCount": 8,
    "needsAttention": true,
    "averageResolutionTimeHours": 1.8,
    "resolutionTimeBadge": "Super fast",
    "resolvedTicketsCount": 122,
    "satisfactionPercentage": 99.2
  }
}
```

#### ربط البيانات بالبطاقات:
1. **البطاقة الأولى (Lifetime logged tickets):**
   - القيمة: `lifetimeTicketsCount` (مثال: `142`).
   - الشارة: `+${lifetimeGrowthPercentage}% this month`.
2. **البطاقة الثانية (In progress):**
   - القيمة: `${currentlyInProgressCount} currently in progress`.
   - الشارة: `Needs attention` (إذا كانت `needsAttention == true`).
3. **البطاقة الثالثة (Resolution Time SLA):**
   - القيمة: `Industry standard < 2h` (أو `averageResolutionTimeHours` ساعة).
   - الشارة: `resolutionTimeBadge` (مثل `Super fast`).
4. **البطاقة الرابعة (Resolved & Satisfaction):**
   - القيمة: `${resolvedTicketsCount} tickets resolved`.
   - الشارة: `${satisfactionPercentage}% positive`.

---

### ثانياً: جدول التذاكر والبحث المتقدم (Tickets Table & Filters)

- **Endpoint:** `GET /api/v1/admin/support/tickets`
- **Query Parameters:**
  - `pageNumber`: رقم الصفحة (افتراضي 1).
  - `pageSize`: عدد العناصر (افتراضي 20).
  - `searchTerm`: يبحث تلقائياً في (كود التذكرة `TICK-1048`، العنوان، اسم مقدم التذكرة، بريده الإلكتروني).
  - `status`: فلتر الحالة (`0`=Open, `1`=InProgress, `2`=Resolved, `3`=Closed).
  - `priority`: فلتر الأولوية (`0`=Low, `1`=Medium, `2`=High, `3`=Urgent).
  - `category`: فلتر التصنيف (`0` إلى `5`).
  - `assignedToUserId`: تصفية بموظف دعم معين (Guid).
  - `onlyUnassigned`: إرسال `true` لعرض التذاكر غير الموزعة فقط.
- **مثال الاستجابة الناجحة:**
```json
{
  "success": true,
  "statusCode": 200,
  "data": {
    "items": [
      {
        "id": "e304bfa4-6c30-4ecb-8b5e-49b49fce8f73",
        "ticketNumber": "TICK-1048",
        "subject": "Video playback stalling for Term 2 Biology Lesson 4",
        "category": 0,
        "categoryName": "Curriculum & Video",
        "priority": 2,
        "priorityName": "High",
        "status": 0,
        "statusName": "Open",
        "requesterId": "6c28f110-8b1e-4cb2-9bb6-31a8bcbe0c8a",
        "requesterName": "Tariq Mansour",
        "requesterEmail": "tariq@example.com",
        "requesterAvatarUrl": null,
        "requesterRole": "Biology Teacher",
        "assignedToUserId": "d5a2d677-96a8-444f-a4d3-138be7da3b2c",
        "assignedToName": "Dina Farouk",
        "assignedToAvatarUrl": null,
        "createdAt": "2026-11-25T08:00:00Z",
        "updatedAt": "2026-11-25T08:35:00Z",
        "messagesCount": 3
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 1,
    "totalCount": 1
  }
}
```

#### أعمدة الجدول في الفرونت إند:
- **TICKET & SUBJECT:** يعرض `ticketNumber` + شارة `categoryName` + `subject`.
- **REQUESTER:** صورة أو أحرف الاسم `TM` + الاسم `requesterName` + الوظيفة `requesterRole` (مثل "Biology Teacher" أو "Learner / Student").
- **PRIORITY:** شارة ملونة حسب `priorityName`:
  - `Urgent`: أحمر.
  - `High`: برتقالي.
  - `Medium`: أزرق فاتح.
  - `Low`: رمادي.
- **STATUS:** نقطة ملونة + `statusName`:
  - `Open`: أصفر.
  - `In Progress`: أزرق.
  - `Resolved`: أخضر.
  - `Closed`: رمادي.
- **ASSIGNED TO:** صورة واسم الموظف المسؤول `assignedToName`، أو كتابة `Unassigned` بلون باهت إذا كانت `null`.
- **UPDATED:** التوقيت النسبي لآخر تحديث (`25m ago`, `1h ago`).
- **ACTION:** زر `👁 View` يفتح نافذة تفاصيل التذكرة والمحادثة.

---

### ثالثاً: تفاصيل التذكرة والمحادثة الكاملة (Get Ticket Details)

- **Endpoint:** `GET /api/v1/admin/support/tickets/{id}`
- **Response:** تعيد كامل تفاصيل التذكرة، والملاحظات الداخلية، والرسائل، والمرفقات.

---

### رابعاً: إجراءات إدارة التذاكر (Admin Actions)

#### 1. تعيين / إعادة تعيين التذكرة لموظف (Assign Ticket):
- **Endpoint:** `POST /api/v1/admin/support/tickets/{id}/assign`
- **Body:**
```json
{
  "assignedToUserId": "d5a2d677-96a8-444f-a4d3-138be7da3b2c"
}
```
*(أرسل `null` لإلغاء التعيين وتحويلها إلى Unassigned)*.

#### 2. تحديث حالة التذكرة (Update Status):
- **Endpoint:** `POST /api/v1/admin/support/tickets/{id}/status`
- **Body:**
```json
{
  "status": 2
}
```
*(0=Open, 1=InProgress, 2=Resolved, 3=Closed)*.

#### 3. تغيير أولوية التذكرة (Update Priority):
- **Endpoint:** `POST /api/v1/admin/support/tickets/{id}/priority`
- **Body:**
```json
{
  "priority": 3
}
```
*(0=Low, 1=Medium, 2=High, 3=Urgent)*.

#### 4. إرسال رد أو كتابة ملاحظة داخلية خاصة بفريق الدعم (Reply or Internal Note):
- **Endpoint:** `POST /api/v1/admin/support/tickets/{id}/messages`
- **Body:**
```json
{
  "content": "تم التواصل مع مهندس المنصة وجاري إصلاح ملف الفيديو.",
  "isInternalNote": true,
  "attachments": []
}
```
> **ميزة هامة:**  
> - إذا كانت `isInternalNote: false`: يظهر الرد للعميل (الطالب أو المدرس).  
> - إذا كانت `isInternalNote: true`: تكون الملاحظة سرية خاصة بفريق الدعم فقط (Internal Note)، وتظهر في الفرونت إند بظل أصفر أو شارة خاصة لتمييزها.

---

### خامساً: إدارة تصنيفات التذاكر (Support Ticket Categories Management)

> **Base URL:** `https://lms-api.runasp.net/api/v1/admin/support/categories`

تتيح للإدارة إضافة وتعديل وترتيب تصنيفات الدعم وحذفها أو تعطيلها ديناميكياً:

#### 1. استعراض كافة التصنيفات (Get All Categories with Ticket Counts):
- **Endpoint:** `GET /api/v1/admin/support/categories`
- **Response `data`:**
```json
[
  {
    "id": "c1f7a0b3-4e2a-4a56-8a9d-5a8b7c6d5e4f",
    "name": "Curriculum & Video",
    "description": "مشاكل تشغيل الفيديوهات والمناهج التعليمية",
    "order": 1,
    "isActive": true,
    "ticketsCount": 42
  },
  {
    "id": "d2e8b1c4-5f3b-4b67-9b0e-6b9c8d7e6f5a",
    "name": "Billing & Subscriptions",
    "description": "الفواتير وتجديد الاشتراكات والمدفوعات",
    "order": 2,
    "isActive": true,
    "ticketsCount": 18
  }
]
```

#### 2. إنشاء تصنيف جديد (Create Category):
- **Endpoint:** `POST /api/v1/admin/support/categories`
- **Body:**
```json
{
  "name": "Live Sessions & Audio",
  "description": "مشاكل المايك والكاميرا في الحصص المباشرة",
  "order": 7
}
```

#### 3. تعديل التصنيف (Update Category):
- **Endpoint:** `PUT /api/v1/admin/support/categories/{id}`
- **Body:**
```json
{
  "name": "Live Sessions & Media",
  "description": "مشاكل البث والصوت في الحصص المباشرة",
  "order": 7,
  "isActive": true
}
```

#### 4. حذف التصنيف (Delete Category):
- **Endpoint:** `DELETE /api/v1/admin/support/categories/{id}`
- **Response:** `200 OK` (حذف ناعم Soft Delete دون التأثير على التذاكر القديمة).

---

## 3. التحديث اللحظي للوحة التحكم (Real-time SignalR Hub)

- **Hub URL:** `https://lms-api.runasp.net/hubs/support-tickets?access_token=<JWT_TOKEN>`
- **الانضمام لغرفة فريق الدعم:**
```javascript
// عند فتح لوحة تحكم الدعم
connection.invoke("JoinSupportStaffGroup");

// عند وصول تذكرة جديدة من طالب أو مدرس
connection.on("TicketCreated", (data) => {
    console.log("تذكرة جديدة:", data.ticketNumber);
    // تحديث الجدول أو إظهار Toast notification
    reloadTicketsTable();
    reloadKpiCards();
});

// عند تغيير حالة تذكرة أو تعيينها
connection.on("TicketStatusChanged", (data) => {
    updateTicketRowStatus(data.ticketId, data.statusName);
});

connection.on("TicketAssigned", (data) => {
    updateTicketRowAssignee(data.ticketId, data.assignedToUserId);
});
```
