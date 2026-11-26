# دليل إدارة توفر المدرّبين للأدمن (Admin Instructor Availability & Calendar Management)

**الجمهور المستهدف:** مطورو فرونت إند لوحة تحكم الإدارة (Admin Dashboard / Management Portal).  
**النطاق:** إدارة توفر المدرّبين (Instructor Availability) بالكامل بنفس نظام التقويم (Calendar) والإعداد الأسبوعي المتاح للمدرّب نفسه.  
**الصلاحيات المطلوبة:** `Admin` أو `SubAdmin` مع تصاريح `InstructorAvailabilityRead`, `InstructorAvailabilityAdd`, `InstructorAvailabilityUpdate`, `InstructorAvailabilityDelete`.  
**Base URL:** `https://lms-api.runasp.net/api/v1/instructor-availability`

---

## 1. نظرة عامة وفلسفة النظام

تم تصميم إدارة المواعيد والتوفر في لوحة تحكم الأدمن لتعمل **بنفس أسلوب ونظام التقويم (Calendar)** المتاح للمدرّب في حسابه الشخصي، بحيث يستطيع الأدمن اختيار أي مدرّب وإدارة توفره عبر:

1. **عرض التقويم المؤرخ للمدرّب (Calendar View):** جلب الأيام المؤرخة مع الفترات المتاحة (`Available`)، المقفولة (`Blocked`)، والمحجوزة جلسات فعلية (`Booked`).
2. **عرض النمط الأسبوعي والمنطقة الزمنية (Weekly Slots & Timezone):** جلب ملخص توفر المدرّب الأسبوعي، منطقته الزمنية المشتقة، وحالة وضع الإجازة (`VacationMode`).
3. **إضافة نافذة أسبوعية متكررة (Add Slot):** إضافة فترة متكررة في يوم محدد للمدرّب، مع التوليد الفوري لـ 30 يوماً للأمام على التقويم.
4. **تعديل أو حذف نافذة أسبوعية (Edit / Delete Slot):** تعديل أو حذف فترة متكررة مع إعادة ضبط التقويم المؤرخ تلقائياً.
5. **قفل أو فتح يوم كامل على التقويم (Set Day Availability):** استثناء يوم مؤرخ كامل أو إعادة فتحه على التقويم.
6. **قفل أو فتح فترة محددة على التقويم (Set Window Availability):** قفل أو فتح نافذة محددة في تاريخ معين دون التأثير على بقية اليوم.
7. **التحكم في وضع الإجازة (Vacation Mode):** تفعيل أو تعطيل وضع الإجازة للمدرّب مع فحص الجلسات المتعارضة وتوليد إشعارات المعالجة.

---

## 2. المسارات وتفاصيل الـ API (Admin Endpoints)

### 2.1 تقويم المدرّب المؤرخ (Get Instructor Calendar)

- **Endpoint:** `GET /api/v1/instructor-availability/instructors/{instructorId}/calendar?from=yyyy-MM-dd&to=yyyy-MM-dd`
- **الصلاحية:** `InstructorAvailabilityRead` (1201)
- **الغرض:** عرض تقويم المدرّب في نطاق تواريخ محدد (حتى 92 يوماً).
- **Query Parameters:**
  - `from`: تاريخ البداية التقويمي (`yyyy-MM-dd`).
  - `to`: تاريخ النهاية التقويمي (`yyyy-MM-dd`).
- **Response:**
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Availability calendar retrieved successfully.",
  "data": {
    "from": "2026-11-26",
    "to": "2026-12-10",
    "timezoneId": "Africa/Cairo",
    "days": [
      {
        "date": "2026-11-26",
        "available": [
          {
            "id": "6d91c7a4-842c-473d-9d4e-fbbf8b31ea67",
            "startsAtUtc": "2026-11-26T08:00:00Z",
            "endsAtUtc": "2026-11-26T10:00:00Z"
          }
        ],
        "blocked": [],
        "booked": []
      }
    ]
  }
}
```

---

### 2.2 ملخص التوفر والنوافذ الأسبوعية للمدرّب (Get Instructor Availability Overview)

- **Endpoint:** `GET /api/v1/instructor-availability/instructors/{instructorId}`
- **الصلاحية:** `InstructorAvailabilityRead` (1201)
- **الغرض:** جلب النمط الأسبوعي للمدرّب، المنطقة الزمنية وحالة وضع الإجازة.
- **Response:**
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Instructor availability retrieved successfully.",
  "data": {
    "instructorId": "8c1f93f1-d007-4b7f-8e4f-2d6f856ab412",
    "timezoneId": "Africa/Cairo",
    "vacationMode": false,
    "weeklySlots": [
      {
        "id": "11111111-2222-3333-4444-555555555555",
        "day": 1,
        "dayName": "Monday",
        "startTime": "10:00:00",
        "endTime": "12:00:00"
      }
    ]
  }
}
```

---

### 2.3 إضافة فترة أسبوعية لمدرّب (Add Weekly Slot)

- **Endpoint:** `POST /api/v1/instructor-availability/instructors/{instructorId}/weekly-slots`
- **الصلاحية:** `InstructorAvailabilityAdd` (1202)
- **Request Body:**
```json
{
  "day": 1,
  "startTime": "14:00:00",
  "endTime": "16:00:00"
}
```
- **السلوك:** يحفظ الفترة ويقوم فورا بتوليد التقويم المؤرخ (30 يوماً للأمام) للمدرّب.

---

### 2.4 تعديل فترة أسبوعية (Edit Weekly Slot)

- **Endpoints:**
  - `PUT /api/v1/instructor-availability/weekly-slots/{id}`
  - أو `PUT /api/v1/instructor-availability/instructors/{instructorId}/weekly-slots/{id}`
- **الصلاحية:** `InstructorAvailabilityUpdate` (1203)
- **Request Body:**
```json
{
  "day": 1,
  "startTime": "15:00:00",
  "endTime": "17:00:00"
}
```
- **السلوك:** يقوم بتحديث الفترة وإعادة تشكيل مواعيد التقويم للمدرّب تلقائياً مع مراعاة الجلسات المؤكدة مسبقاً.

---

### 2.5 حذف فترة أسبوعية (Delete Weekly Slot)

- **Endpoints:**
  - `DELETE /api/v1/instructor-availability/weekly-slots/{id}`
  - أو `DELETE /api/v1/instructor-availability/instructors/{instructorId}/weekly-slots/{id}`
- **الصلاحية:** `InstructorAvailabilityDelete` (1204)
- **السلوك:** حذف ناعم (Soft Delete) للفترة وحذف المواعيد غير المحجوزة المرتبطة بها على التقويم.

---

### 2.6 قفل أو فتح يوم كامل على التقويم (Set Day Availability)

- **Endpoint:** `PUT /api/v1/instructor-availability/instructors/{instructorId}/calendar/day`
- **الصلاحية:** `InstructorAvailabilityUpdate` (1203)
- **الغرض:** استثناء يوم كامل من التقويم (إجازة طارئة للمدرّب يحددها الأدمن) أو إعادة فتحه.
- **Request Body:**
```json
{
  "date": "2026-11-28",
  "open": false
}
```

---

### 2.7 قفل أو فتح نافذة محددة على التقويم (Set Window Availability)

- **Endpoints:**
  - `PUT /api/v1/instructor-availability/instructors/{instructorId}/calendar/window`
  - أو `PUT /api/v1/instructor-availability/calendar/window`
- **الصلاحية:** `InstructorAvailabilityUpdate` (1203)
- **الغرض:** التحكم في نافذة بعينها على التقويم (فتحها أو إغلاقها).
- **Request Body:**
```json
{
  "id": "6d91c7a4-842c-473d-9d4e-fbbf8b31ea67",
  "open": false
}
```

---

### 2.8 تفعيل أو تعطيل وضع الإجازة (Vacation Mode)

- **Endpoint:** `PUT /api/v1/instructor-availability/instructors/{instructorId}/vacation-mode`
- **الصلاحية:** `InstructorAvailabilityUpdate` (1203)
- **Request Body:**
```json
{
  "enabled": true
}
```
- **Response:**
```json
{
  "success": true,
  "statusCode": 200,
  "data": {
    "vacationModeEnabled": true,
    "hasConflicts": false,
    "conflictCount": 0,
    "message": "Instructor vacation mode updated successfully."
  }
}
```

---

## 3. جدول المقارنة: مسارات المدرّب مقابل مسارات الأدمن

| الوظيفة | مسار المدرّب (Self-Service) | مسار الأدمن (Admin Management) | الصلاحية المطلوبة للأدمن |
|---|---|---|---|
| عرض ملخص التوفر | `GET /my` | `GET /instructors/{instructorId}` | `InstructorAvailabilityRead` |
| عرض التقويم المؤرخ | `GET /my/calendar?from&to` | `GET /instructors/{instructorId}/calendar?from&to` | `InstructorAvailabilityRead` |
| إضافة نافذة أسبوعية | `POST /my/weekly-slots` | `POST /instructors/{instructorId}/weekly-slots` | `InstructorAvailabilityAdd` |
| تعديل نافذة أسبوعية | `PUT /my/weekly-slots/{id}` | `PUT /weekly-slots/{id}` | `InstructorAvailabilityUpdate` |
| حذف نافذة أسبوعية | `DELETE /my/weekly-slots/{id}` | `DELETE /weekly-slots/{id}` | `InstructorAvailabilityDelete` |
| فتح/قفل يوم تقويمي | `PUT /my/calendar/day` | `PUT /instructors/{instructorId}/calendar/day` | `InstructorAvailabilityUpdate` |
| فتح/قفل نافذة تقويمية | `PUT /my/calendar/window` | `PUT /instructors/{instructorId}/calendar/window` أو `PUT /calendar/window` | `InstructorAvailabilityUpdate` |
| وضع الإجازة | `PUT /teacher/availability/vacation-mode` | `PUT /instructors/{instructorId}/vacation-mode` | `InstructorAvailabilityUpdate` |
