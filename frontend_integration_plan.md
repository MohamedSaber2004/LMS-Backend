# Frontend Integration Plan: الباقات، الكريديت، الحجز والتجديد التلقائي

> [!NOTE]
> هذا الدليل يشرح للفرونت إند كل التغييرات والـ APIs الجديدة/المعدلة وكيفية ربطها في الواجهة (Web / Flutter) مع مراعاة عدم وجود Payment Gateway حالياً.

---

## 1. ملخص التغييرات على البيانات (Contracts)

### 1.1 الباقة (`LearnerPackageDto`)
حقول جديدة ستُضاف للـ DTO في استجابات المحفظة (`GetLearnerWallet`) وقائمة باقاتي (`GetMyPackages`):
```json
{
  "id": "guid",
  "packageName": "Gold 10h",
  "totalHours": 10,
  "remainingHours": 6.5,
  "expiresAtUtc": "2027-01-27T11:29:00Z",
  "expiresAtLocal": "2027-01-27T13:29:00+02:00",
  "daysRemaining": 29,
  "isExpired": false,
  "autoRenewEnabled": false,
  "nextRenewalAtUtc": null,
  "nextRenewalAtLocal": null,
  "nextRenewalAmount": 120.00
}
```
> **ملاحظة التوقيت:** جميع المواعيد ترجع بـ UTC وبتوقيت بلد الطالب (`*Local`) بناءً على الـ `CountryId` أو الهيدر `X-Time-Zone` الذي يرسله الفرونت إند.

### 1.2 أنواع حركات الكريديت (`CreditTransactionType`)
| القيمة | الاسم | المعنى في الواجهة |
| :--- | :--- | :--- |
| `1` | `Purchase` | شراء باقة (إضافة كريديت) |
| `2` | `BookingDeduction` | خصم لحجز حصة |
| `3` | `CancellationRefund` | استرجاع بعد إلغاء حصة |
| `4` | `Expiration` | انتهاء صلاحية كريديت غير مستخدم (بعد 30 يوم) |
| `5` | `AdminAdjustment` | تعديل يدوي من الأدمن |
| `6` | `AutoRenewGrant` | تجديد تلقائي |

---

## 2. الشاشات والـ Flows المطلوبة من الفرونت إند

### 2.1 داشبورد الطالب / المحفظة (Wallet & Packages)
- **المصدر:** `GET /api/v1/learner/packages/wallet` (أو Endpoint المحفظة الحالي).
- **ما يجب عرضه:**
  1. **الرصيد المتاح النشط** (`remainingSessions` / `remainingHours`) — الباقات المنتهية لا تدخل في الإجمالي.
  2. **تاريخ انتهاء الصلاحية** لكل باقة بتوقيت الطالب (`expiresAtLocal`) وشارة بعدد الأيام المتبقية (`daysRemaining`)، مع تنبيه بصري إذا كان أقل من 5 أيام.
  3. **توضيح للعميل:** الكريديت غير المستخدم ينتهي بعد 30 يوماً، أما الحصص المحجوزة مسبقاً فتبقى قائمة حتى لو موعدها بعد انتهاء الباقة.
  4. **قسم التجديد التلقائي (Auto-Renewal)** داخل كارت كل باقة نشطة:
     - `Toggle` لتفعيل/إلغاء التجديد التلقائي (مغلق `false` افتراضياً).
     - عرض ميعاد التجديد (`nextRenewalAtLocal`) والمبلغ (`nextRenewalAmount`).
     - عند الإيقاف: عرض رسالة تأكيد توضح إن **"إلغاء التجديد لن يفقدك أي حصص مدفوعة أو محجوزة"**.

### 2.2 أزرار التجديد التلقائي (Auto-Renew APIs)
- **تفعيل:** `POST /api/v1/learner/packages/{packageId}/auto-renew/enable`
- **إيقاف:** `POST /api/v1/learner/packages/{packageId}/auto-renew/disable`
- **ملاحظة (بدون Payment Gateway):** عند التفعيل وحلول الموعد، سيتم إنشاء فاتورة `Pending` وإرسال إشعار للطالب لإتمام الدفع (لا يوجد خصم بنكي تلقائي حالياً).

### 2.3 شاشة تأكيد الحجز (Booking Quote / Preview)
- **الخطوة الجديدة قبل تأكيد الحجز:** استدعاء Endpoint المعاينة:
  `POST /api/v1/learner/sessions/booking-quote`
- **الـ Body:**
  ```json
  {
    "instructorId": "guid",
    "startsAtUtc": "2027-01-10T15:00:00Z",
    "durationMinutes": 60,
    "type": 1
  }
  ```
- **الاستجابة (`BookingQuoteDto`):**
  ```json
  {
    "isFreeTrial": false,
    "requiredCredits": 2,
    "requiredHours": 1.0,
    "estimatedPrice": 20.00,
    "selectedPackageId": "guid",
    "selectedPackageName": "Gold 10h",
    "balanceBefore": 10,
    "balanceAfter": 8,
    "canBook": true,
    "blockingReason": null,
    "startsAtLocal": "2027-01-10T17:00:00+02:00",
    "endsAtLocal": "2027-01-10T18:00:00+02:00"
  }
  ```
- **التعامل في الواجهة:**
  - عرض ملخص الخصم (**هيتخصم منك كذا، رصيدك قبل/بعد**) قبل تفعيل زر **"تأكيد الحجز"**.
  - إذا كان `canBook === false`: تعطيل زر التأكيد وعرض `blockingReason` (تعارض موعد / رصيد غير كافٍ / المدرس خارج فئة الباقة).
  - **التعامل مع `409 Conflict`:** عند الضغط المتكرر أو الحجز المتزامن، تعطيل الزر أثناء الـ Loading وعرض رسالة "تم تحديث الرصيد أو حجز الموعد، يرجى المحاولة مرة أخرى".

### 2.4 سجل استخدام الكريديت (Credit Ledger / History)
- **المصدر:** `GET /api/v1/learner/packages/transactions?page=1&pageSize=20&packageId=&type=`
- **ما يجب عرضه (جدول/قائمة):**
  - نوع الحركة (`Purchase`, `BookingDeduction`, `CancellationRefund`, `Expiration`...) بألوان مميزة (`+` أخضر للإضافة، `-` أحمر للخصم/الانتهاء).
  - الرصيد بعد الحركة (`balanceAfterSessions`).
  - الوصف / رابط الحصة (`sessionId`) إن وجد.
  - التاريخ والوقت بتوقيت الطالب (`occurredAtLocal`).

---

## 3. Checklist سريعة لفريق الفرونت إند
- [ ] إرسال الهيدر `X-Time-Zone` (مثل `Africa/Cairo` أو `Asia/Riyadh`) في حالة رغبة الطالب بتغيير توقيته يدوياً.
- [ ] تحديث كارت الباقات لعرض `expiresAtLocal` و `daysRemaining` وحالة `isExpired`.
- [ ] إضافة `Toggle` للـ Auto-Renew مع رسالة تأكيد الإيقاف وموعد/قيمة التجديد.
- [ ] ربط شاشة ما قبل الحجز بـ `booking-quote` وعرض الرصيد قبل/بعد الحجز.
- [ ] إضافة Loading / Disable على زر "تأكيد الحجز" ومعالجة خطأ `409 Conflict`.
- [ ] إضافة تبويب "سجل الكريديت" في داشبورد الطالب وربطه بـ `transactions`.
