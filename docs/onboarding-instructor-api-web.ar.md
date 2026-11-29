# أسئلة الإعداد (Onboarding) للمدربين — دليل الويب

**لمن:** مطورو لوحة الإدارة، ومطورو داشبورد المدرب على الويب.
**Base URL:** `https://lms-api.runasp.net/api/v1`
**آخر تحديث:** 2026-11-29

---

## 1. ما الذي تغيّر باختصار

1. أسئلة الإعداد أصبحت مجموعتين منفصلتين بنفس الجداول: مجموعة للطالب ومجموعة للمدرب، ويحددها حقل جديد اسمه `audience`.
2. المدرب المعتمد لا يُفتح له الداشبورد قبل الإجابة على كل أسئلة المدرب النشطة.
3. أضيفت أربع نقاط نهاية للمدرب تحت `/teacher/onboarding`.
4. أضيفت نقطة نهاية جديدة في لوحة الإدارة لإجابات المدربين.
5. أربع استجابات موجودة أضيفت لها ثلاثة حقول جديدة: تسجيل الدخول، تحديث التوكن، الملف الشخصي، وحالة طلب المدرب.
6. سلوك الطالب لم يتغير وظيفيًا، لكن عناصر الأسئلة في استجاباته تحمل الآن `audience = 0`.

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

**فلتر حالة الإعداد في لوحة الإدارة `status`:**

- `0` = All
- `1` = Completed
- `2` = Pending

---

## 3. تغييرات نقاط النهاية الموجودة

### 3.1 تسجيل الدخول

**Endpoint:** `POST /authentication/login`

ثلاثة حقول جديدة في الاستجابة:

```json
{
  "requiresOnboarding": true,
  "onboardingCompleted": false,
  "onboardingPendingQuestions": 3
}
```

تغيير مهم في حساب `canAccessDashboard`:

1. المدرب المعتمد عنده أسئلة مدرب نشطة غير مجاب عنها → `canAccessDashboard = false`.
2. بعد الإجابة على كل الأسئلة النشطة → `canAccessDashboard = true`.
3. المدرب المعلق أو المرفوض → يبقى `false` كما كان.
4. حساب الطالب أو الأدمن → الحقول الثلاثة ثابتة: `requiresOnboarding = false` و `onboardingCompleted = true` و `onboardingPendingQuestions = 0`.

### 3.2 تحديث التوكن

**Endpoint:** `POST /authentication/refresh-token`

نفس الحقول الثلاثة بنفس القيم والحساب.

**تنبيه:** هذا ليس اختياريًا. لو تجاهل الفرونت الحقول هنا، يكفي refresh واحد لتجاوز شاشة الإعداد.

### 3.3 الملف الشخصي

**Endpoint:** `GET /authentication/profile`

نفس الحقول الثلاثة مضافة إلى استجابة الملف الحالية.

### 3.4 حالة طلب المدرب

**Endpoint:** `GET /instructor-applications/my-status`

أصبح `canAccessDashboard` خاصية تُحسب من السيرفر بدل الحساب المحلي، وأضيفت الحقول الثلاثة.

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

### 3.5 منطق التوجيه بعد الدخول

```
if (canAccessDashboard === true)                             -> الداشبورد
else if (!isEmailVerified)                                   -> شاشة تأكيد البريد
else if (applicationStatus === 1 && requiresOnboarding)      -> شاشة أسئلة الإعداد
else if (applicationStatus === 2)                            -> شاشة "الطلب مرفوض" مع إعادة التقديم
else                                                         -> شاشة "الطلب قيد المراجعة"
```

**ترتيب الفحوص مهم:** البريد المؤكد قبل الإعداد، لأن `canAccessDashboard` لا يصبح `true` بدونهما معًا.

**نقطة مهمة:** لا تعرض شاشة الإعداد إلا بعد `applicationStatus = 1`. المدرب المعلق أو المرفوض لا يُسأل أسئلة الإعداد.

### 3.6 أسئلة الطالب وإجاباته

هذه النقاط للطالب فقط ولم يتغير سلوكها:

- `GET /onboarding/questions` — يرجع أسئلة `audience = 0` النشطة فقط، وكل عنصر يحمل الآن حقل `audience`.
- `POST /onboarding/answers` — السيرفر يثبت الجمهور على الطالب، وأي `questionId` يخص المدربين يُرفض برسالة "Onboarding question was not found."
- `GET /onboarding/my-answers` — يرجع إجابات الطالب على أسئلة الطالب فقط.

---

## 4. إدارة الأسئلة في لوحة الإدارة

**الصلاحيات:** `OnboardingRead` = 501، `OnboardingAdd` = 502، `OnboardingUpdate` = 503، `OnboardingDelete` = 504.

### 4.1 عرض الأسئلة

**Endpoint:** `GET /onboarding/admin/questions`

**Query parameter جديد:**

- `audience` (اختياري): `0` أو `1`. بدون إرساله يرجع كل الأسئلة.

**تغيير في العنصر:** كل سؤال في الاستجابة يحمل الآن `audience`. الاستجابة مصفوفة، وكل عنصر بهذا الشكل:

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

### 4.2 إنشاء سؤال

**Endpoint:** `POST /onboarding/admin/questions`

أضف `audience` في الـ body:

```json
{
  "key": "teaching_experience",
  "title": "How many years have you been teaching?",
  "type": 0,
  "audience": 1,
  "order": 1,
  "options": [
    { "label": "Less than 1 year", "value": "lt_1", "order": 1 },
    { "label": "More than 5 years", "value": "gt_5", "order": 2 }
  ]
}
```

**قواعد التحقق الأهم:**

1. الحقل `key` مطلوب، حروف إنجليزية صغيرة وأرقام وشرطة سفلية فقط، وبحد أقصى 50 حرفًا.
2. الحقل `key` فريد على مستوى الجدول كله، وليس داخل الجمهور الواحد.
3. `title` بحد أقصى 200 حرف.
4. السؤال النوع `select` يحتاج خيارًا واحدًا على الأقل.
5. السؤال النوع `slider` يحتاج `minValue` و `maxValue` و `step`، وممنوع أن يحمل خيارات.
6. قيم الخيارات `value` فريدة داخل نفس السؤال، وطولها بحد أقصى 100 حرف.

### 4.3 تعديل سؤال

**Endpoint:** `PUT /onboarding/admin/questions/{id}`

الحقول التي يقبلها التعديل: `title` و `order` و `isActive` و `audience` و `minValue` و `maxValue` و `step`.

```json
{
  "title": "How many years have you been teaching?",
  "order": 2,
  "isActive": true,
  "audience": 1,
  "minValue": null,
  "maxValue": null,
  "step": null
}
```

**تنبيه:** `audience` هنا اختياري. عدم إرساله يُبقي الجمهور كما هو، وإرساله يغيّره.

**تنبيه:** لا يمكن تغيير `key` ولا `type` بعد الإنشاء.

### 4.4 الخيارات

نقاط إضافة وتعديل وحذف الخيارات لم تتغير:

- `POST /onboarding/admin/questions/{id}/options`
- `PUT /onboarding/admin/options/{id}`
- `DELETE /onboarding/admin/options/{id}`

---

## 5. صفحة إجابات المدربين (جديدة)

**Endpoint:** `GET /onboarding/admin/instructor-answers`
**الصلاحية:** `OnboardingRead` (501)

**الغرض:** قائمة بكل المدربين المعتمدين مع نسبة إكمال الإعداد وإجاباتهم.

### 5.1 فلاتر الصفحة

- `search` (اختياري): بحث في الاسم أو البريد.
- `status` (اختياري): `0` الكل، `1` مكتمل، `2` غير مكتمل.
- `questionId` (اختياري): فقط من أجاب على سؤال معين.
- `optionId` (اختياري): فقط من اختار خيارًا معينًا.
- `instructorId` (اختياري): مدرب محدد.
- `userId` (اختياري): مستخدم محدد.
- `pageNumber` (افتراضي 1).
- `pageSize` (افتراضي 20، وأقصى 50).

### 5.2 شكل الاستجابة

```json
{
  "items": [
    {
      "userId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
      "instructorId": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
      "fullName": "Ahmed Mohamed",
      "email": "ahmed@example.com",
      "phoneNumber": "+201000000000",
      "onboardingCompleted": false,
      "totalQuestions": 4,
      "answeredQuestions": 2,
      "lastSubmittedAt": "2026-11-29T10:30:00",
      "answerGroups": [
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
      ]
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 1,
  "totalCount": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

### 5.3 دلالات مهمة

1. القائمة تشمل المدربين المعتمدين فقط. المعلق والمرفوض لا يظهران.
2. `totalQuestions` هو عدد أسئلة المدرب النشطة حاليًا.
3. `answeredQuestions` يحسب الأسئلة النشطة فقط التي أجاب عنها المدرب.
4. `onboardingCompleted` يساوي `answeredQuestions >= totalQuestions`.
5. لو لا توجد أسئلة مدرب نشطة، الكل يظهر مكتملًا وفلتر `status = 2` يرجع قائمة فارغة.
6. حقل `lastSubmittedAt` بتوقيت المستخدم المحلي بدون لاحقة Z.
7. الحقل `answerGroups` قد يحتوي إجابات لأسئلة معطلة لاحقًا، لكنها لا تدخل في حساب الإكمال.

---

## 6. نقاط نهاية داشبورد المدرب (جديدة)

كل هذه النقاط تحتاج توكن مدرب **معتمد**. المدرب المعلق يرجع `403`.

### 6.1 جلب الأسئلة

**Endpoint:** `GET /teacher/onboarding`

يرجع أسئلة `audience = 1` النشطة فقط، بنفس شكل عنصر السؤال في القسم 4.1. الحقل `data` مصفوفة، وقد تكون فارغة.

### 6.2 إرسال الإجابات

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
5. Slider: `numericValue` فقط وداخل المدى.
6. إعادة الإرسال تستبدل إجابات الأسئلة المرسلة فقط، ولا تمس الأسئلة غير المرسلة.
7. أي `questionId` يخص الطلاب يرفض برسالة "Onboarding question was not found."

**الاستجابة:** رسالة نجاح نصية. الحالة لا تتغير إلا بعد استدعاء status أو تسجيل دخول جديد.

### 6.3 إجاباتي

**Endpoint:** `GET /teacher/onboarding/my-answers`

يرجع إجابات المدرب على أسئلة المدرب فقط، بنفس شكل `answerGroups` في القسم 5.2.

### 6.4 حالة الإعداد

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

**الاستخدام:** هذا هو المصدر الفوري للقرار بعد إرسال الإجابات. استدعيه بعد الحفظ مباشرة بدل إعادة تسجيل الدخول.

---

## 7. أخطاء متوقعة

1. `403` برسالة "You do not have permission to access this resource." لو الدور ليس مدربًا.
2. `403` برسالة "Your instructor application has been submitted..." لو المدرب غير معتمد.
3. `400` وبداخل `errors` المفتاح `QuestionId` ورسالة "Onboarding question was not found." عند خلط أسئلة الجمهورين.
4. `400` برسالة "The onboarding audience is invalid." عند إرسال `audience` غير صالح في نقاط الإدارة.
5. `200` مع `items: []` لو لا توجد أسئلة أو لا توجد نتائج مطابقة، وليست خطأ.

---

## 8. تنبيهات حرجة

1. `canAccessDashboard` بوابة واجهة فقط. توكن المدرب يظل قادرًا على نداء نقاط `/teacher/*` أثناء انتظار الإعداد. الإخفاء في الواجهة هو المطلوب حاليًا.
2. إضافة سؤال مدرب جديد نشط تعيد فتح الإعداد لكل المدربين عند أول login أو refresh. أبلغ الإدارة بهذا السلوك.
3. تعطيل سؤال أو حذفه يقلل عدد الأسئلة المطلوبة، وقد يصبح مدرب غير مكتمل مكتملًا تلقائيًا.
4. تغيير `audience` لسؤال قائم لا ينقل إجاباته. الإجابات القديمة تختفي من جمهورها القديم ولا تُحسب في الجديد.
5. الحقل `key` فريد عالميًا. لو أردت نفس الصياغة للطالب والمدرب، أنشئ سؤالين بمفتاحين مختلفين مثل `goal_learner` و `goal_instructor`.
6. لا تبنِ الحساب محليًا في الفرونت. اعتمد على الحقول القادمة من السيرفر، فهي تتغير بعد إرسال الإجابات.
7. التواريخ تُعاد بتوقيت المستخدم المحلي بدون لاحقة Z. لا تُضف Z عند العرض.
8. قائمة إجابات المدربين في الإدارة لا تعرض الطلاب إطلاقًا، وصفحة الطلاب القديمة لا تعرض المدربين بعد الآن.

---

## 9. أمثلة سريعة

**جلب أسئلة المدربين في لوحة الإدارة:**

```bash
curl -X GET "https://lms-api.runasp.net/api/v1/onboarding/admin/questions?audience=1" \
  -H "Authorization: Bearer <admin-token>"
```

**إنشاء سؤال للمدربين:**

```bash
curl -X POST "https://lms-api.runasp.net/api/v1/onboarding/admin/questions" \
  -H "Authorization: Bearer <admin-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "key": "teaching_experience",
    "title": "How many years have you been teaching?",
    "type": 0,
    "audience": 1,
    "order": 1,
    "options": [
      { "label": "Less than 1 year", "value": "lt_1", "order": 1 },
      { "label": "More than 5 years", "value": "gt_5", "order": 2 }
    ]
  }'
```

**قائمة المدربين غير المكتملين:**

```bash
curl -X GET "https://lms-api.runasp.net/api/v1/onboarding/admin/instructor-answers?status=2&pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer <admin-token>"
```

**حالة إعداد المدرب الحالي:**

```bash
curl -X GET "https://lms-api.runasp.net/api/v1/teacher/onboarding/status" \
  -H "Authorization: Bearer <instructor-token>"
```