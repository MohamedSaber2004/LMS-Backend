# دليل الفرونت إند: إدارة مدرسي الباقات (PackageTier Instructors)

## 1. قواعد العمل (Business Rules)

1. **تجميع المدرسين داخل باقات بسعر موحّد (`PackageTiers`):**
   - يمكن ربط أكثر من مدرس بنفس الباقة (`PackageTier`) ليعمل جميعهم **بنفس سعر الباقة**.
   - العلاقة متعدد لمتعدد (Many-to-Many) عبر `PackageTierInstructors`: يمكن أن يظهر المدرس في أكثر من باقة.
   - عند حذف مدرس من باقة أو استبدال القائمة، يتم عمل **Soft Delete** للسجل دون فقدان التاريخ.

2. **الاحتفاظ بالتسعير الفردي للمدرس (`HourlyRate` / `CCR`):**
   - لا يزال تسعير المدرس الفردي (`HourlyRate` / `CCR`) **مدعوماً وفعّالاً** جنباً إلى جنب مع الباقات للمدرسين ذوي الأسعار الخاصة.
   - لا يتم إلغاء أو تعطيل صفحة تسعير المدرس الفردي.

3. **سلوك الحجز والتسعير للطلاب:**
   - يتحقق الباك إند مسبقاً في `CreateBookingCommandHandler` و `JoinGroupSessionCommandHandler` من `PackageTierInstructors`.
   - إذا حاول الطالب الحجز أو الانضمام مع مدرس غير مربوط بباقته النشطة، يرفض الطلب تلقائياً.

---

## 2. الـ Endpoints الجديدة والمحدّثة

جميع المسارات تتطلب مصادقة الأدمن وصلاحيات `AdminPermission` الموضحة لكل مسار.

### ملخص سريع

| الوظيفة | Method | Route | الصلاحية |
|---|---|---|---|
| جلب مدرسي باقة معينة | `GET` | `/api/v1/admin/packages/tiers/{id}/instructors` | `PackageTiersRead` |
| استبدال جميع مدرسي الباقة | `PUT` | `/api/v1/admin/packages/tiers/{id}/instructors` | `PackageTiersUpdate` |
| إضافة مدرس واحد للباقة (Idempotent) | `POST` | `/api/v1/admin/packages/tiers/{id}/instructors` | `PackageTiersUpdate` |
| إزالة مدرس من الباقة (Soft Delete) | `DELETE` | `/api/v1/admin/packages/tiers/{id}/instructors/{instructorId}` | `PackageTiersUpdate` |
| إنشاء باقة (مع إمكانية تمرير مدرسين) | `POST` | `/api/v1/admin/packages/tiers` | `PackageTiersCreate` / حسب الإعداد الحالي |
| تعديل باقة (مع إمكانية تحديث المدرسين) | `PUT` | `/api/v1/admin/packages/tiers/{id}` | `PackageTiersUpdate` |

---

### 2.1 جلب مدرسي باقة معينة

```http
GET /api/v1/admin/packages/tiers/{id}/instructors
```

- **الصلاحية:** `PackageTiersRead`
- **الاستجابة:** `ApiResponse<IReadOnlyCollection<PackageTierInstructorDto>>`

```json
{
  "succeeded": true,
  "data": [
    {
      "instructorId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "fullName": "أحمد محمد",
      "email": "ahmed@example.com",
      "profileImageUrl": "https://cdn.example.com/instructors/ahmed.jpg"
    }
  ],
  "message": null
}
```

---

### 2.2 استبدال جميع مدرسي الباقة

```http
PUT /api/v1/admin/packages/tiers/{id}/instructors
```

- **الصلاحية:** `PackageTiersUpdate`
- **السلوك:** يستبدل جميع التعيينات الحالية بالقائمة المرسلة (المدرسون المحذوفون من القائمة يُعمل لهم Soft Delete).
- **Body:**

```json
{
  "instructorIds": [
    "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "7c9e6679-7425-40de-944b-e07fc1f90ae7"
  ]
}
```

- **الاستجابة:** `ApiResponse<PackageTierDto>`

```json
{
  "succeeded": true,
  "data": {
    "id": "11111111-1111-1111-1111-111111111111",
    "name": "Standard Plan",
    "assignedInstructorsCount": 2,
    "instructorIds": [
      "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "7c9e6679-7425-40de-944b-e07fc1f90ae7"
    ],
    "instructors": [
      {
        "instructorId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "fullName": "أحمد محمد",
        "email": "ahmed@example.com",
        "profileImageUrl": "https://cdn.example.com/instructors/ahmed.jpg"
      },
      {
        "instructorId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        "fullName": "سارة علي",
        "email": "sara@example.com",
        "profileImageUrl": "https://cdn.example.com/instructors/sara.jpg"
      }
    ]
  },
  "message": null
}
```

---

### 2.3 إضافة مدرس واحد إلى باقة

```http
POST /api/v1/admin/packages/tiers/{id}/instructors
```

- **الصلاحية:** `PackageTiersUpdate`
- **السلوك:** Idempotent — إذا كان المدرس مضافاً مسبقاً للباقة لا يتم تكراره.
- **Body:**

```json
{
  "instructorId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

- **الاستجابة:** `ApiResponse<PackageTierInstructorDto>`

```json
{
  "succeeded": true,
  "data": {
    "instructorId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fullName": "أحمد محمد",
    "email": "ahmed@example.com",
    "profileImageUrl": "https://cdn.example.com/instructors/ahmed.jpg"
  },
  "message": null
}
```

---

### 2.4 إزالة مدرس من باقة

```http
DELETE /api/v1/admin/packages/tiers/{id}/instructors/{instructorId}
```

- **الصلاحية:** `PackageTiersUpdate`
- **السلوك:** يقوم بعمل Soft Delete لعلاقة المدرس مع الباقة.
- **الاستجابة:** `ApiResponse<string>`

```json
{
  "succeeded": true,
  "data": "Instructor removed from package tier successfully.",
  "message": null
}
```

---

### 2.5 تحديثات إنشاء وتعديل الباقة (`Create` / `Update`)

```http
POST /api/v1/admin/packages/tiers
PUT  /api/v1/admin/packages/tiers/{id}
```

- تم إضافة حقل اختياري `instructorIds?: Guid[]` في الـ Body لكل من الإنشاء والتعديل:
  - في `POST`: يربط المدرسين المحددين فور إنشاء الباقة (اختياري).
  - في `PUT`:
    - إرسال `instructorIds: null` أو عدم إرسال الحقل **يحافظ على المدرسين الحاليين** كما هم.
    - إرسال `instructorIds: []` (مصفوفة فارغة) **يمسح جميع المدرسين** من الباقة.
    - إرسال قائمة معرّفات **يستبدل** المدرسين الحاليين بها.

---

### 2.6 تحديثات الـ DTOs

**`PackageTierDto`** (يُرجع في `GET /api/v1/admin/packages/tiers` و `PUT /api/v1/admin/packages/tiers/{id}/instructors`):
- `assignedInstructorsCount: number` (موجود مسبقاً)
- `instructorIds: string[]` (**جديد**) — قائمة معرّفات المدرسين المرتبطين بالباقة
- `instructors: PackageTierInstructorDto[]` (**جديد**) — تفاصيل المدرسين المرتبطين بالباقة

**`PackageTierInstructorDto`** (**جديد**):
```ts
export interface PackageTierInstructorDto {
  instructorId: string;
  fullName: string;
  email: string;
  profileImageUrl: string | null;
}
```

---

## 3. التعديلات المطلوبة في الفرونت إند

### 3.1 جدول وإدارة الباقات في لوحة الأدمن
- عرض عدد المدرسين (`assignedInstructorsCount`) في جدول الباقات.
- عرض المدرسين المعيّنين (`instructors`: الاسم، البريد الإلكتروني، الصورة الشخصية) داخل تفاصيل الباقة أو في Modal/Drawer خاص.
- إضافة زر **"إدارة المدرسين"** بجانب كل باقة يفتح واجهة تعيين/إزالة المدرسين.

### 3.2 واجهة تعيين وإزالة المدرسين على الباقة
- **للاستبدال الكامل (Multi-select + حفظ):** استخدم `PUT /api/v1/admin/packages/tiers/{id}/instructors` مع `{ instructorIds: [...] }`.
- **للإضافة السريعة لمدرس واحد:** استخدم `POST /api/v1/admin/packages/tiers/{id}/instructors` مع `{ instructorId }`.
- **لإزالة مدرس واحد:** استخدم `DELETE /api/v1/admin/packages/tiers/{id}/instructors/{instructorId}`.
- **لجلب القائمة الحالية عند فتح النافذة:** استخدم `GET /api/v1/admin/packages/tiers/{id}/instructors` (أو اقرأها مباشرة من `PackageTierDto.instructors`).

### 3.3 نموذج إنشاء وتعديل الباقة
- إضافة حقل اختياري لاختيار المدرسين (`instructorIds`) داخل نموذج الإنشاء/التعديل.
- **انتبه في التعديل (`PUT`):** إذا لم يقم الأدمن بتعديل حقل المدرسين، أرسل `null` أو لا ترسل الحقل حتى لا تُمسح التعيينات الحالية. أرسل `[]` فقط إذا أراد الأدمن إزالة جميع المدرسين صراحةً.

### 3.4 الإبقاء على صفحة تسعير المدرس الفردي فعّالة
- **لا تحذف أو تعطل** صفحة تعديل السعر الفردي للمدرس (`HourlyRate` / `CCR`).
- وضّح للمشرفين أن السعر الفردي يُستخدم للمدرسين ذوي التسعير الخاص، بينما الباقة تطبّق سعر الباقة الموحّد على جميع المدرسين المربوطين بها.
