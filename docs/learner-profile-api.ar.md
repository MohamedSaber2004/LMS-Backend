# Learner Profile API — دليل الفرونت بالعربي

التاريخ: 2026-11-18
الموديول: بروفايل المتعلم (تقييماتي + مدرسيني + صفحة المدرس من داخل البروفايل)

---

## 1) معلومات عامة قبل أي endpoint

- **Base URL:** `https://lms-api.runasp.net/api/v1`
- **الصلاحية:** كل الـ endpoints هنا **للمتعلم فقط** (`Learner`).
  - من غير توكن → `401`
  - توكن بتاع Instructor/Admin → `403`
  - حساب Learner لكن مفيش سجل `Learner` في قاعدة البيانات → `403` برسالة `LearnerProfileMissing`
- **مفيش `learnerId` في أي request.** السيرفر بيجيبه من التوكن. لو بعت `learnerId` في الـ query بيتجاهل.
- **شكل الرد الموحّد:**

```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": { },
  "message": "…",
  "statusCode": 200
}
```

- **التواريخ:** كل القيم `UTC` خام بصيغة ISO 8601 (مثال `2026-11-16T15:00:00Z`). الحوّل للتوقيت المحلي في الواجهة، مفيش أي حقل `local*` ولا `timeZoneId`.
- **الـ Enums بتطلع أرقام:**

| Enum | القيم |
|---|---|
| `SessionStatus` | Pending=0, Confirmed=1, Completed=2, Cancelled=3, NoShow=4 |
| `BookingStatus` | Pending=0, Confirmed=1, Cancelled=2, Declined=3 |
| `SessionType` | OneToOne=0, Group=1 |

- **الباجنيشن:** `pageNumber` (default 1) و `pageSize` (default 20، أقصى 50). شكلها:

```json
{
  "items": [],
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 0,
  "totalCount": 0,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

---

## 2) `GET /learner/profile/reviews`

**الوظيفة:** الريفيوهات اللي المتعلم كتبها على المدرسين، الأحدث الأول.

### Query

| اسم | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `instructorId` | guid | لا | فلترة على مدرس واحد (ده اللي هيستخدمه تاب "تقييماتي" جوه صفحة المدرس) |
| `pageNumber` | int | لا | default 1 |
| `pageSize` | int | لا | default 20، أقصى 50 |

### Response — `data.items[]`

| حقل | نوع | معنى |
|---|---|---|
| `id` | guid | معرف الريفيو |
| `rating` | int | من 1 لـ 5 |
| `comment` | string? | ممكن يكون `null` |
| `createdAt` | datetime | تاريخ كتابة الريفيو |
| `sessionId` | guid | الجلسة اللي اتقيّمت |
| `sessionTitle` | string? | ممكن `null` |
| `sessionStartsAtUtc` | datetime | ميعاد الجلسة |
| `sessionDurationMinutes` | int | مدة الجلسة |
| `instructorId` | guid | معرف المدرس (`Instructor.Id`) |
| `instructorName` | string | الاسم الكامل وقت القراءة |
| `instructorProfilePictureUrl` | string? | ممكن `null` |

### Example

```json
GET /api/v1/learner/profile/reviews?pageNumber=1&pageSize=20
Authorization: Bearer <learner-token>
```

```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": {
    "items": [
      {
        "id": "0f6c2c1e-6a1a-4f0a-9c33-1b2a5c7e9d11",
        "rating": 5,
        "comment": "شرح ممتاز",
        "createdAt": "2026-11-17T18:22:10Z",
        "sessionId": "b3a1e7d2-1111-4c2a-9f0e-8a8a8a8a8a8a",
        "sessionTitle": "Conversation practice",
        "sessionStartsAtUtc": "2026-11-16T15:00:00Z",
        "sessionDurationMinutes": 50,
        "instructorId": "c4d5e6f7-2222-4b3c-8d1e-9b9b9b9b9b9b",
        "instructorName": "Ahmed Ali",
        "instructorProfilePictureUrl": null
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 1,
    "totalCount": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  },
  "message": "Your reviews retrieved successfully.",
  "statusCode": 200
}
```

---

## 3) `GET /learner/profile/instructors`

**الوظيفة:** المدرسين اللي المتعلم **خلّص معاهم جلسة واحدة على الأقل** (Session مكتملة)، الأحدث جلسةً الأول.

### Query

| اسم | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `pageNumber` | int | لا | default 1 |
| `pageSize` | int | لا | default 20، أقصى 50 |

### Response — `data.items[]`

| حقل | نوع | معنى |
|---|---|---|
| `instructorId` | guid | ابعته لصفحة المدرس (endpoint رقم 4) |
| `userId` | guid | مستخدم المدرس |
| `fullName` | string | |
| `profilePictureUrl` | string? | |
| `specialization` | string | |
| `countryName` / `countryCode` | string? | |
| `isNativeSpeaker` | bool | |
| `languages` | string[] | |
| `hourlyRate` | decimal | |
| `session25MinPrice` / `session50MinPrice` | decimal | سعر الجلسة المحسوب من السعر/الساعة |
| `ratingAverage` | decimal | **سمعة المدرس العامة** لكل الطلبة |
| `totalReviews` | int | عدد كل الريفيوهات العامة |
| `stats` | object | إحصائياتك أنت معاه (تحت) |

### `stats`

| حقل | نوع | معنى |
|---|---|---|
| `completedSessionsCount` | int | عدد الجلسات المكتملة معاه |
| `totalMinutes` | int | مجموع دقائق الجلسات المكتملة (÷ 60 في الواجهة لو عايز ساعات) |
| `firstSessionAtUtc` | datetime? | |
| `lastSessionAtUtc` | datetime? | الترتيب بيه |
| `myReviewsCount` | int | عدد تقييماتك أنت له |
| `myAverageRating` | decimal | متوسط تقييماتك أنت له (0 لو مفيش) |
| `ratingsFromInstructorCount` | int | عدد تقييمات **المدرس ليك** في جلساتكم مع بعض |
| `averageRatingFromInstructor` | decimal | متوسط تقييم المدرس ليك (0 لو لسه مقيّمكش) |

### Example

```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": {
    "items": [
      {
        "instructorId": "c4d5e6f7-2222-4b3c-8d1e-9b9b9b9b9b9b",
        "userId": "d1e2f3a4-3333-4c4d-8e5f-0c0c0c0c0c0c",
        "fullName": "Ahmed Ali",
        "profilePictureUrl": null,
        "specialization": "English conversation",
        "countryName": "Egypt",
        "countryCode": "EG",
        "isNativeSpeaker": true,
        "languages": ["Arabic", "English"],
        "hourlyRate": 12.00,
        "session25MinPrice": 5.00,
        "session50MinPrice": 10.00,
        "ratingAverage": 4.70,
        "totalReviews": 21,
        "stats": {
          "completedSessionsCount": 3,
          "totalMinutes": 125,
          "firstSessionAtUtc": "2026-10-02T17:00:00Z",
          "lastSessionAtUtc": "2026-11-16T15:00:00Z",
          "myReviewsCount": 2,
          "myAverageRating": 4.50,
          "ratingsFromInstructorCount": 2,
          "averageRatingFromInstructor": 5.00
        }
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 1,
    "totalCount": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  },
  "message": "Your instructors retrieved successfully.",
  "statusCode": 200
}
```

---

## 4) `GET /learner/profile/instructors/{id}`

**الوظيفة:** صفحة المدرس من داخل البروفايل — كارت المدرس الكامل + إحصائياتك + تقييماتك + كل جلساتكم مع بعض، كل ده في كول واحد.

- `{id}` هو **`Instructor.Id`** (نفس `instructorId` اللي جه من endpoint رقم 3)، مش `userId`.

### Response — `data`

| حقل | معنى |
|---|---|
| `instructor` | نفس شكل `InstructorCardDto` اللي بيرجع من `/learner/teachers/{id}` العام (شامل bio, education, certificates, introVideoPath, isWishlisted, hasFreeTrialAvailable, session25/50MinPrice…) |
| `stats` | نفس `stats` اللي في endpoint رقم 3 |
| `myReviews` | **كل** تقييماتك على المدرس ده (مش صفحة بصفحة)، الأحدث الأول — نفس شكل `MyReviewItemDto` |
| `ratingsFromInstructor` | **كل** تقييمات المدرس ليك (الأحدث الأول) — تحت |
| `mySessions` | **كل** الجلسات اللي بينك وبينه (مش المكتمل بس) |

### `mySessions[]`

| حقل | نوع | معنى |
|---|---|---|
| `sessionId` | guid | |
| `bookingId` | guid | حجزك أنت |
| `title` | string? | |
| `type` | int | SessionType |
| `startsAtUtc` / `endsAtUtc` | datetime | |
| `durationMinutes` | int | |
| `status` | int | SessionStatus |
| `price` | decimal | |
| `isTrial` | bool | |
| `bookingStatus` | int | BookingStatus |
| `isReviewed` | bool | هل الجلسة دي معمولها ريفيو منك |
| `reviewId` | guid? | لو `isReviewed=true` |
| `canReview` | bool | تقدر تكتب ريفيو دلوقتي؟ |

### `ratingsFromInstructor[]`

| حقل | نوع | معنى |
|---|---|---|
| `id` | guid | معرف التقييم |
| `rating` | int | 1–5 |
| `comment` | string? | ممكن `null` |
| `createdAt` | datetime | تاريخ التقييم |
| `sessionId` | guid | الجلسة اللي اتقيّمت فيها |
| `sessionTitle` | string? | |
| `sessionStartsAtUtc` | datetime | |
| `sessionDurationMinutes` | int | |

### Example

```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": {
    "instructor": {
      "id": "c4d5e6f7-2222-4b3c-8d1e-9b9b9b9b9b9b",
      "userId": "d1e2f3a4-3333-4c4d-8e5f-0c0c0c0c0c0c",
      "fullName": "Ahmed Ali",
      "profilePictureUrl": null,
      "specialization": "English conversation",
      "bio": "…",
      "yearsOfExperience": 7,
      "education": "…",
      "linkedInUrl": null,
      "hourlyRate": 12.00,
      "session25MinPrice": 5.00,
      "session50MinPrice": 10.00,
      "countryName": "Egypt",
      "countryCode": "EG",
      "introVideoPath": null,
      "certificates": [],
      "approvedAt": "2026-09-20T10:00:00Z",
      "isNativeSpeaker": true,
      "languages": ["Arabic", "English"],
      "ratingAverage": 4.70,
      "totalReviews": 21,
      "completedSessionsCount": 48,
      "totalStudentsCount": 17,
      "isWishlisted": false,
      "hasFreeTrialAvailable": true
    },
    "stats": {
      "completedSessionsCount": 3,
      "totalMinutes": 125,
      "firstSessionAtUtc": "2026-10-02T17:00:00Z",
      "lastSessionAtUtc": "2026-11-16T15:00:00Z",
      "myReviewsCount": 2,
      "myAverageRating": 4.50,
      "ratingsFromInstructorCount": 2,
      "averageRatingFromInstructor": 5.00
    },
    "myReviews": [
      {
        "id": "0f6c2c1e-6a1a-4f0a-9c33-1b2a5c7e9d11",
        "rating": 5,
        "comment": "شرح ممتاز",
        "createdAt": "2026-11-17T18:22:10Z",
        "sessionId": "b3a1e7d2-1111-4c2a-9f0e-8a8a8a8a8a8a",
        "sessionTitle": "Conversation practice",
        "sessionStartsAtUtc": "2026-11-16T15:00:00Z",
        "sessionDurationMinutes": 50,
        "instructorId": "c4d5e6f7-2222-4b3c-8d1e-9b9b9b9b9b9b",
        "instructorName": "Ahmed Ali",
        "instructorProfilePictureUrl": null
      }
    ],
    "ratingsFromInstructor": [
      {
        "id": "1a2b3c4d-5555-4e6f-8a7b-2e2e2e2e2e2e",
        "rating": 5,
        "comment": "طالب متعاون ومحضر",
        "createdAt": "2026-11-17T19:05:00Z",
        "sessionId": "b3a1e7d2-1111-4c2a-9f0e-8a8a8a8a8a8a",
        "sessionTitle": "Conversation practice",
        "sessionStartsAtUtc": "2026-11-16T15:00:00Z",
        "sessionDurationMinutes": 50
      }
    ],
    "mySessions": [
      {
        "sessionId": "b3a1e7d2-1111-4c2a-9f0e-8a8a8a8a8a8a",
        "bookingId": "e5f6a7b8-4444-4d5e-9f6a-1d1d1d1d1d1d",
        "title": "Conversation practice",
        "type": 0,
        "startsAtUtc": "2026-11-16T15:00:00Z",
        "endsAtUtc": "2026-11-16T15:50:00Z",
        "durationMinutes": 50,
        "status": 2,
        "price": 10.00,
        "isTrial": false,
        "bookingStatus": 1,
        "isReviewed": true,
        "reviewId": "0f6c2c1e-6a1a-4f0a-9c33-1b2a5c7e9d11",
        "canReview": false
      }
    ]
  },
  "message": "Instructor details and your history retrieved successfully.",
  "statusCode": 200
}
```

---

## 5) `POST /teacher/sessions/{id}/rate` — المدرس يقيّم المتعلم

**الوظيفة:** المدرس يقيّم المتعلم بعد جلسة مكتملة. ده المصدر الوحيد لـ `ratingsFromInstructor` اللي بيظهر في بروفايل المتعلم.

- **الصلاحية:** Instructor فقط (توكن متعلم/أدمن → `403`).
- `{id}` = `sessionId` **بتاعة المدرس ده**؛ لو جلسة حد تاني → `404`.
- التقييم **اختياري** (مفيش إجبار)، ومفيش تعديل بعد الإرسال: كل (جلسة، طالب) مرة واحدة.

### Body

| حقل | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `learnerId` | guid? | في الـ Group بس | في OneToOne بيتحدد تلقائيًا من الحجز الوحيد |
| `rating` | int | آه | 1–5 |
| `comment` | string? | لا | أقصى 1000 حرف |

### Example

```json
POST /api/v1/teacher/sessions/b3a1e7d2-1111-4c2a-9f0e-8a8a8a8a8a8a/rate
Authorization: Bearer <instructor-token>

{
  "learnerId": null,
  "rating": 5,
  "comment": "طالب متعاون ومحضر"
}
```

```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": "The learner rating has been submitted successfully.",
  "message": "The learner rating has been submitted successfully.",
  "statusCode": 200
}
```

### Errors

| كود | الحالة |
|---|---|
| 400 | الجلسة مش `Completed` (`CannotRateLearnerIncomplete`) |
| 400 | Group من غير `learnerId` (`LearnerIdRequired`) |
| 400 | المتعلم مش من حضور الجلسة (`LearnerNotInSession`) |
| 400 | اتقيّم قبل كده في نفس الجلسة (`LearnerAlreadyRated`) |
| 404 | الجلسة مش موجودة أو مش بتاعة المدرس ده |

---

## 6) خريطة الشاشات

| الشاشة | الـ endpoint |
|---|---|
| بروفايل المتعلم → تاب "تقييماتي" | `GET /learner/profile/reviews` |
| بروفايل المتعلم → تاب "مدرسيني" | `GET /learner/profile/instructors` |
| صفحة مدرس مفتوحة من البروفايل | `GET /learner/profile/instructors/{id}` |
| صفحة المدرس العامة (لأي حد/زائر) — زي ما هي | `GET /learner/teachers/{id}` + `/reviews` |
| زر "اكتب تقييم" جوه صفحة المدرس | `POST /learner/sessions/{sessionId}/rate` (موجود بالفعل) |
| تطبيق المدرس → بعد جلسة مكتملة → تقييم الطالب | `POST /teacher/sessions/{sessionId}/rate` |

---

## 7) الفخاخ (اقرأها قبل التنفيذ)

1. **القائمة مش "كل مدرس حجزت معاه".** `/learner/profile/instructors` بيرجع بس اللي عندك معاه جلسة **Completed**، والجلسات الملغية أو الحجوزات `Cancelled/Declined` مش بتتحسب. الحجز الجاي لسه مكانه `/sessions/my-bookings`.
2. **المدرس لازم يكون معتمد ونشط حالياً.** لو اتعمله إيقاف/حذف بعد الجلسات، هيختفي من القائمة، و`/learner/profile/instructors/{id}` هيرجع **404** حتى لو ليه تاريخ معاك. التقييمات بتاعته هتفضل ظاهرة في `/learner/profile/reviews` (لأنها تاريخ).
3. **`ratingAverage` ≠ `stats.myAverageRating`.** الأول سمعة المدرس العامة (كل الطلبة)، والتاني متوسط تقييماتك أنت بس له.
4. **`stats.totalMinutes` بالدقائق مش الساعات.**
5. **`mySessions` مش المكتمل بس** — بيشمل الجلسات الجاية والملغية كمان. اعتمد على `status` + `bookingStatus` في العرض.
6. **`canReview`** بيبقى `true` فقط لو: الجلسة `Completed` + حجزك مش `Cancelled/Declined` + لسه مفيش ريفيو. لو رجعت `true` اعرض زرار التقييم وابعت `POST /learner/sessions/{sessionId}/rate`. كل جلسة ليها ريفيو واحد كحد أقصى (لو حاولت تاني هيرجع 400 `AlreadyReviewed`).
7. **`instructorId` هو `Instructor.Id` مش `UserId`.** ده اللي بيتغير بين الـ endpoints؛ ابعته زي ما هو.
8. **`sessionTitle` ممكن `null`** لجلسات قديمة، و`comment` ممكن `null` لو المتعلم قيّم بالنجوم بس.
9. **`InstructorCardDto.isWishlisted` و `hasFreeTrialAvailable`** محسوبين ليك أنت (حتى جوه صفحة البروفايل)، فتقدر تستخدمهم لعرض زرار الـ wishlist والـ trial.
10. الفلتر `instructorId` في `/learner/profile/reviews` اختياري: لو مدرس مالوش تقييمات منك هيرجع `items: []` و `totalCount: 0` مع **200** (مش 404).
11. `pageSize` أكبر من 50 بيتقص لـ 50، وأقل من 1 بيرجع للـ default بدل ما يفشل.
12. **`stats.myAverageRating` ≠ `stats.averageRatingFromInstructor`.** الأول تقييماتك أنت للمدرس، والتاني تقييم المدرس ليك. وارد واحد يبقى فيه رقم والتاني صفر.
13. **تقييم المدرس اختياري ومفيش تعديل عليه.** الحقول دي هتفضل صفر لحد ما المدرسين يبدأوا يستخدموا `POST /teacher/sessions/{id}/rate` — اعرضها كـ "لسه مفيش تقييم" مش كخطأ.
14. `ratingsFromInstructor` في تفاصيل المدرس **مش باجنيشن** (عدد صغير بطبيعته)، عكس `myReviews` في endpoint التقارير اللي ليها باجنيشن.
15. ريفيو المتعلم وريفيو المدرس مستقلين تمامًا: `canReview`/`isReviewed` في `mySessions` بتخص تقييمك أنت للمدرس، مش تقييمه ليك.

---

## 8) Curl سريع

```bash
# تقييماتي
curl -H "Authorization: Bearer <learner-token>" \
  "https://lms-api.runasp.net/api/v1/learner/profile/reviews?pageNumber=1&pageSize=20"

# تقييماتي على مدرس محدد
curl -H "Authorization: Bearer <learner-token>" \
  "https://lms-api.runasp.net/api/v1/learner/profile/reviews?instructorId=<instructorId>"

# مدرسيني
curl -H "Authorization: Bearer <learner-token>" \
  "https://lms-api.runasp.net/api/v1/learner/profile/instructors"

# صفحة المدرس من البروفايل
curl -H "Authorization: Bearer <learner-token>" \
  "https://lms-api.runasp.net/api/v1/learner/profile/instructors/<instructorId>"

# [Instructor] تقييم طالب بعد جلسة مكتملة (Group: ابعت learnerId)
curl -X POST -H "Authorization: Bearer <instructor-token>" -H "Content-Type: application/json" \
  -d '{"rating":5,"comment":"Good progress"}' \
  "https://lms-api.runasp.net/api/v1/teacher/sessions/<sessionId>/rate"
```

---

## 9) فهرس الـ endpoints

| # | Method | Route | الوظيفة |
|---|---|---|---|
| 1 | GET | `/learner/profile/reviews` | تقييمات المتعلم على المدرسين (بفلتر اختياري للمدرس) |
| 2 | GET | `/learner/profile/instructors` | المدرسين اللي خلّص معاهم جلسات + إحصائياته معاهم |
| 3 | GET | `/learner/profile/instructors/{id}` | كارت المدرس الكامل + إحصائياته + تقييماته + جلساتهم |
| 4 | POST | `/teacher/sessions/{id}/rate` | تقييم المدرس للمتعلم بعد جلسة مكتملة (Instructor فقط) |
