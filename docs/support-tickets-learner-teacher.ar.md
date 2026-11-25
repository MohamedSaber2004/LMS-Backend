# دليل الفرونت إند: تذاكر الدعم الفني للطالب والمدرس (Learner & Instructor)

**الجمهور المستهدف:** مطورو تطبيقات الفرونت إند الخاصة بالمتعلم (Learner App/Web) والمدرس (Instructor Portal).  
**الهدف:** توفير شاشات الدعم الذاتي، إنشاء تذاكر الاستفسارات والمشاكل، متابعة الردود لحظياً، وتقييم جودة الحل.

---

## 1. الفكرة العامة وتجربة المستخدم (User Experience)

### تجربة الطالب (Learner):
1. **شاشة تذاكري (My Tickets):**
   - يرى الطالب تذاكره فقط مع حالتها الحالية (مفتوحة `Open`، جاري الحل `In Progress`، تم الحل `Resolved`، مغلقة `Closed`).
   - إمكانية التصفية بحالة التذكرة أو البحث في تذاكره.
2. **شاشة / نافذة إنشاء تذكرة (+ Create Ticket):**
   - **العنوان (Subject):** ملخص المشكلة (مثل: "فيديو الدرس الرابع لا يعمل").
   - **التصنيف (Category):** اختيار من قائمة (حسابات الطلاب، مشتريات واشتراكات، مناهج وفيديوهات، مشاكل تقنية).
   - **الأولوية (Priority):** عادي `Low`، متوسط `Medium`، هام `High`، طارئ `Urgent`.
   - **الوصف (Description):** شرح المشكلة بالتفصيل.
   - **سياق إضافي (اختياري):** ربط التذكرة بكورس معين `relatedCourseId` أو درس `relatedLessonId`.
   - **المرفقات (Attachments):** رفع صور أو لقطات شاشة أو ملفات توضح المشكلة.
3. **شاشة تفاصيل التذكرة والمحادثة (Ticket Details & Chat):**
   - عرض تفاصيل التذكرة الأساسية وكود التذكرة (مثل `TICK-1048`).
   - شات تفاعلي بين الطالب وفريق الدعم.
   - إمكانية إرسال ردود جديدة ومرفقات.
4. **إغلاق التذكرة والتقييم (Close & CSAT Rating):**
   - عند حل المشكلة، يظهر للطالب زر لتقييم تجربة الدعم بنجوم (من 1 إلى 5 نجوم) مع كتابة ملاحظة اختيارية وإغلاق التذكرة.

---

### تجربة المدرس (Instructor):
- نفس شاشات الطالب ولكن عبر بوابة المدرس.
- تصنيفات التذاكر تركز على: المناهج ورفع الفيديوهات، الامتحانات والتصحيح، المحفظة وسحب الأرباح، والفصول التفاعلية المباشرة.

---

## 2. جدول الـ Enums الخاص بواجهات الطالب والمدرس

### أولاً: حالات التذكرة (`SupportTicketStatus`)
| القيمة الرقمية | الاسم | النص المعروض للطالب/المدرس | لون الشارة |
|---|---|---|---|
| `0` | `Open` | قيد الانتظار | أصفر / Amber |
| `1` | `InProgress` | جاري المتابعة من الدعم | أزرق / Blue |
| `2` | `Resolved` | تم الحل | أخضر / Green |
| `3` | `Closed` | مغلقة | رمادي / Gray |

### ثانياً: الأولويات (`SupportTicketPriority`)
| القيمة الرقمية | الاسم | النص المعروض |
|---|---|---|
| `0` | `Low` | استفسار عادي |
| `1` | `Medium` | متوسطة |
| `2` | `High` | مشكلة هامة |
| `3` | `Urgent` | مشكلة طارئة جداً |

### ثالثاً: التصنيفات (`SupportTicketCategory`)
| القيمة الرقمية | الاسم البرمجي | النص المعروض في القائمة المنسدلة |
|---|---|---|
| `0` | `CurriculumAndVideo` | المناهج والفيديوهات (Curriculum & Video) |
| `1` | `BillingAndSubscriptions` | الفواتير والاشتراكات (Billing & Subscriptions) |
| `2` | `StudentAccounts` | إدارة الحساب (Student Accounts) |
| `3` | `ExamsAndGrading` | الامتحانات والدرجات (Exams & Grading) |
| `4` | `TechnicalAndPlatform` | مشاكل المنصة والتقنية (Technical & Platform) |
| `5` | `GeneralInquiry` | استفسار عام (General Inquiry) |

> **💡 جلب التصنيفات ديناميكياً:**
> بدلاً من تثبيت التصنيفات في كود الفرونت، يمكن جلب قائمة التصنيفات النشطة المحدثة من السيرفر مباشرة عبر الـ Endpoint:
> **`GET /api/v1/support/categories`**  
> تعيد قائمة التصنيفات المفعلة لملء القوائم المنسدلة (Dropdowns) في شاشة `+ Create Ticket` وشاشة الفلاتر.

---

## 3. مسارات الطالب (Learner Endpoints)

> **Base URL:** `https://lms-api.runasp.net/api/v1/learner/support/tickets`  
> **Headers:** `Authorization: Bearer <token>`

### 1) جلب تذاكر الطالب الحالية (صفحة "تذاكري")
- **Endpoint:** `GET /api/v1/learner/support/tickets`
- **Query Parameters:**
  - `pageNumber`: رقم الصفحة (افتراضي 1).
  - `pageSize`: عدد العناصر (افتراضي 20).
  - `status`: تصفية بحالة التذكرة (اختياري: `0`, `1`, `2`, `3`).
  - `searchTerm`: كلمة بحث (اختياري).
- **مثال الاستجابة الناجحة:**
```json
{
  "success": true,
  "statusCode": 200,
  "data": {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "ticketNumber": "TICK-1048",
        "subject": "الفيديو لا يعمل في الدرس الثاني",
        "category": 0,
        "categoryName": "Curriculum & Video",
        "priority": 2,
        "priorityName": "High",
        "status": 1,
        "statusName": "In Progress",
        "requesterRole": "Learner / Student",
        "assignedToName": "Dina Farouk",
        "createdAt": "2026-11-25T08:00:00Z",
        "updatedAt": "2026-11-25T08:30:00Z",
        "messagesCount": 2,
        "satisfactionRating": null
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 1,
    "totalCount": 1
  }
}
```

---

### 2) إنشاء تذكرة جديدة للطالب
- **Endpoint:** `POST /api/v1/learner/support/tickets`
- **Body:**
```json
{
  "subject": "مشكلة في تشغيل فيديو الدرس الرابع",
  "description": "الفيديو يتوقف عند الدقيقة 04:15 ولا يكتمل التحميل.",
  "category": 0,
  "priority": 2,
  "relatedCourseId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "relatedLessonId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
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

---

### 3) تفاصيل التذكرة ورسائل الشات
- **Endpoint:** `GET /api/v1/learner/support/tickets/{id}`
- **Response:** تعيد بيانات التذكرة وقائمة `messages` وقائمة `attachments`.
> **ملاحظة أمان:** الملاحظات الداخلية الخاصة بالدعم (`isInternalNote: true`) يتم حجبها تلقائياً من السيرفر ولن تظهر أبداً للطالب أو المدرس.

---

### 4) إرسال رد في شات التذكرة
- **Endpoint:** `POST /api/v1/learner/support/tickets/{id}/messages`
- **Body:**
```json
{
  "content": "قمت بتحديث المتصفح وما زال العطل موجوداً.",
  "attachments": []
}
```

---

### 5) إغلاق التذكرة وتقييم الخدمة بنجوم (1-5 نجوم)
- **Endpoint:** `POST /api/v1/learner/support/tickets/{id}/rate`
- **Body:**
```json
{
  "rating": 5,
  "feedback": "شكراً جزيلاً، تم حل المشكلة سريعاً.",
  "closeTicket": true
}
```

---

## 4. مسارات المدرس (Teacher Endpoints)

> **Base URL:** `https://lms-api.runasp.net/api/v1/teacher/support/tickets`  
> **Headers:** `Authorization: Bearer <token>`  
> **الصلاحية:** `Instructor`

المسارات مطابقة تماماً لمسارات الطالب ولكن تحت البادئة `/teacher/`:
1. `GET /api/v1/teacher/support/tickets`: استعراض تذاكر المدرس فقط.
2. `POST /api/v1/teacher/support/tickets`: إنشاء تذكرة للمدرس.
3. `GET /api/v1/teacher/support/tickets/{id}`: تفاصيل تذكرة المدرس وسجل المحادثة.
4. `POST /api/v1/teacher/support/tickets/{id}/messages`: إرسال رد من المدرس.
5. `POST /api/v1/teacher/support/tickets/{id}/rate`: إغلاق التذكرة والتقييم.

---

## 5. التحديث اللحظي للشات (SignalR Hub)

- **رابط الـ Hub:** `https://lms-api.runasp.net/hubs/support-tickets?access_token=<JWT_TOKEN>`
- **الانضمام لمحادثة التذكرة المفتوحة:**
```javascript
// عند فتح شاشة التذكرة
connection.invoke("JoinTicketGroup", ticketId);

// الاستماع للرسائل الجديدة الواردة من فريق الدعم
connection.on("TicketMessageReceived", (message) => {
    console.log("رسالة جديدة من الدعم:", message);
    appendMessageToChat(message);
});

// الاستماع لتغير حالة التذكرة (مثل تحويلها إلى Resolved)
connection.on("TicketStatusChanged", (data) => {
    console.log("تغيرت حالة التذكرة إلى:", data.statusName);
    updateTicketStatusBadge(data.status);
});

// عند مغادرة الشاشة
connection.invoke("LeaveTicketGroup", ticketId);
```
