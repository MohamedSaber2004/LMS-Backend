# Frontend Integration Guide: Confirmation, Wallet & Withdrawal

هذا المستند يشرح للفرونت إند التغييرات المطلوبة في الواجهات (Learner, Instructor, Finance/Admin) بناءً على **المرحلة الأولى (Domain & Database)** الخاصة بنظام تأكيد الحصة والمحفظة وطلبات السحب اليدوية (بدون Payment Gateway).

---

## 1. الحالات والـ Enums الجديدة

### `SessionConfirmationStatus` (على مستوى الحصة `Session`)
| Value | Name | المعنى |
|-------|------|--------|
| `0` | `Pending` | الحصة انتهت وبانتظار تأكيد الطالب أو مرور 72 ساعة |
| `1` | `ConfirmedByLearner` | الطالب أكد الحصة يدويًا → الصافي نزل للمدرس في `AvailableBalance` |
| `2` | `AutoConfirmed` | السيستم أكد الحصة تلقائيًا بعد 72 ساعة لثبوت الحضور وعدم وجود شكوى |
| `3` | `UnderReview` | الحصة قيد مراجعة الدعم (شكوى أو حضور غير واضح) |
| `4` | `Disputed` | تم تسجيل نزاع/شكوى على الحصة |

### `PayoutFeeType` (على مستوى وسيلة التحويل `PayoutMethod`)
| Value | Name | المعنى |
|-------|------|--------|
| `0` | `Fixed` | رسوم ثابتة (مبلغ مقطوع) |
| `1` | `Percentage` | نسبة مئوية من المبلغ المطلوب سحبه |

### `WithdrawalRequestStatus` (على مستوى طلب السحب `WithdrawalRequest`)
| Value | Name | المعنى |
|-------|------|--------|
| `0` | `Pending` | تم إنشاء الطلب والمبلغ محجوز في `ReservedBalance` |
| `1` | `UnderReview` | الطلب قيد مراجعة المالية (خلال يومي عمل) |
| `2` | `Completed` | تم التحويل اليدوي وتسجيل رقم العملية والرسوم والصافي ووقت التنفيذ |
| `3` | `Rejected` | تم رفض الطلب ورجع المبلغ إلى `AvailableBalance` |
| `4` | `Failed` | فشل التحويل ورجع المبلغ إلى `AvailableBalance` |

---

## 2. تعديلات شاشة الطالب (Learner)

1. **تأكيد الحصة بعد انتهائها:**
   * في شاشة الحصص المكتملة (`Session.Status == Completed`) عندما تكون `ConfirmationStatus == Pending`، أظهر زر **"تأكيد الحصة" (Confirm Session)**.
   * أضف تنبيه واضح: *"في حال عدم التأكيد سيتم التأكيد تلقائيًا بعد 72 ساعة من انتهاء الحصة إذا كان الحضور ثابتًا ولا توجد شكوى."*
   * اعرض شارة (Badge) تعكس `ConfirmationStatus` (`Pending`, `ConfirmedByLearner`, `AutoConfirmed`, `UnderReview`, `Disputed`) وتاريخ التأكيد `ConfirmedAtUtc` إن وجد.
2. **الإبلاغ عن مشكلة:**
   * إتاحة زر فتح شكوى/مراجعة (Support Ticket) مرتبط بالحصة قبل مرور الـ 72 ساعة لإيقاف التأكيد التلقائي.

---

## 3. تعديلات شاشة المدرس (Instructor Wallet & Withdrawal)

1. **ملخص المحفظة (Wallet Summary):**
   * إضافة حقل جديد للعرض بجانب `AvailableBalance` و `PendingBalance`:
     * **`ReservedBalance`**: المبلغ المحجوز حاليًا لطلبات السحب المفتوحة (لا يمكن سحبه مرة أخرى).
2. **فورم طلب السحب (Withdrawal Request Form):**
   * **مفيش Minimum من النظام** — أي مبلغ أكبر من `0` وأقل من أو يساوي `AvailableBalance` مسموح به، ما لم تكن وسيلة التحويل نفسها عليها `MinAmount` أو `MaxAmount`.
   * المدرس يختار **وسيلة التحويل (`PayoutMethod`)** من القائمة النشطة (`IsActive == true`).
   * **قبل ما المدرس يضغط تأكيد**، اعرض له:
     * الحدود الخاصة بالوسيلة (`MinAmount`, `MaxAmount` إن وجدت).
     * نوع وقيمة الرسوم (`FeeType`, `FeeValue`) — **الرسوم على المدرس**.
     * **المبلغ الصافي المتوقع وصوله:** `NetAmount = RequestedAmount - FeeAmount`.
     * مدة الوصول المتوقعة (`EstimatedArrival`).
   * حقل نصي لإدخال بيانات الحساب (`AccountDetails`: رقم محفظة / InstaPay / IBAN).
   * حقل ملاحظات اختياري (`Note`).
3. **سجل طلبات السحب (Withdrawal History):**
   * اعرض جدول الطلبات بالأعمدة: `RequestedAmount`, `FeeAmount`, `NetAmount`, `PayoutMethod`, `Status`, `ReferenceNumber` (عند الاكتمال)، `FailureOrRejectionReason` (عند الرفض أو الفشل)، `ExecutedAtUtc`.

---

## 4. تعديلات شاشة المالية / الأدمن (Finance & Admin)

1. **إدارة وسائل التحويل (`PayoutMethods`):**
   * CRUD لإضافة/تفعيل/تعطيل وسائل التحويل اليدوية (مثل: Bank Transfer, InstaPay, Vodafone Cash) وتحديد `MinAmount`, `MaxAmount`, `FeeType`, `FeeValue`, `EstimatedArrival`.
2. **مراجعة طلبات السحب (`WithdrawalRequests`):**
   * عرض قائمة الطلبات مع فلترة حسب `Status` (افتراضيًا `Pending` و `UnderReview`).
   * لكل طلب أظهر: المدرس، وسيلة التحويل، `AccountDetails`, `RequestedAmount`, `FeeAmount`, `NetAmount`, `CreatedAt`.
   * الإجراءات المتاحة (المراجعة خلال يومي عمل والتحويل يدويًا):
     * **Mark Under Review:** تحويل الحالة إلى `UnderReview`.
     * **Mark Completed:** إدخال **رقم العملية (`ReferenceNumber`)** (إلزامي)، وإمكانية تعديل **الرسوم الفعلية (`FeeAmount`)** ليعاد حساب `NetAmount`، وتحديد وقت التنفيذ `ExecutedAtUtc`.
     * **Reject / Mark Failed:** إدخال **السبب (`FailureOrRejectionReason`)** (إلزامي) → النظام يعيد المبلغ تلقائيًا إلى `AvailableBalance` للمدرس.

---

## 5. حالة التنفيذ الحالية في الباك إند

* ✅ **مكتمل (Phase 1):** الـ Domain Entities والـ Enums والـ EF Core Configurations والـ Migration (`AddConfirmationPayoutMethodsAndWithdrawals`).
* ⏳ **المراحل التالية (قيد التجهيز):** Endpoints و Handlers الخاصة بتأكيد الطالب، وAuto-confirm بعد 72 ساعة، ومعاينة وإنشاء طلبات السحب، ومراجعة Finance.
