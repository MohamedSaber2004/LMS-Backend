# دليل واجهة برمجة التطبيقات لإدارة البانرات والإعلانات (Banners & Custom Ads API)

التاريخ: 2026-11-25  
الموديول: نظام إدارة الإعلانات والبانرات الترويجية (Banners & Promotional Ads Management) - النموذج المبسط  
الجمهور المستهدف: مطورو الواجهة الأمامية (Frontend Developers - Web & Mobile Apps) ومطورو لوحة الإدارة (Admin Dashboard).

---

## 1) معلومات عامة وروابط الخدمة (Base URLs)

- **بيئة الإنتاج / التطوير الأساسية:** `https://lms-api.runasp.net/api/v1`
- **المسار العام للزوار والطلاب (Public / Anonymous):**
  - Base Route: `/api/v1/banners`
  - التوثيق (Auth): غير مطلوب (متاح للجميع دون تسجيل دخول).
- **مسار لوحة تحكم الإدارة (Admin Dashboard):**
  - Base Route: `/api/v1/admin/banners`
  - التوثيق (Auth): يتطلب Header التوثيق: `Authorization: Bearer <JWT_TOKEN>`.
  - الصلاحيات: أدمن (`Admin`) أو أدمن فرعي (`SubAdmin`) بالصلاحيات المناسبة.

### هيكل الاستجابة الموحد (Unified Response Structure)
جميع استجابات النظام مغلفة في كائن موحد `ApiResponse<T>`:
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": { ... },
  "message": "Operation completed successfully.",
  "statusCode": 200
}
```

---

## 2) جدول الصلاحيات الخاصة بالإدارة (Admin Permissions)

| كود الصلاحية (Code) | اسم الصلاحية (Name) | الوصف | العمليات المسموحة |
|---|---|---|---|
| `2301` | `BannersRead` | استعراض البانرات | `GET /api/v1/admin/banners` |
| `2302` | `BannersAdd` | إضافة بانر إعلاني جديد | `POST /api/v1/admin/banners` |
| `2303` | `BannersUpdate` | تعديل البانرات وتفعيلها/تعطيلها | `PUT /api/v1/admin/banners/{id}`<br>`POST /api/v1/admin/banners/{id}/toggle-status` |
| `2304` | `BannersDelete` | حذف البانر نهائياً (Hard Delete) | `DELETE /api/v1/admin/banners/{id}` |

---

## 3) كائن بيانات البانر المبسط (`BannerDto`)

تم تبسيط نموذج البانر بالكامل وإلغاء حقول المواضع (`Placement`) والترتيب (`Order`) والروابط (`ImageUrl`, `TargetUrl`)، ليعتمد البانر فقط على اسم الصورة المرفوعة وحالة التفعيل والعنوان:

| الحقل (Field) | النوع (Type) | الوصف |
|---|---|---|
| `id` | `Guid` (string) | المعرف الفريد للبانر |
| `title` | `string` | عنوان البانر أو الإعلان |
| `imageName` | `string` | اسم ملف الصورة المرفوعة (مثل `banner-promo-123.webp`) |
| `isActive` | `bool` | حالة البانر (نشط `true` / معطل `false`) |
| `createdAt` | `DateTime` | تاريخ إنشاء البانر (يتم الترتيب تنازلياً حسب الأحدث تلقائياً) |
| `updatedAt` | `DateTime?` | تاريخ آخر تحديث إن وجد |

> **ملاحظة:** يتم بناء رابط الصورة في الفرونت إند مباشرة بالاعتماد على مسار الرفع الموحد واسم الصورة `imageName`، ويتم التحكم بالظهور من خلال التفعيل والتعطيل `isActive`.

---

## 4) واجهات المستخدم العامة (Public / Frontend Endpoints)

### 1. جلب البانرات النشطة (Get Active Banners)
يستخدم هذا المسار في التطبيق والموقع لجلب جميع الإعلانات والبانرات النشطة للجمهور. يقوم السيرفر تلقائياً بما يلي:
1. تصفية البانرات التي تكون حالتها نشطة فقط (`isActive == true`).
2. ترتيب النتائج تلقائياً تنازلياً حسب تاريخ الإنشاء (`CreatedAt descending` - الأحدث أولاً).

- **Method:** `GET`
- **URL:** `/api/v1/banners`
- **Headers:** لا يشترط توثيق.
- **Query Parameters:** لا توجد معاملات استعلام.

#### مثال على الطلب (Request):
```http
GET /api/v1/banners HTTP/1.1
Host: lms-api.runasp.net
```

#### مثال على الاستجابة الناجحة (Response 200 OK):
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": [
    {
      "id": "7b0849c3-ef5a-4976-b60b-8d69352e8002",
      "title": "خصم 50% على اشتراكات الفصل الدراسي الثاني",
      "imageName": "term2-discount.webp",
      "isActive": true,
      "createdAt": "2026-11-25T10:00:00Z",
      "updatedAt": null
    },
    {
      "id": "9a12c4e1-22fb-40cd-a9bb-132d4e8c5f60",
      "title": "مراجعات ليلة الامتحان المجانية في مادة الأحياء",
      "imageName": "biology-free-review.webp",
      "isActive": true,
      "createdAt": "2026-11-24T14:30:00Z",
      "updatedAt": null
    }
  ],
  "message": "Operation completed successfully.",
  "statusCode": 200
}
```

---

## 5) واجهات لوحة التحكم الإدارية (Admin CRUD Endpoints)

المسار الأساسي: `/api/v1/admin/banners`  
يتطلب Header: `Authorization: Bearer <Admin_JWT_Token>`

### 1. استعراض جميع البانرات للإدارة (GetAllBanners)
- **Method:** `GET`
- **URL:** `/api/v1/admin/banners`
- **الصلاحية المطلوبة:** `BannersRead` (`2301`)
- **Query Parameters:**
  - `isActive` *(اختياري - bool)*: تصفية حسب الحالة (`true` للنشط فقط، `false` للمتوقف، اتركه فارغاً لعرض الكل).
- **الترتيب:** يتم ترتيب النتائج تنازلياً من الأحدث إلى الأقدم (`CreatedAt descending`).

#### مثال على الاستجابة:
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": [
    {
      "id": "7b0849c3-ef5a-4976-b60b-8d69352e8002",
      "title": "خصم 50% على اشتراكات الفصل الدراسي الثاني",
      "imageName": "term2-discount.webp",
      "isActive": true,
      "createdAt": "2026-11-25T10:00:00Z",
      "updatedAt": null
    }
  ],
  "message": "Operation completed successfully.",
  "statusCode": 200
}
```

---

### 2. إنشاء بانر ترويجي جديد (Create Banner)
- **Method:** `POST`
- **URL:** `/api/v1/admin/banners`
- **الصلاحية المطلوبة:** `BannersAdd` (`2302`)
- **Body Schema (JSON):**
```json
{
  "title": "عرض الجمعة البيضاء على جميع مسارات البرمجة",
  "imageName": "white-friday.webp",
  "isActive": true
}
```

#### حقول الطلب وقواعد التحقق (Validation Rules):
- `title` *(إجباري - string)*: عنوان البانر بحد أقصى 200 حرف.
- `imageName` *(إجباري - string)*: اسم ملف الصورة المرفوع مسبقاً عبر خدمة رفع الملفات (بحد أقصى 500 حرف).
- `isActive` *(اختياري - bool)*: حالة التفعيل الفورية (القيمة الافتراضية `true`).

#### الاستجابة (Response 201 Created):
تعيد كائن البانر الجديد `BannerDto` كاملاً شاملاً المعرف الجديد `id` وتاريخ الإنشاء.

---

### 3. تعديل بيانات بانر (Update Banner)
- **Method:** `PUT`
- **URL:** `/api/v1/admin/banners/{id}`
- **الصلاحية المطلوبة:** `BannersUpdate` (`2303`)
- **Path Parameters:**
  - `id` (Guid): معرّف البانر المراد تعديله.
- **Body Schema (JSON):**
```json
{
  "title": "عرض معدل: خصم 60% على الباقة السنوية",
  "imageName": "annual-plan-60.webp",
  "isActive": true
}
```

#### الاستجابة (Response 200 OK):
تعيد كائن `BannerDto` المحدث. وفي حال عدم وجود المعرف، تعيد الخطأ `404 Not Found`.

---

### 4. تبديل حالة التفعيل/التعطيل بنقرة واحدة (Toggle Banner Status)
يسمح لمسؤول النظام بتفعيل أو إيقاف إعلان بنقرة واحدة سريعة (Switch/Toggle button) دون الحاجة لإعادة إرسال كامل البيانات.

- **Method:** `POST`
- **URL:** `/api/v1/admin/banners/{id}/toggle-status`
- **الصلاحية المطلوبة:** `BannersUpdate` (`2303`)
- **Body:** فارغ `{}`
- **الاستجابة (Response 200 OK):**
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": false,
  "message": "Operation completed successfully.",
  "statusCode": 200
}
```
> القيمة المعادة في `data` هي الحالة الجديدة للبانر (`true` إذا تم تفعيله، أو `false` إذا تم إيقافه).

---

### 5. حذف البانر نهائياً (Hard Delete Banner)
يقوم بعملية **حذف فيزيائي نهائي (Hard Delete)** لسجل البانر من قاعدة البيانات مباشرة.

- **Method:** `DELETE`
- **URL:** `/api/v1/admin/banners/{id}`
- **الصلاحية المطلوبة:** `BannersDelete` (`2304`)
- **Path Parameters:**
  - `id` (Guid): معرّف البانر المطلوب حذفه نهائياً.
- **الاستجابة (Response 200 OK):**
```json
{
  "success": true,
  "isSuccess": true,
  "errors": {},
  "data": true,
  "message": "Banner permanently deleted successfully",
  "statusCode": 200
}
```

---

## 6) خطوات عمل وتوصيات الواجهة الأمامية (Frontend Integration Guide)

1. **طريقة رفع وعرض الصور:**
   - يرفع مطور الفرونت الصورة أولاً عبر خدمة رفع الملفات (Upload File API) ويستلم اسم الملف الناتج `imageName` (مثل `banner-ad-2026.webp`).
   - يُرسل الـ `imageName` مع العنوان `title` وحالة التفعيل `isActive` إلى مسار إنشاء أو تعديل البانر.
   - في واجهة الزائر والتطبيق: يتم جلب البانرات عبر `GET /api/v1/banners`، وتُبنى روابط الصور بربط مسار وسائط السيرفر الأساسي مع `imageName`:
     ```typescript
     const imageUrl = `${BASE_MEDIA_URL}/${banner.imageName}`;
     ```

2. **الترتيب والعرض (Display & Ordering):**
   - السيرفر يقوم بفرز الإعلانات تلقائياً من الأحدث إلى الأقدم استناداً إلى `CreatedAt`.
   - يمكن للواجهة الأمامية عرض البانرات مباشرة في سلايدر (Carousel / Swiper) أو شريط ترويجي بالصفحة الرئيسية.

3. **التحكم بالظهور والحذف:**
   - يتم التحكم في إظهار أو إخفاء البانر عبر مفتاح التفعيل السريع (Toggle Status) دون الحاجة لتواريخ بداية ونهاية.
   - الحذف يقوم بإزالة السجل نهائياً من قاعدة البيانات فوراً.
