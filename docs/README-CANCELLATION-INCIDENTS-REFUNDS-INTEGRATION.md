# دليل تكامل الويب والموبايل: الإلغاء، صلاحية الـ 7 أيام، تحذيرات المدرسين، والـ Refund

هذا المستند يشرح للـ **Frontend (Web)** والـ **Mobile (Flutter)** التغييرات الجديدة في الـ Backend، الـ Endpoints المطلوبة، والـ UI States المتوقعة بعد تحديثات الإلغاء والـ Reschedule والـ Refund.

---

## 1. الإلغاء وإرجاع الكريديت بصلاحية 7 أيام

### ما الذي تغيّر في الـ Backend؟
- إلغاء الطالب لحصة فردي **قبل 12 ساعة أو أكثر**:
  - يعود الكريديت للطالب ويُفتح الموعد مجدداً في جدول المدرس.
  - **جديد:** إذا كانت الباقة منتهية (`IsExpired == true` أو `ExpiresAtUtc <= now`) وقت الإلغاء، يتم تفعيل الباقة وإعادة الكريديت بصلاحية **7 أيام جديدة** (`ExpiresAtUtc = now + 7 days`) ليعيد الطالب الحجز خلالها (ليس شرطاً أن تكون الحصة نفسها داخل الـ 7 أيام).
  - يتم تسجيل حركة في سجل الكريديت (`PackageCreditTransactions`) من نوع `CancellationRefund` (`3`) مع وصف يوضح إن كان الإرجاع بصلاحية 7 أيام.
- إلغاء الطالب **أقل من 12 ساعة**:
  - يمكن للطالب الإلغاء لكن يخسر الكريديت ولا يمكنه عمل Reschedule.
- عدم حضور الطالب (No-show):
  - يخسر الكريديت.

### المطلوب من الفرونت والموبايل
1. **شاشة تفاصيل الحجز / نافذة تأكيد الإلغاء:**
   - قبل الإلغاء بأكثر من 12 ساعة: عرض رسالة توضح أنه سيتم إرجاع الكريديت (وإذا كانت الباقة منتهية: *"سيعود الكريديت بصلاحية 7 أيام لإعادة الحجز"*).
   - أقل من 12 ساعة: عرض تحذير واضح بأن الكريديت **لن يُسترد** وإخفاء/تعطيل زر `Reschedule`.
2. **شاشة المحفظة وسجل الكريديت (`GET /api/v1/learner/packages/transactions`):**
   - إظهار حركات `CancellationRefund` (`type = 3`) مع حقل `description` و `expiresAtUtc` للباقة بعد الإرجاع.

---

## 2. تحذيرات وتصعيد المدرسين (`Instructor Incidents`)

### ما الذي تغيّر في الـ Backend؟
- عند إلغاء المدرس متأخراً (أقل من `InstructorLockHours = 12`) أو عدم حضوره للحصة (`NoShow`):
  - **أول مخالفة غير معذورة:** يُسجَّل على المدرس `Warning` (`action = 1`).
  - **عند التكرار:** يُسجَّل `Escalated` (`action = 2`) لمراجعة الإدارة.
- المدرس **لا يتقاضى أجراً** عن الحصة التي لم يقدمها (يتم عكس الأرباح المعلقة تلقائياً).

### Enums
```ts
// InstructorIncidentType
1 = LateCancellation
2 = NoShow

// InstructorIncidentAction
1 = Warning
2 = Escalated
3 = Excused
```

### الـ Endpoints الجديدة

#### للمدرس (Teacher)
- **جلب سجل التحذيرات والتصعيدات الخاصة بالمدرس:**
  ```http
  GET /api/v1/teacher/incidents?page=1&pageSize=20
  Authorization: Bearer <token>
  ```

#### للإدارة (Admin / SubAdmin)
- **جلب كل الحوادث مع فلترة:**
  ```http
  GET /api/v1/admin/instructor-incidents?instructorId={guid}&type={1|2}&action={1|2|3}&page=1&pageSize=20
  Authorization: Bearer <token>
  ```
- **مراجعة حادثة (قبول عذر أو تسجيل قرار الإدارة):**
  ```http
  PUT /api/v1/admin/instructor-incidents/{id}/review
  Authorization: Bearer <token>
  Content-Type: application/json

  {
    "isExcused": true,
    "adminNotes": "تم قبول العذر الطبي للمدرس"
  }
  ```

### المطلوب من الفرونت والموبايل
- **تطبيق/بوابة المدرس:** شاشة *"سجل التنبيهات والمخالفات"* تعرض النوع (`LateCancellation` / `NoShow`)، الإجراء (`Warning` / `Escalated` / `Excused`)، والتاريخ، والسبب.
- **لوحة الأدمن:** جدول لمراجعة التحذيرات والتصعيدات مع فلترة وزر **مراجعة / قبول عذر** (`PUT .../review`).

---

## 3. نظام الاسترداد المالي اليدوي (`Refund Requests`) — بدون Payment Gateway

### الفكرة
لعدم وجود Payment Gateway حالياً، يتم تنفيذ التحويل المالي خارج السيستم، لكن **الطلب، الأهلية، القرار، المبلغ، ورقم عملية الاسترداد** تُسجَّل بالكامل داخل السيستم.

### Enums
```ts
// RefundRequestStatus
1 = PendingReview
2 = Approved
3 = Rejected

// RefundEligibilityType
1 = FullWithin14Days             // لم يُستخدم أي كريديت وخلال 14 يوم من الشراء
2 = PartialReviewRequired        // استُخدم جزء من الباقة -> مراجعة Support
3 = OutsideWindowReviewRequired  // تجاوز 14 يوم -> مراجعة Support
```

### الـ Endpoints الجديدة

#### للطالب (Learner)
- **تقديم طلب Refund لباقة فردي:**
  ```http
  POST /api/v1/learner/refund-requests
  Authorization: Bearer <token>
  Content-Type: application/json

  {
    "learnerPackageId": "<package-guid>",
    "reason": "سبب طلب الاسترداد"
  }
  ```
  - يمنع السيستم وجود أكثر من طلب `PendingReview` لنفس الباقة.
  - يحسب السيستم `eligibilityType` و `requestedAmount` تلقائياً.

- **جلب طلبات الـ Refund الخاصة بالطالب:**
  ```http
  GET /api/v1/learner/refund-requests
  Authorization: Bearer <token>
  ```

#### للإدارة والدعم (Admin / SubAdmin)
- **جلب كل طلبات الـ Refund مع فلترة:**
  ```http
  GET /api/v1/admin/refund-requests?status={1|2|3}&eligibilityType={1|2|3}&page=1&pageSize=20
  Authorization: Bearer <token>
  ```
- **تفاصيل طلب Refund محدد:**
  ```http
  GET /api/v1/admin/refund-requests/{id}
  Authorization: Bearer <token>
  ```
- **الموافقة على الطلب وتسجيل رقم عملية الاسترداد:**
  ```http
  POST /api/v1/admin/refund-requests/{id}/approve
  Authorization: Bearer <token>
  Content-Type: application/json

  {
    "approvedAmount": 500.00,
    "refundTransactionReference": "TXN-987654",
    "adminDecisionNotes": "تم التحويل عبر انستاباي"
  }
  ```
  - **ملاحظة مهمة:** `approvedAmount` يجب أن يكون `> 0`، و `refundTransactionReference` إجباري.
  - عند الموافقة يتم تعطيل الباقة (`MarkExpired`) وتسجيل حركة `AdminAdjustment` في `PackageCreditTransactions`.

- **رفض الطلب:**
  ```http
  POST /api/v1/admin/refund-requests/{id}/reject
  Authorization: Bearer <token>
  Content-Type: application/json

  {
    "adminDecisionNotes": "سبب الرفض"
  }
  ```

### المطلوب من الفرونت والموبايل
- **تطبيق/بوابة الطالب:**
  - زر *"طلب استرداد (Refund)"* في شاشة تفاصيل الباقة (يُخفى أو يُعطل إذا كان هناك طلب `PendingReview` بالفعل لنفس الباقة).
  - شاشة *"طلبات الاسترداد"* تعرض الحالة (`PendingReview` / `Approved` / `Rejected`)، نوع الأهلية، المبلغ المسترد، ورقم عملية الاسترداد عند الموافقة.
- **لوحة الأدمن / Support:**
  - شاشة *"طلبات الـ Refund"* مع فلاتر الحالة ونوع الأهلية (`FullWithin14Days` vs `PartialReviewRequired` vs `OutsideWindowReviewRequired`).
  - فورم **موافقة** يفرض إدخال المبلغ المسترد + رقم عملية الاسترداد (`refundTransactionReference`).
  - فورم **رفض** يفرض إدخال سبب الرفض (`adminDecisionNotes`).
