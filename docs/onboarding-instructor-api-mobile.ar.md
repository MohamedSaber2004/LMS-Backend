# أسئلة الإعداد (Onboarding) للمدربين — دليل تطبيق الموبايل

**لمن:** مطورو تطبيق المدرب (Mobile) — وللاطلاع: مطورو تطبيق الطالب.
**Base URL:** `https://lms-api.runasp.net/api/v1`
**آخر تحديث:** 2026-11-29

---

## 1. ما الذي تغيّر باختصار

1. تسجيل الدخول وتحديث التوكن والملف الشخصي وحالة الطلب: كلها تحمل الآن ثلاثة حقول جديدة.
2. المدرب المعتمد لا يُفتح له الداشبورد قبل إكمال أسئلة الإعداد الخاصة به.
3. أضيفت أربع نقاط نهاية جديدة للتطبيق تحت `/teacher/onboarding`.
4. تطبيق الطالب: لا تغيير في السلوك، فقط عناصر الأسئلة تحمل الآن حقل `audience = 0`.

---

## 2. الأرقام الثابتة (Enums)

**الجمهور `audience`:**

- `0` = Learner (طالب)
- `1` = Instructor (مدرب)

**نوع السؤال `type`:**

- `0` = SingleSelect
- `1` = MultiSelect
- `2` = Slider

**حالة طلب المدرب `applicationStatus`:**

- `0` = Pending
- `1` = Approved
- `2` = Rejected

---

## 3. التغييرات في نقاط النهاية الموجودة

### 3.1 تسجيل الدخول

**Endpoint:** `POST /authentication/login`

الحقول الجديدة في الاستجابة:

```json
{
  "requiresOnboarding": true,
  "onboardingCompleted": false,
  "onboardingPendingQuestions": 3
}
```

مع تغيير في `canAccessDashboard`:

1. المدرب المعتمد وعنده أسئلة غير مجاب عنها → `false`.
2. بعد الإجابة على كل الأسئلة → `true`.
3. المدرب المعلق أو المرفوض → يبقى `false`.
4. الطالب والأدمن → `requiresOnboarding = false` و `onboardingCompleted = true` و `onboardingPendingQuestions = 0`.

### 3.2 تحديث التوكن

**Endpoint:** `POST /authentication/refresh-token`

نفس الحقول الثلاثة بنفس القيم.

**تنبيه:** لازم تحدّث الحقول من هذه الاستجابة أيضًا، وإلا استطاع المدرب تجاوز شاشة الإعداد بعملية refresh واحدة.

### 3.3 الملف الشخصي

**Endpoint:** `GET /authentication/profile`

نفس الحقول الثلاثة مضافة للاستجابة الحالية.

### 3.4 حالة طلب المدرب

**Endpoint:** `GET /instructor-applications/my-status`

أصبح `canAccessDashboard` يأتي محسوبًا من السيرفر، وأضيفت الحقول الثلاثة.

```json
{
  "applicationId": "...",
  "status": 1,
  "hourlyRate": 25,
  "isActive": true,
  "emailConfirmed": true,
  "submittedAt": "2026-11-20T12:00:00",
  "reviewedAt": "2026-11-22T09:00:00",
  "reviewNotes": null,
  "certificatesCount": 2,
  "hasIntroVideo": true,
  "isEmailVerified": true,
  "isApproved": true,
  "canAccessDashboard": false,
  "requiresOnboarding": true,
  "onboardingCompleted": false,
  "onboardingPendingQuestions": 3
}
```

---

## 4. التدفق الجديد بعد تسجيل الدخول

### 4.1 قرار الشاشة الأولى

```
if (canAccessDashboard === true)                             -> الداشبورد
else if (!isEmailVerified)                                   -> شاشة تأكيد البريد
else if (applicationStatus === 1 && requiresOnboarding)      -> شاشة أسئلة الإعداد
else if (applicationStatus === 2)                            -> شاشة "مرفوض" مع إعادة التقديم
else                                                         -> شاشة "قيد المراجعة"
```

**ترتيب الفحوص مهم:** البريد المؤكد قبل الإعداد، لأن `canAccessDashboard` لا يصبح `true` بدونهما معًا.

**قاعدة ثابتة:** لا تعرض شاشة الإعداد إلا بعد `applicationStatus = 1`. المعلق والمرفوض لا يُسألان.

### 4.2 داخل شاشة الإعداد

1. استدعِ `GET /teacher/onboarding` لجلب الأسئلة.
2. اعرض الأسئلة بترتيب `order`.
3. أرسل الإجابات عبر `POST /teacher/onboarding/answers`.
4. بعد نجاح الإرسال استدعِ `GET /teacher/onboarding/status`.
5. لو `onboardingCompleted = true` وكان البريد مؤكدًا انتقل للداشبورد مباشرة.
6. لا تعتمد على إعادة تسجيل الدخول لإظهار النتيجة.

---

## 5. نقاط النهاية الجديدة

الصلاحية المطلوبة: توكن مدرب **معتمد**. المدرب المعلق يرجع `403`.

### 5.1 جلب الأسئلة

**Endpoint:** `GET /teacher/onboarding`

يرجع الأسئلة النشطة للجمهور `1` فقط، والخيارات النشطة فقط. الحقل `data` مصفوفة، وكل عنصر بهذا الشكل:

```json
{
  "id": "11111111-1111-1111-1111-111111111111",
  "key": "teaching_experience",
  "title": "How many years have you been teaching?",
  "type": 0,
  "audience": 1,
  "order": 1,
  "minValue": null,
  "maxValue": null,
  "step": null,
  "isActive": true,
  "options": [
    {
      "id": "22222222-2222-2222-2222-222222222222",
      "label": "Less than 1 year",
      "value": "lt_1",
      "order": 1,
      "isActive": true
    }
  ]
}
```

**تنبيه:** `isActive` في السؤال دائمًا `true` هنا لأن السيرفر يفلتر الأسئلة النشطة فقط. العنصر موجود للتوافق مع شكل لوحة الإدارة.

**تنبيه:** ملف `step` إرشاد لواجهة السلايدر. السيرفر يتحقق من المدى فقط، ولا يرفض قيمة لا تنتمي لمضاعفات `step`.

### 5.2 إرسال الإجابات

**Endpoint:** `POST /teacher/onboarding/answers`

```json
{
  "answers": [
    {
      "questionId": "11111111-1111-1111-1111-111111111111",
      "optionIds": ["22222222-2222-2222-2222-222222222222"]
    },
    {
      "questionId": "33333333-3333-3333-3333-333333333333",
      "numericValue": 5
    }
  ]
}
```

**القواعد:**

1. حد أقصى 50 إجابة في الطلب الواحد.
2. لا يجوز تكرار نفس `questionId` مرتين.
3. SingleSelect: عنصر واحد بالضبط في `optionIds`.
4. MultiSelect: عنصر واحد أو أكثر.
5. Slider: `numericValue` فقط، وداخل `minValue` و `maxValue`.
6. الخيارات المرسلة لازم تكون نشطة وتابعة لنفس السؤال.
7. إعادة الإرسال تستبدل إجابات الأسئلة المرسلة فقط، والأسئلة غير المرسلة تبقى كما هي.
8. لا ترسل `audience` في الـ body. لو أرسلته السيرفر يتجاهله ويثبته على المدرب.

**الاستجابة:** رسالة نصية فقط، وبدون عدد الأسئلة المتبقية. استدعِ status بعدها.

### 5.3 إجاباتي

**Endpoint:** `GET /teacher/onboarding/my-answers`

الحقل `data` مصفوفة مجموعات، وكل مجموعة بهذا الشكل:

```json
{
  "questionId": "11111111-1111-1111-1111-111111111111",
  "key": "teaching_experience",
  "title": "How many years have you been teaching?",
  "answers": [
    {
      "id": "cccccccc-cccc-cccc-cccc-cccccccccccc",
      "optionId": "22222222-2222-2222-2222-222222222222",
      "optionLabel": "Less than 1 year",
      "optionValue": "lt_1",
      "numericValue": null
    }
  ]
}
```

**تنبيه:** للسؤال الواحد قد يأتي أكثر من عنصر في `answers` لو كان MultiSelect. للسؤال السلايدر يأتي عنصر واحد بدون `optionId` ومع `numericValue`.

### 5.4 حالة الإعداد

**Endpoint:** `GET /teacher/onboarding/status`

```json
{
  "onboardingRequired": true,
  "onboardingCompleted": false,
  "totalQuestions": 4,
  "answeredQuestions": 1,
  "pendingQuestionIds": ["33333333-3333-3333-3333-333333333333"]
}
```

**دلالات:**

1. `totalQuestions` عدد أسئلة المدرب النشطة حاليًا.
2. `answeredQuestions` عدد الأسئلة التي أجاب عنها المدرب.
3. `pendingQuestionIds` الأسئلة الباقية، استخدمها لتلوين أو تمييز الأسئلة.
4. لو لا توجد أسئلة نشطة: `totalQuestions = 0` و `onboardingCompleted = true` و `pendingQuestionIds = []`.
5. ترتيب `pendingQuestionIds` غير مضمون. رتّبها بنفسك من خلال `order` في قائمة الأسئلة.

---

## 6. مصفوفة حالات الحساب

1. **طالب:** لا شاشة إعداد. الحقول الثلاثة قيمها الافتراضية دائمًا.
2. **مدرب معلق:** `applicationStatus = 0`، `requiresOnboarding = false`، `canAccessDashboard = false`، شاشة قيد المراجعة.
3. **مدرب مرفوض:** `applicationStatus = 2`، نفس السلوك مع شاشة الرفض وإعادة التقديم.
4. **مدرب معتمد وبريد غير مؤكد:** `applicationStatus = 1`، شاشة تأكيد البريد.
5. **مدرب معتمد وعنده أسئلة غير مجاب عنها:** `requiresOnboarding = true`، شاشة الإعداد.
6. **مدرب معتمد وأكمل كل الأسئلة:** `canAccessDashboard = true`، الداشبورد.
7. **مدرب معتمد ولا توجد أسئلة مدرب نشطة:** لا بوابة إعداد، الداشبورد مباشرة.

---

## 7. أخطاء متوقعة وكيف تتعامل معها

1. `401`: توكن منتهٍ أو غير صالح. اعمل refresh ثم أعد المحاولة.
2. `403` برسالة "You do not have permission to access this resource.": المستخدم ليس مدربًا.
3. `403` برسالة "Your instructor application has been submitted..." : المدرب غير معتمد. لا تعرض شاشة الإعداد.
4. `400` وبداخل `errors` مفتاح `QuestionId` ورسالة "Onboarding question was not found." : أرسلت سؤالًا لا يخص المدربين أو غير موجود. أعد جلب الأسئلة.
5. `400` برسالة "This question accepts exactly one option." : أرسلت أكثر من خيار لسؤال SingleSelect.
6. `400` برسالة "The value must be between {0} and {1}." : قيمة السلايدر خارج المدى.
7. `404` في `my-status`: لا يوجد سجل مدرب لهذا المستخدم.
8. `200` مع مصفوفة فارغة في الأسئلة: لا توجد أسئلة مدرب نشطة. اعتبرها مكتملة ولا تعرض الشاشة.

---

## 8. تنبيهات حرجة

1. `canAccessDashboard` بوابة واجهة فقط. التوكن يظل صالحًا لنقاط `/teacher/*` أثناء انتظار الإعداد.
2. لا تعتمد على القيمة المخزنة من تسجيل الدخول بعد إرسال الإجابات. حدّثها من status أو من login أو refresh التالي.
3. إضافة سؤال مدرب جديد نشط تعيد فتح الإعداد عند أول login أو refresh لكل المدربين.
4. تعطيل سؤال أو حذفه يقلل العدد المطلوب، وقد يصبح المدرب مكتملًا تلقائيًا.
5. التواريخ تُعاد بتوقيت المستخدم المحلي بدون لاحقة Z. لا تُضف Z عند العرض.
6. لا تخزّن `pendingQuestionIds` كمرجع دائم. أعد استدعاء status بعد أي تغيير.
7. شاشة الإعداد ليست اختيارية للمدرب المعتمد. إخفاؤها يتركه على شاشة ميتة.
8. تطبيق الطالب: نقطة `GET /onboarding/questions` ترجع له أسئلة الطالب فقط، وأي محاولة لإرسال سؤال مدرب تُرفض برسالة "Onboarding question was not found."

---

## 9. أمثلة سريعة

**جلب الأسئلة:**

```bash
curl -X GET "https://lms-api.runasp.net/api/v1/teacher/onboarding" \
  -H "Authorization: Bearer <instructor-token>"
```

**إرسال إجابات:**

```bash
curl -X POST "https://lms-api.runasp.net/api/v1/teacher/onboarding/answers" \
  -H "Authorization: Bearer <instructor-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "answers": [
      {
        "questionId": "11111111-1111-1111-1111-111111111111",
        "optionIds": ["22222222-2222-2222-2222-222222222222"]
      }
    ]
  }'
```

**حالة الإعداد:**

```bash
curl -X GET "https://lms-api.runasp.net/api/v1/teacher/onboarding/status" \
  -H "Authorization: Bearer <instructor-token>"
```

---

## 10. فهرس نقاط النهاية

**معدلة:**

1. `POST /authentication/login` — ثلاثة حقول جديدة، وتغيير معنى `canAccessDashboard` للمدرب.
2. `POST /authentication/refresh-token` — نفس الحقول.
3. `GET /authentication/profile` — نفس الحقول.
4. `GET /instructor-applications/my-status` — نفس الحقول، و `canAccessDashboard` أصبح من السيرفر.
5. `GET /onboarding/questions` — للطالب، عناصر الأسئلة تحمل `audience`.
6. `POST /onboarding/answers` — للطالب، يرفض أسئلة المدربين.
7. `GET /onboarding/my-answers` — للطالب، يفلتر على أسئلة الطالب.

**جديدة:**

1. `GET /teacher/onboarding` — أسئلة المدرب النشطة.
2. `POST /teacher/onboarding/answers` — حفظ أو استبدال الإجابات.
3. `GET /teacher/onboarding/my-answers` — إجابات المدرب المحفوظة.
4. `GET /teacher/onboarding/status` — حالة الإكمال والأسئلة المتبقية.