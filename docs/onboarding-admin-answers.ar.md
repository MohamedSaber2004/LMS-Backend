# دليل إجابات استبيان الطلاب للأدمن (Admin Learner Onboarding Answers API)

**الجمهور المستهدف:** مطورو فرونت إند لوحة تحكم الإدارة (Admin Dashboard / Management Portal).  
**النطاق:** استعراض إجابات أسئلة الـ Onboarding التي أجاب عليها الطلاب (المتعلمون) عند تسجيلهم بالمنصة.  
**الصلاحيات المطلوبة:** `Admin` أو `SubAdmin` مع تصريح `OnboardingRead` (501).  
**Base URL:** `https://lms-api.runasp.net/api/v1/onboarding`

---

## 1. نظرة عامة

يقوم الطلاب (Learners) بالإجابة على استبيان الـ Onboarding (أهداف التعلم، المستوى، الميزانية، إلخ) عبر `POST /onboarding/answers`.  
تم توفير واجهات برمجية خاصة بلوحة تحكم الإدارة لتمكين الأدمن من:
1. **استعراض قائمة إجابات جميع الطلاب مع التصفح والبحث (Paginated Overview):** عرض كل طالب أجاب، مع تاريخ الإجابة، عدد الأسئلة المجاب عنها، وتفاصيل الإجابات.
2. **استعراض إجابات طالب معين بواسطة كود الطالب (Learner ID):** جلب ملف إجابات الـ Onboarding الكامل للطالب.
3. **استعراض إجابات طالب معين بواسطة كود المستخدم (User ID):** جلب ملف إجابات الـ Onboarding بواسطة معرف المستخدم الأساسي.

---

## 2. المسارات وتفاصيل الـ API (Admin Endpoints)

### 2.1 قائمة إجابات الطلاب مع التصفح والبحث (Get All Students Onboarding Answers)

- **Endpoint:** `GET /api/v1/onboarding/admin/answers`
- **الصلاحية:** `OnboardingRead` (501)
- **الغرض:** عرض جدول الطلاب الذين أكملوا استبيان الـ Onboarding مع إمكانية البحث والفلترة.
- **Query Parameters:**
  - `search` (string, اختياري): للبحث في اسم الطالب (`fullName`) أو بريده الإلكتروني (`email`).
  - `questionId` (guid, اختياري): تصفية الطلاب الذين أجابوا على سؤال محدد.
  - `optionId` (guid, اختياري): تصفية الطلاب الذين اختاروا خياراً محدداً.
  - `learnerId` (guid, اختياري): تصفية طالب محدد.
  - `userId` (guid, اختياري): تصفية مستخدم محدد.
  - `pageNumber` (int, افتراضي: 1): رقم الصفحة.
  - `pageSize` (int, افتراضي: 20، أقصى حد: 50): حجم الصفحة.

- **مثال الاستجابة (Response):**
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Onboarding answers retrieved successfully.",
  "data": {
    "items": [
      {
        "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "learnerId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        "fullName": "Ahmed Mohamed",
        "email": "ahmed@example.com",
        "phoneNumber": "+201000000000",
        "lastSubmittedAt": "2026-11-26T10:30:00Z",
        "totalQuestionsAnswered": 3,
        "answerGroups": [
          {
            "questionId": "11111111-2222-3333-4444-555555555555",
            "key": "learning_goals",
            "title": "What are your primary learning goals?",
            "answers": [
              {
                "id": "aaaa1111-bbbb-2222-cccc-333333333333",
                "optionId": "22222222-3333-4444-5555-666666666666",
                "optionLabel": "IELTS Exam Preparation",
                "optionValue": "ielts_prep",
                "numericValue": null
              }
            ]
          },
          {
            "questionId": "33333333-4444-5555-6666-777777777777",
            "key": "expected_hourly_budget",
            "title": "What is your hourly budget per lesson?",
            "answers": [
              {
                "id": "bbbb2222-cccc-3333-dddd-444444444444",
                "optionId": null,
                "optionLabel": null,
                "optionValue": null,
                "numericValue": 35.00
              }
            ]
          }
        ]
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalCount": 1,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  }
}
```

---

### 2.2 إجابات طالب محدد عبر كود الطالب (Get Answers by Learner ID)

- **Endpoint:** `GET /api/v1/onboarding/admin/answers/learners/{learnerId}`
- **الصلاحية:** `OnboardingRead` (501)
- **الغرض:** فتح صفحة تفاصيل إجابات الـ Onboarding لطالب بعينه من شاشة إدارة المتعلمين (Learners Management).
- **مثال الاستجابة (Response):**
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Onboarding answers retrieved successfully.",
  "data": {
    "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "learnerId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "fullName": "Ahmed Mohamed",
    "email": "ahmed@example.com",
    "phoneNumber": "+201000000000",
    "submittedAt": "2026-11-26T10:30:00Z",
    "answerGroups": [
      {
        "questionId": "11111111-2222-3333-4444-555555555555",
        "key": "learning_goals",
        "title": "What are your primary learning goals?",
        "answers": [
          {
            "id": "aaaa1111-bbbb-2222-cccc-333333333333",
            "optionId": "22222222-3333-4444-5555-666666666666",
            "optionLabel": "IELTS Exam Preparation",
            "optionValue": "ielts_prep",
            "numericValue": null
          }
        ]
      }
    ]
  }
}
```

---

### 2.3 إجابات طالب محدد عبر كود المستخدم (Get Answers by User ID)

- **Endpoint:** `GET /api/v1/onboarding/admin/answers/users/{userId}`
- **الصلاحية:** `OnboardingRead` (501)
- **الغرض:** استعراض إجابات الـ Onboarding من شاشة المستخدمين العامة (Users Management).
- **الاستجابة:** نفس شكل الاستجابة السابقة `LearnerOnboardingAnswersDto`.
