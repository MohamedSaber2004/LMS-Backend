# دليل التقييمات (Ratings) — الطالب ↔ المدرّس

**الجمهور المستهدف:** مطورو فرونت إند تطبيق الطالب ولوحة المدرّس.
**Base URL:** `https://lms-api.runasp.net/api/v1`
**التوثيق:** كل الطلبات محتاجة `Authorization: Bearer {token}` ما عدا اللي مكتوب عليه "بدون تسجيل".
**شكل الرد:** `{ success, statusCode, errors, message, data }` زي باقي الـ API.
**آخر تحديث:** 2026-11-29

---

## 1. الفكرة في سطرين

- التقييم نظامان منفصلان تماماً، ولكل اتجاه endpoint خاص به.
- الطالب يقيّم المدرّس → يتحفظ في `SessionReviews` → يؤثر على الرقم العام للمدرّس ويظهر علناً في صفحته.
- المدرّس يقيّم الطالب → يتحفظ في `LearnerReviews` → خاص، الطالب يراه في بروفايله فقط.
- لا يشترط أن يقيّم أحد الطرفين الآخر؛ كل اتجاه اختياري ومستقل.

---

## 2. إمتى الجلسة تبقى قابلة للتقييم (شرط مشترك)

1. الجلسة لازم تكون `status = 2` (Completed). التقييم يُرفض في أي حالة أخرى.
2. الإغلاق الفوري: المدرّس يضغط End داخل الفصل → `POST /live-classes/{sessionId}/end`.
3. أو المدرّس (المضيف) يغادر الفصل وهو لايف → `POST /live-classes/{sessionId}/leave` → نفس النتيجة فوراً (الجلسة تكتمل).
4. الإغلاق التلقائي: لو محدش ضغط End، مهمة دورية كل 10 دقايق تحوّل الجلسات اللي فات وقتها إلى Completed.
5. إذا المدرّس ما حضرش → `NoShow`، أو الجلسة أُلغيت → `Cancelled`: لا تقييم من أي طرف، نهائياً.
6. الجلسة بعد ما تكتمل تفضل Completed؛ مفيش أي تحويل آخر بعد كده.

> الفرونت لا يحتاج End ليقيّم؛ يكفي أن يرى `status = 2` من endpoints القراءة.

---

## 3. فلو الطالب (يقيّم المدرّس)

### 3.1 أمتى ومن فين يظهرله؟

أربع مصادر كلها بتقول نفس المعلومة:

| المصدر | الحقل |
|---|---|
| `GET /learner/home` | `attention.sessionsToRate` (أول 5 جلسات) + `attention.count` (الإجمالي) |
| `GET /sessions?tab=1` (تبويب Completed) | `isRated` على كل عنصر (true/false) |
| `GET /sessions/{id}` | `isRated` |
| `GET /learner/profile/instructors/{id}` | `mySessions[].canReview` و `isReviewed` |

- `attention.count` مجموع الطلبات المعلّقة (إعادة جدولة + جلسات محتاجة تقييم).
- `canReview` في بروفايل المدرّس يشترط: جلسة Completed + حجز Confirmed + لا يوجد تقييم سابق من نفس الطالب.
- اختر مصدراً واحداً للعرض؛ الأفضل `attention.sessionsToRate` في الهوم و`isRated` في قائمة الجلسات.

### 3.2 خطوة التقييم

- **Endpoint:** `POST /learner/sessions/{sessionId}/rate` (دور Learner فقط)
- **Body:**

```json
{
  "rating": 5,
  "comment": "شرح ممتاز ومواعيد دقيقة"
}
```

- `rating`: عدد صحيح 1–5 (إلزامي).
- `comment`: اختياري، حد أقصى 1000 حرف، والمسافات الزائدة تُقطع.
- الرد: `data` نصي = رسالة نجاح التقييم.

### 3.3 الشروط الفعلية (كما في الكود)

1. الجلسة لازم Completed.
2. لازم يكون للطالب حجز على الجلسة (أي صف حجز؛ الـ API نفسه لا يفلتر حالة الحجز — اعتمد على `canReview` الذي يشترط Confirmed).
3. تقييم واحد لكل **جلسة** على مستوى الجلسة كلها (قيد unique على `SessionId`).

### 3.4 سلوك الجلسات الجماعية — انتبه

- في الجلسة الجماعية، **أول طالب فقط** هو من يستطيع التقييم.
- باقي الطلاب سيحصلون على `400` برسالة "This session has already been reviewed.".
- قد يظهر لطالب آخر `canReview = true` ثم يفشل الـ POST — لأن الفحص في البروفايل خاص بالطالب، والقيود في الـ API على مستوى الجلسة.
- تعامل الفرونت مع هذا الخطأ كـ "تم تقييم الجلسة من زميل" وأخفِ الزر بعدها.

### 3.5 ماذا يحدث بعد تقييم الطالب؟

- `ratingAverage` و `totalReviews` للمدرّس يتحدثان فوراً — وهما الرقمان الظاهران في كروت المدرّسين وترتيبهم في صفحات الاكتشاف.
- `completedSessionsCount` للمدرّس يزيد بمقدار 1 (سلوك قائم).
- التقييم يظهر علناً (بدون تسجيل) في `GET /learner/teachers/{id}/reviews` — أول اسم الطالب + كود دولته + التقييم والتعليق.
- الطالب يرى تقييماته في `GET /learner/profile/reviews` (مع فلتر اختياري `instructorId`).
- لا يوجد تعديل أو حذف للتقييم؛ إعادة المحاولة ترجع "Already reviewed".

---

## 4. فلو المدرّس (يقيّم الطالب)

### 4.1 أمتى؟

- بعد ما الجلسة تكتمل (End من الفصل أو الإغلاق التلقائي) — نفس شرط القسم 2.
- التقييم اختياري وليس مطلوباً لإغلاق الجلسة.

### 4.2 من فين يجيب الطلاب؟

1. `GET /sessions?tab=1` بيرجع للمدرّس جلساته المكتملة، وكل جلسة فيها `students[]` (الحاضرون مع حالة الحضور).
2. أو `GET /sessions/{id}/participants` (دور Instructor فقط) لقائمة الحضور والغياب بالتفصيل.

### 4.3 خطوة التقييم

- **Endpoint:** `POST /teacher/sessions/{sessionId}/rate` (دور Instructor فقط)
- **Body:**

```json
{
  "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "rating": 4,
  "comment": "التزام ممتاز"
}
```

- `learnerId`: إلزامي في الجلسة الجماعية؛ في الفردية (OneToOne) اختياري — لو مش مبعوت يقيّم الطالب الوحيد.
- `rating`: عدد صحيح 1–5 (إلزامي).
- `comment`: اختياري، حد أقصى 1000 حرف.
- الرد: `data` نصي = رسالة نجاح.

### 4.4 الشروط الفعلية

1. الجلسة موجودة و`instructorId` بتاعها = المدرّس الحالي.
2. الجلسة Completed.
3. الطالب المراد تقييمه لازم يكون حاجز **Confirmed** في الجلسة.
4. مرة واحدة لكل (جلسة، طالب) — قيد unique على `SessionId + LearnerId`؛ التكرار = "This learner has already been rated for this session.".

### 4.5 ماذا يحدث بعد تقييم المدرّس؟

- يتحفظ في `LearnerReviews` — لا يظهر علناً ولا يؤثر على ترتيب المدرّس أو أرقامه.
- الطالب يرى التقييم الذي حصل عليه في:
  - `GET /learner/profile/instructors/{id}` → `ratingsFromInstructor` (القائمة).
  - نفس الـ endpoint → `stats.ratingsFromInstructorCount` و `averageRatingFromInstructor`.
  - `GET /learner/profile/instructors` → الحقول نفسها في ملخص كل مدرّس.
- لا يوجد endpoint للمدرّس يعرض كل التقييمات التي أداها، ولا حقل يوضح "قيّمت هذا الطالب أم لا".

### 4.6 التكيّف مع غياب مؤشر "تم التقييم" (تريك)

- الفرونت المدرّس لا يملك علماً مسبقاً بحالة التقييم لكل طالب.
- اعتمد على `400` برسالة "This learner has already been rated for this session." كإجابة "تم".
- الأفضل أن يضع الفرونت حالة محلية بعد أول تقييم ناجح ويخفي الزر.

---

## 5. جدول سريع للـ Endpoints

| الطريقة | المسار | الدور | الغرض |
|---|---|---|---|
| POST | `/learner/sessions/{id}/rate` | Learner | تقييم الطالب للمدرّس |
| POST | `/teacher/sessions/{id}/rate` | Instructor | تقييم المدرّس للطالب |
| GET | `/learner/home` | Learner | `attention.sessionsToRate` (أول 5) |
| GET | `/sessions?tab=1` | Learner / Instructor | جلسات Completed؛ `isRated` للطالب و`students[]` للمدرّس |
| GET | `/sessions/{id}` | Learner / Instructor | تفاصيل جلسة؛ `isRated` للطالب |
| GET | `/sessions/{id}/participants` | Instructor | قائمة الحضور للاختيار بينهم |
| GET | `/learner/profile/instructors/{id}` | Learner | `canReview` / `isReviewed` / `ratingsFromInstructor` |
| GET | `/learner/profile/reviews` | Learner | تقييمات الطالب التي كتبها |
| GET | `/learner/teachers/{id}/reviews` | بدون تسجيل | تقييمات المدرّس العلنية |

---

## 6. الأخطاء المتكررة

| HTTP | الرسالة (كما تأتي من السيرفر) | المعنى |
|---|---|---|
| 400 | Rating must be between 1 and 5 stars. | قيمة التقييم خارج 1–5 |
| 400 | Comment cannot exceed 1000 characters. | التعليق طويل |
| 400 | Cannot review a session that is not yet completed. | جلسة الطالب ليست Completed |
| 400 | This session has already been reviewed. | يوجد تقييم على الجلسة (جماعية: طالب آخر) |
| 400 | Cannot rate a learner for a session that is not yet completed. | جلسة المدرّس ليست Completed |
| 400 | Learner identifier is required to rate a learner in a group session. | نسي إرسال `learnerId` في الجماعية |
| 400 | The selected learner did not attend this session. | الطالب ليس من حجوزات Confirmed |
| 400 | This learner has already been rated for this session. | تقييم مكرر لنفس الطالب |
| 401 / 403 | Unauthorized / Forbidden | توكن خاطئ، أو الدور ليس Learner/Instructor، أو الجلسة ليست للمستخدم |
| 404 | Session was not found. | معرّف جلسة غير موجود |

---

## 7. ملاحظات للفرونت

1. شرط عرض زر تقييم المدرّس: `status = 2` و `isRated = false` (أو `canReview = true`).
2. بعد نجاح تقييم الطالب: حدّث `isRated` محلياً، واحذف الجلسة من `attention.sessionsToRate`، وقلل `attention.count`.
3. `isRated` يكون `null` في استجابات المدرّس — لا تعرض واجهة تقييم الطالب له.
4. في الجماعية قد يفشل POST رغم `canReview = true` (طالب آخر سبق) — استخدم رسالة "تم تقييم الجلسة بالفعل".
5. لا يوجد أي endpoint لتعديل أو حذف تقييم؛ اعتبر النجاح نهائياً.
6. التواريخ في الردود تتبع العقد العام: تُخزن UTC وتُعرض بتوقيت المتصل مع هيدر `timezoneid`.
7. جدول `LearnerReviews` يأتي من migration باسم `AddLearnerReviews` (18-11-2026) — لو بيئة ناقصة طبّق `dotnet ef database update`.

---

## 8. مراجع الكود

- تقييم الطالب: `LMS.Application/Features/Sessions/Commands/RateSession/RateSessionCommand.cs`
- تقييم المدرّس: `LMS.Application/Features/Sessions/Commands/RateLearner/RateLearnerCommand.cs`
- إغلاق الجلسة فوراً: `LMS.Application/Features/LiveClasses/Commands/EndLiveClass/EndLiveClassCommandHandler.cs` و `LeaveLiveClassCommandHandler.cs`
- الإغلاق التلقائي: `LMS.Infrastructure/Services/Scheduling/SessionLifecycleService.cs`
- جلسات التقييم في الهوم: `LMS.Application/Features/Home/Queries/GetLearnerHome/GetLearnerHomeQueryHandler.cs`
- الشروط والقوائم في البروفايل: `LMS.Application/Features/LearnerProfile/Queries/GetMyInstructorDetails/GetMyInstructorDetailsQuery.cs`
- الكيانات: `LMS.Domain/Entities/SessionReview.cs` و `LearnerReview.cs`
