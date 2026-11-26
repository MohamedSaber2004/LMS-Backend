# دليل واجهة برمجة التطبيقات للكوبونات على خطط الاشتراكات وصلاحيات الإدارة
## (Subscription Coupons & SubAdmin Permissions API Guide)

**التاريخ:** 2026-11-26  
**الموديول:** نظام كوبونات خطط الاشتراكات (Subscription Plans Coupons) وإدارة الصلاحيات للمشرفين (SubAdmins)  
**الجمهور المستهدف:** مطورو الواجهات الأمامية (Frontend Developers - Web Dashboard) ومطورو تطبيقات الهاتف (Flutter / Mobile App Developers).

---

## 1) نظرة عامة وروابط الخدمة (Base URLs)

- **الرابط الأساسي (Base API URL):** `/api/v1`
- **Header التوثيق المطلوب:**
  ```http
  Authorization: Bearer <JWT_ACCESS_TOKEN>
  ```
- **هيكل الاستجابة الموحد (`ApiResponse<T>`):**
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

## 2) نظام الصلاحيات للمشرفين المساعدين (SubAdmin Permissions)

يستطيع الـ **Admin الأساسي (SuperAdmin)** منح أو سحب الصلاحيات من أي حساب مسجل بنوع **SubAdmin**، بما في ذلك صلاحيات إدارة الكوبونات.

### أكواد الصلاحيات الخاصة بالكوبونات:

| كود الصلاحية (Code) | اسم الصلاحية (Name) | الوصف | العمليات المسموحة |
|:---:|:---:|---|---|
| **`2401`** | `CouponsRead` | عرض الكوبونات وتفاصيلها وسجل استخداماتها | `GET /api/v1/admin/coupons`<br>`GET /api/v1/admin/coupons/{id}` |
| **`2402`** | `CouponsAdd` | إنشاء كوبونات جديدة | `POST /api/v1/admin/coupons` |
| **`2403`** | `CouponsUpdate` | تعديل الكوبونات وتفعيلها/تعطيلها | `PUT /api/v1/admin/coupons/{id}` |
| **`2404`** | `CouponsDelete` | حذف الكوبونات (حذف مرن Soft Delete) | `DELETE /api/v1/admin/coupons/{id}` |

### كيفية منح الصلاحيات للـ SubAdmin من لوحة الإدارة:
يقوم الأدمن بإرسال مصفوفة الأكواد المطلوبة للمستخدم:
- **المسار:** `PUT /api/v1/admin/permissions/users/{subAdminUserId}`
- **صلاحية الـ Endpoint:** `PermissionsUpdate` (كود `203`) أو SuperAdmin.
- **الـ Request Body:**
  ```json
  {
    "permissionCodes": [2401, 2402, 2403, 2404]
  }
  ```
- **ملاحظة:** إرسال مصفوفة فارغة `[]` يلغي جميع الصلاحيات عن هذا الـ SubAdmin.

---

## 3) دليل لوحة تحكم الإدارة (Admin & SubAdmin Dashboard)

مسار التحكم بالكوبونات الأساسي: `/api/v1/admin/coupons`

### أنواع الخصم (`DiscountType` Enum):
- `1` = `Percentage` (نسبة مئوية، مثلاً 10% إلى 100%).
- `2` = `FixedAmount` (مبلغ مالي ثابت يتم خصمه من سعر الخطة).

---

### 1. جلب قائمة الكوبونات (Get All Coupons - Paged)
استعراض الكوبونات مع ميزات البحث والفلترة والـ Pagination.

- **Method:** `GET`
- **Route:** `/api/v1/admin/coupons`
- **الصلاحية المطلوبة:** `CouponsRead` (`2401`) أو `Admin`.
- **Query Parameters:**
  - `pageNumber` (int, default: 1): رقم الصفحة.
  - `pageSize` (int, default: 10): عدد العناصر بالصفحة.
  - `search` (string, optional): بحث بكود الكوبون (Case-insensitive).
  - `discountType` (int, optional): `1` للنسبة المئوية، `2` للمبلغ الثابت.
  - `isActive` (bool, optional): تصفية حسب النشط (`true`) أو المعطل (`false`).
  - `planId` (Guid, optional): تصفية الكوبونات المخصصة لخطة اشتراك معينة.
  - `isExpired` (bool, optional): تصفية حسب المنتهي (`true`) أو الصالح (`false`).

**مثال استجابة ناجحة (Response 200 OK):**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        "code": "SUMMER50",
        "discountType": 1,
        "discountTypeName": "Percentage",
        "discountValue": 50.0,
        "expiryDateUtc": "2026-12-31T23:59:59Z",
        "isExpired": false,
        "maxUsageCount": 500,
        "usedCount": 42,
        "remainingUsageCount": 458,
        "isActive": true,
        "specificPlanId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
        "specificPlanName": "English Master Subscription",
        "minPlanPrice": 100.0,
        "createdAt": "2026-11-26T10:00:00Z"
      }
    ],
    "pageNumber": 1,
    "totalPages": 5,
    "totalCount": 45,
    "hasPreviousPage": false,
    "hasNextPage": true
  },
  "message": "Coupons retrieved successfully.",
  "statusCode": 200
}
```

---

### 2. جلب تفاصيل الكوبون مع سجل استخداماته (Get Coupon By ID)
يعرض تفاصيل الكوبون بالإضافة إلى الطلاب الذين استخدموه، المبالغ قبل وبعد الخصم، والتواريخ.

- **Method:** `GET`
- **Route:** `/api/v1/admin/coupons/{id}`
- **الصلاحية المطلوبة:** `CouponsRead` (`2401`) أو `Admin`.

**مثال استجابة ناجحة (Response 200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "code": "SUMMER50",
    "discountType": 1,
    "discountTypeName": "Percentage",
    "discountValue": 50.0,
    "expiryDateUtc": "2026-12-31T23:59:59Z",
    "isExpired": false,
    "maxUsageCount": 500,
    "usedCount": 1,
    "isActive": true,
    "specificPlanId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
    "specificPlanName": "English Master Subscription",
    "minPlanPrice": 100.0,
    "createdByUserId": "a5d098bf-cf0d-4009-8b01-f2f2be5211ea",
    "createdByUserName": "Admin Sarah",
    "createdAt": "2026-11-26T10:00:00Z",
    "usages": [
      {
        "id": "89b9d311-df42-4f01-b845-a4b8f5ee0223",
        "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "learnerName": "Ahmed Mohamed",
        "planId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
        "planName": "English Master Subscription",
        "discountApplied": 100.0,
        "originalPrice": 200.0,
        "finalPrice": 100.0,
        "usedAtUtc": "2026-11-26T11:20:00Z"
      }
    ]
  },
  "message": "Coupon details retrieved successfully.",
  "statusCode": 200
}
```

---

### 3. إنشاء كوبون جديد (Create Coupon)
- **Method:** `POST`
- **Route:** `/api/v1/admin/coupons`
- **الصلاحية المطلوبة:** `CouponsAdd` (`2402`) أو `Admin`.
- **Request Body:**
```json
{
  "code": "WELCOME20",
  "discountType": 1,
  "discountValue": 20.0,
  "expiryDateUtc": "2026-12-31T23:59:59Z",
  "maxUsageCount": 100,
  "specificPlanId": null,
  "minPlanPrice": 50.0,
  "isActive": true
}
```

#### ملاحظات هامة للـ Validation:
1. `code`: إلزامي، من 3 إلى 50 حرف ورقم، لا يحتوي مسافات، ويجب أن يكون غير مكرر.
2. `discountType`: إما `1` (نسبة مئوية) أو `2` (مبلغ ثابت).
3. `discountValue`: أكبر من 0. وإذا كان النوع `1` (نسبة مئوية) يجب ألا تتجاوز 100%.
4. `specificPlanId`: إذا وُضع `null`، يعمل الكوبون على **جميع** خطط الاشتراكات. إذا وُضع معرف خطة معينة، ينطبق فقط عليها.
5. `expiryDateUtc`: اختياري، وإذا وُجد يجب أن يكون تاريخاً مستقبلياً.
6. `maxUsageCount`: اختياري، وإذا وُجد يجب أن يكون 1 على الأقل.

---

### 4. تعديل كوبون (Update Coupon)
- **Method:** `PUT`
- **Route:** `/api/v1/admin/coupons/{id}`
- **الصلاحية المطلوبة:** `CouponsUpdate` (`2403`) أو `Admin`.
- **Request Body:**
```json
{
  "code": "WELCOME25",
  "discountType": 1,
  "discountValue": 25.0,
  "expiryDateUtc": "2027-01-31T23:59:59Z",
  "maxUsageCount": 200,
  "specificPlanId": null,
  "minPlanPrice": 50.0,
  "isActive": true
}
```

---

### 5. حذف كوبون (Delete Coupon)
يقوم بالحذف المرن (Soft Delete) بحيث يتم الحفاظ على سجلات الاستخدامات السابقة للتقارير والماليات مع منع استخدامه مجدداً.

- **Method:** `DELETE`
- **Route:** `/api/v1/admin/coupons/{id}`
- **الصلاحية المطلوبة:** `CouponsDelete` (`2404`) أو `Admin`.

---

## 4) دليل تطبيق فلاتر وموقع الطلاب (Flutter & Learner App)

عندما يكون الطالب في شاشة تفاصيل خطة الاشتراك ويريد إدخال كوبون خصم قبل إتمام عملية الاشتراك:

```
[ شاشة الاشتراك في الباقة ]
- سعر الباقة: 200 ج.م
- حقل إدخال الكوبون: [ DISCOUNT20 ]  --> زر [ تطبيق / Apply ]
  -> استدعاء endpoint التحقق (Validate Coupon)
  -> إظهار الخصم: -40 ج.م
  -> الإجمالي بعد الخصم: 160 ج.م
- زر [ تأكيد الاشتراك والاشتراك الآن ]
  -> استدعاء endpoint الاشتراك مع إرسال couponCode
```

---

### 1. التحقق من صلاحية الكوبون وحساب السعر (Validate Coupon)
يُستخدم فور ضغط الطالب على زر "تطبيق الكوبون" لمعرفة هل الكوبون سليم وكم سيكون الخصم والسعر النهائي دون تنفيذ الاشتراك الفعلي.

- **Method:** `GET` أو `POST` (كلاهما مدعوم لنفس العملية)
- **Route (GET):**  
  `/api/v1/learner/subscriptions/validate-coupon?planId={planId}&couponCode={code}`
- **Route (POST):**  
  `/api/v1/learner/subscriptions/validate-coupon`
- **Headers:** `Authorization: Bearer <TOKEN>`

**Request Body في حالة استخدام POST:**
```json
{
  "planId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
  "couponCode": "DISCOUNT20"
}
```

#### الاستجابة الناجحة عند صحة الكوبون (Response 200 OK):
```json
{
  "success": true,
  "data": {
    "isValid": true,
    "couponCode": "DISCOUNT20",
    "originalPrice": 200.0,
    "discountType": 1,
    "discountTypeName": "Percentage",
    "discountValue": 20.0,
    "discountAmount": 40.0,
    "finalPrice": 160.0,
    "message": "Coupon applied successfully"
  },
  "message": "Coupon validated successfully.",
  "statusCode": 200
}
```

#### الاستجابة عندما يكون الكوبون غير صالح أو منتهي أو لا ينطبق:
> **ملاحظة هامة لمطوري فلاتر:** يرجع الـ Status Code هو `200` مع `"isValid": false` والرسالة التوضيحية داخل الحقل `message`، لسهولة عرضها مباشرة في واجهة المستخدم بلون أحمر دون الحاجة للتعامل مع Exception.

```json
{
  "success": true,
  "data": {
    "isValid": false,
    "couponCode": "EXPIRED10",
    "originalPrice": 200.0,
    "discountType": null,
    "discountTypeName": null,
    "discountValue": 0.0,
    "discountAmount": 0.0,
    "finalPrice": 200.0,
    "message": "Coupon has expired"
  },
  "message": "Coupon is invalid or cannot be applied.",
  "statusCode": 200
}
```

الحالات الممكنة لحقل `message` عند عدم صلاحية الكوبون:
- `Coupon code does not exist.` (الكود غير موجود).
- `Coupon is currently inactive.` (الكوبون معطل من الإدارة).
- `Coupon has expired.` (الكوبون انتهت صلاحيته).
- `Coupon usage limit has been reached.` (تم استنفاد الحد الأقصى لاستخدام الكوبون).
- `This coupon is not valid for this subscription plan.` (الكوبون مخصص لخطة أخرى).
- `Plan price does not meet the minimum requirement for this coupon.` (سعر الخطة أقل من الحد الأدنى لتفعيل الكوبون).

---

### 2. الاشتراك الفعلي في الخطة مع تطبيق الكوبون (Subscribe to Plan)

عند تأكيد الطالب لعملية الاشتراك:
- **Method:** `POST`
- **Route:** `/api/v1/learner/subscriptions/subscribe`
- **Headers:** `Authorization: Bearer <TOKEN>`
- **Request Body:**
```json
{
  "planId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
  "couponCode": "DISCOUNT20" 
}
```
> حقل `couponCode` هو **اختياري** (`optional`)؛ إذا لم يُدخل الطالب كوبون يتم إرسال `null` أو تجاوزه، وسيتم الاشتراك بالسعر الكامل للخطة كما هو معتاد.

**الاستجابة الناجحة (Response 200 OK أو 201 Created):**
```json
{
  "success": true,
  "data": {
    "id": "e2a1b94c-882b-4560-911e-012cb593741b",
    "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "planId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
    "planName": "English Master Subscription",
    "categoryId": "2f4007b8-2947-4976-a052-cd120d5351a0",
    "categoryName": "Languages",
    "price": 200.0,
    "durationDays": 30,
    "deviceLimit": 2,
    "includesBooks": true,
    "includesQuizzes": true,
    "includesAiAgent": true,
    "startsAtUtc": "2026-11-26T11:30:00Z",
    "endsAtUtc": "2026-12-26T11:30:00Z",
    "status": 1,
    "statusName": "Active"
  },
  "message": "Subscription activated successfully.",
  "statusCode": 201
}
```

---

## 5) نموذج تطبيق عملي في Flutter (Dart Snippet)

```dart
// 1. Model لكائن فحص الكوبون
class CouponValidationResult {
  final bool isValid;
  final String couponCode;
  final double originalPrice;
  final double discountAmount;
  final double finalPrice;
  final String message;

  CouponValidationResult({
    required this.isValid,
    required this.couponCode,
    required this.originalPrice,
    required this.discountAmount,
    required this.finalPrice,
    required this.message,
  });

  factory CouponValidationResult.fromJson(Map<String, dynamic> json) {
    return CouponValidationResult(
      isValid: json['isValid'] ?? false,
      couponCode: json['couponCode'] ?? '',
      originalPrice: (json['originalPrice'] as num).toDouble(),
      discountAmount: (json['discountAmount'] as num).toDouble(),
      finalPrice: (json['finalPrice'] as num).toDouble(),
      message: json['message'] ?? '',
    );
  }
}

// 2. دالة التحقق من الكوبون في خدمة الاشتراكات
Future<CouponValidationResult?> validateCoupon({
  required String planId,
  required String couponCode,
  required String token,
}) async {
  final url = Uri.parse('https://lms-api.runasp.net/api/v1/learner/subscriptions/validate-coupon');
  
  final response = await http.post(
    url,
    headers: {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer $token',
    },
    body: jsonEncode({
      'planId': planId,
      'couponCode': couponCode.trim(),
    }),
  );

  if (response.statusCode == 200) {
    final responseBody = jsonDecode(response.body);
    if (responseBody['success'] == true) {
      return CouponValidationResult.fromJson(responseBody['data']);
    }
  }
  return null;
}

// 3. دالة الاشتراك الفعلي
Future<bool> subscribeToPlan({
  required String planId,
  String? couponCode,
  required String token,
}) async {
  final url = Uri.parse('https://lms-api.runasp.net/api/v1/learner/subscriptions/subscribe');
  
  final response = await http.post(
    url,
    headers: {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer $token',
    },
    body: jsonEncode({
      'planId': planId,
      'couponCode': couponCode?.trim().isNotEmpty == true ? couponCode!.trim() : null,
    }),
  );

  if (response.statusCode == 200 || response.statusCode == 201) {
    final responseBody = jsonDecode(response.body);
    return responseBody['success'] == true;
  }
  return false;
}
```

---

## 6) إرشادات وتوصيات الواجهة (UI/UX Best Practices)

1. **التعامل مع حالة الأحرف (Case Insensitive):**
   - الكود يتم تحويله تلقائياً في السيرفر إلى أحرف كبيرة (`UPPERCASE`) بدون مسافات، ويُفضل في Flutter و Web عمل `.toUpperCase().trim()` قبل الإرسال.
2. **عرض السعر والشطب (Strikethrough Price):**
   - عند نجاح التحقق من الكوبون، قم بعرض السعر الأصلي مشطوباً `~~200 EGP~~` وبجانبه السعر الجديد `160 EGP` مع إبراز مقدار الخصم باللون الأخضر `وفرت 40 EGP (20%)`.
3. **زر إزالة الكوبون (Remove Coupon):**
   - وفر زراً بجانب الكود المطبق يتيح للطالب إزالة الكوبون والرجوع للسعر الأصلي إذا رغب في ذلك.
4. **أمان الإرسال:**
   - لا تعتمد على الفرونت إند في حساب السعر النهائي المحسوم؛ السيرفر دائماً هو المرجع النهائي الذي يعيد التحقق ويحتسب القيمة الفعلية لحظة تنفيذ الـ `subscribe`.
