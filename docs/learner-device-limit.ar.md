# Learner Device Limit API — دليل الفرونت والموبايل بالعربي

التاريخ: 2026-11-23
الموديول: قيد الأجهزة (2 أجهزة) للمتعلم اللي عنده اشتراك نشط في أي فئة — عبر هيدر `X-Device-Id`

---

## 1) الفكرة في سطرين

- أي **متعلم عنده اشتراك نشط** دلوقتي مسموح له بـ **جهازين مسجلين كحد أقصى**.
- الجهاز بيتعرّف عليه بـ **GUID** بيولّده التطبيق **مرة واحدة** ويخزنه على الجهاز نفسه، وبيتبعت في كل login وكل refresh في هيدر اسمه `X-Device-Id`.

الحد (2) **ثابت في الكود** — مش موجود في خطط الاشتراك ولا في إعدادات الأدمن، فمفيش طريقة لتغييره من غير تعديل كود.

---

## 2) القاعدة الكبيرة — 3 نقاط تحكم

| النقطة | وظيفتها | مين بيتأثر |
|---|---|---|
| **Login** | التسجيل + السقف: أول جهازين بيتسجلوا، التالت بيترفض | متعلم عنده اشتراك نشط |
| **Refresh** | بوابة استمرارية (فحص بس، من غير تسجيل جديد): الجلسة لازم تكون لجهاز مسجل ونشط | متعلم عنده اشتراك نشط |
| **تفعيل الاشتراك** | تصفير كل الجلسات على كل الأجهزة لما الحساب يتحول من "غير نشط" لـ "نشط" | أي متعلم بيفعّل اشتراك |

> **غير المشتركين:** الـ login والـ refresh بيمشوا عادي بدون أي فحص أو تسجيل — القيد ميزة مرتبطة بالاشتراك النشط، ومش بيتفعّل غير لما يكون في اشتراك سارٍ.

---

## 3) توليد وحفظ الـ Device ID (إلزامي للويب والموبايل)

### القواعد الذهبية

1. **اتولد مرة واحدة** عند أول تشغيل/أول زيارة، واتخزن بشكل دايم.
2. ** يتفضل ثابت** مهما دخلت وخرجت — الـ logout **مش** بيمسحه ولا بيولّد واحد جديد.
3. **متبدلهوش أبدًا** بشكل تلقائي. لو التخزين اتمسح (إعادة تثبيت / مسح بيانات / incognito) والجهاز ولّد ID جديد — السيرفر هيعتبره **جهاز جديد** وياخد مكان من الـ 2.
4. نفس الجهاز اللي عليه أكتر من حساب: عادي جدًا يستخدم نفس الـ GUID ليهم كلهم — الربط بالحساب بيحصل في السيرفر.
5. الـ GUID بصيغة UUID القياسية، مثال: `11111111-2222-4333-8444-555555555555`.

### الويب (JavaScript)

```js
function getDeviceId() {
  const KEY = 'lms-device-id';
  let id = localStorage.getItem(KEY);
  if (!id) {
    id = (crypto.randomUUID && crypto.randomUUID()) ||
      'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, c => {
        const r = (Math.random() * 16) | 0;
        const v = c === 'x' ? r : (r & 0x3) | 0x8;
        return v.toString(16);
      });
    localStorage.setItem(KEY, id);
  }
  return id;
}

// في كل login وكل refresh:
fetch('/api/v1/authentication/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json', 'X-Device-Id': getDeviceId() },
  body: JSON.stringify({ email, password })
});
```

### الموبايل

- **Android:** `UUID.randomUUID().toString()` → `EncryptedSharedPreferences` (مفضّل) أو `SharedPreferences`.
- **iOS:** `UUID().uuidString.lowercased()` → `Keychain` (مفضّل) أو `UserDefaults`.
- اتأكد إن القيمة نفسها هي اللي بتتبعت في login **و** refresh.

---

## 4) Login

`POST /api/v1/authentication/login`

**Headers:**

| Header | إلزامي | ملاحظات |
|---|---|---|
| `Content-Type` | نعم | `application/json` |
| `X-Device-Id` | **دائمًا ابعته** | إلزامي فعليًا لما يكون للمتعلم اشتراك نشط؛ بيتجاهله السيرفر لو مفيش اشتراك. |
| `X-Device-Name` | اختياري | اسم وصفي للجهاز (مثل: "Mohamed's iPhone 15" أو "Work Chrome") بحد أقصى 255 حرفًا. |
| `X-Device-Type` | اختياري | نوع الجهاز (مثل: "Mobile" أو "Web") بحد أقصى 50 حرفًا. إذا لم يُرسل، يتم استنتاجه تلقائيًا من `User-Agent`. |

**Body:**

```json
{ "email": "mariam@gmail.com", "password": "********" }
```

> الهيدر **مش** جزء من الـ body — لو حقنته في الـ JSON السيرفر مش هيقراه.

**السلوك حسب الحالة:**

| الحالة | النتيجة |
|---|---|
| مشترك + جهاز مسجل ونشط | ✅ 200، وبيتحدث "آخر ظهور" بتاع الجهاز |
| مشترك + جهاز جديد وفيه مكان فاضي (0 أو 1 جهاز نشط) | ✅ 200 والجهاز بيتسجل |
| مشترك + جهاز جديد والأماكن مليانة (2 جهاز نشط) | ❌ 403 `DeviceLimitReached` |
| مشترك + بدون هيدر | ❌ 400 `DeviceIdRequired` |
| هيدر بصيغة مش GUID | ❌ 400 `DeviceIdInvalid` |
| غير مشترك | ✅ 200 عادي — الهيدر بيتجاهل تمامًا |

**مثال رفض:**

```json
{
  "success": false,
  "isSuccess": false,
  "errors": {},
  "data": null,
  "message": "Sign-in was refused because this account is already active on the maximum of 2 devices. Use one of the registered devices, or contact support to replace a device.",
  "statusCode": 403
}
```

> **ملاحظة للفرونت:** جهاز الشراء نفسه هيتطرد بعد نجاح الاشتراك (شوف القسم 6) — ده متوقع مش خطأ.

---

## 5) Refresh

`POST /api/v1/authentication/refresh-token`

**Headers:** نفس قاعدة الـ login — ابعت `X-Device-Id` **دائمًا** (إجباري لما يكون في اشتراك نشط)، بالإضافة إلى إمكانية إرسال `X-Device-Name` و `X-Device-Type` لتحديث بيانات الجهاز في كل طلب refresh.

**Body:**

```json
{ "refreshToken": "..." }
```

| الحالة | النتيجة |
|---|---|
| مشترك + جهاز مسجل ونشط | ✅ 200 + توكنات جديدة، وبيتحدث آخر ظهور |
| مشترك + جهاز مش مسجل (اتشال من الأدمن) | ❌ 403 `DeviceNotRegistered` **والتوكن المقدم بيتبطل من السيرفر** |
| مشترك + جهاز مسجل لكن خامل أكتر من النافذة والأماكن مليانة | ❌ 403 `DeviceLimitReached` والتوكن بيتبطل |
| مشترك + بدون هيدر | ❌ 400 `DeviceIdRequired` (التوكن **مش** بيتبطل — ممكن يعيد المحاولة بالهيدر) |
| توكن ملغي/منتهي/غير معروف | ❌ 401 |

> **مهم:** الـ refresh **مش** بيسجل أجهزة جديدة أبدًا. جهاز الأدمن شاله أو عدّى مدة الخمول بدون دخول مايقدرش "يرجع" عن طريق refresh — لازم يعمل login من جديد (وهنا يخضع للسقف).

**عند استلام 403 في الـ refresh:** امسح التوكنات المحلية ووجّه المستخدم لشاشة الدخول.

---

## 6) تفعيل اشتراك جديد — كل الجلسات بتتصفّر

`POST /api/v1/learner/subscriptions/subscribe` — Body: `{ "planId": "..." }`

| السيناريو | السلوك |
|---|---|
| **أول اشتراك** (أو تجديد بعد انقطاع) والحساب كان **غير نشط** | ✅ العملية تنجح عادي، **وبعدها فورًا كل الجلسات على كل الأجهزة بتتبطل** (access + refresh) |
| **تمديد وهو نشط أصلًا** | ✅ تنجح و**مفيش تصفير** — الجلسات شغالة زي ما هي |

**السبب:** المتعلم كان مسموح له يدخل من عدد غير محدود من الأجهزة وهو غير مشترك. لو الجلسات دي عاشت بعد الاشتراك، القيد الجديد مش هيتطبق عليها. التصفير بيجبر كل جهاز يعمل login من جديد — ووقتها الـ 2 أجهزة بيتطبقوا من الصفر.

**اللي التطبيق لازم يعمله بعد نجاح الاشتراك (رد 200/201):**

1. اعتبر الجلسة الحالية منتهية (متستناش الـ 401 لو عايز تجربة أنضف).
2. اعمل logout محلي (امسح التوكنات).
3. وجّه المستخدم لشاشة الدخول.
4. الدخول الجديد هيرجع عادي، والجهاز الحالي هيتسجل ضمن الـ 2.

> **مصيدة شائعة:** متخليش التطبيق يفترض إنه "لسه مسجل دخول" بعد الاشتراك. أول طلب توكنه هيرجع 401، والـ refresh هيرجع 401 كمان (التوكن ملغي). ده سلوك مقصود وليس عطل.

---

## 7) Logout

`POST /api/v1/authentication/logout` (محتاج توكن)

- الـ logout **بيقتل الجلسة بس** — **مش بيفرّغ مكان الجهاز**.
- الجهاز بيتشال من الحسبة بطريقتين فقط:
  - **خمول:** عدّت النافذة المحددة (افتراضيًا 30 يوم) من غير أي login/refresh من الجهاز.
  - **أدمن:** شال الجهاز يدويًا من لوحة الأدمن.

---

## 8) سيناريوهات كاملة خطوة بخطوة

### السيناريو A — أول استخدام ثم اشتراك

1. المستخدم يدخل (غير مشترك) — الهيدر بيتبعت بس السيرفر بيتجاهله. ✅ 200
2. المستخدم يفتح نفس الحساب على جهازين/ثلاثة — كله بيدخل عادي. ✅ (لسه مفيش قيد)
3. المستخدم يشترك من جهاز واحد. ✅
4. السيرفر يصفّر كل الجلسات — كل الأجهزة عليها توكنات ميتة.
5. كل جهاز يعمل login من جديد — أول جهازين ✅، والتالت ❌ 403 `DeviceLimitReached`.

### السيناريو B — جهاز تالت والحساب مشترك

1. جهازين مسجلين ونشطين.
2. محاولة دخول من جهاز ثالث بهيدر GUID جديد. ❌ 403 `DeviceLimitReached`.
3. الحل: يستخدم واحد من الجهازين، أو يستنى نافذة الخمول، أو الأدمن يشيل جهاز.

### السيناريو C — استبدال جهاز

1. الأدمن يشيل جهاز من لوحة الأدمن (أو يعدّي 30 يوم بدون استخدام).
2. الجهاز القديم لو حاول يعمل refresh → ❌ 403 `DeviceNotRegistered` (جلسته تموت).
3. الجهاز/الجهاز الجديد يعمل login → ✅ المكان الفاضي بيتملى.

### السيناريو D — انتهاء الاشتراك ثم التجديد

1. الاشتراك ينتهي (EndsAtUtc عدّى).
2. القيد يختفي: المستخدم يدخل من أي عدد أجهزة بدون هيدر فعليًا. ✅
3. يجدّد الاشتراك → الاشتراك الجديد بيعتبر "تحول من غير نشط لنشط" → **كل الجلسات تتصفّر**.
4. كل جهاز يعمل login من جديد — 2 أجهزة بحد أقصى.

---

## 9) شكل الأخطاء الموحّد

كل الأخطاء بترجع بنفس الـ envelope:

```json
{
  "success": false,
  "isSuccess": false,
  "errors": {},
  "data": null,
  "message": "…",
  "statusCode": 403
}
```

- `message` هي الرسالة اللي تعرضها للمستخدم.
- رسائل الـ API إنجليزي حاليًا (المنصة English-only في الموارد).

### جدول أكواد الحالة

| الكود | متى | إجراء التطبيق |
|---|---|---|
| `400 DeviceIdRequired` | مشترك وبيحاول login/refresh بدون هيدر | ابعت الهيدر من التخزين الدائم |
| `400 DeviceIdInvalid` | الهيدر مش GUID صالح | راجع دالة توليد/قراءة الـ ID |
| `403 DeviceLimitReached` | الأماكن (2) مليانة | اعرض رسالة "الجهاز غير مسموح" — الحل استبدال جهاز من الدعم/الأدمن |
| `403 DeviceNotRegistered` (في refresh فقط) | الجهاز اتشال/مش معروف | امسح الجلسة ووجّه لشاشة الدخول |
| `401` | توكن ملغي/منتهي — **بما فيها بعد تفعيل اشتراك** | امسح الجلسة واعمل login من جديد |

---

## 10) للمرجعية — Admin Endpoints (للأدمن فقط)

كلها تحت `/api/v1/admin` ومحتاجة صلاحيات الأدمن:

### جدول الـ Endpoints

| Endpoint | الصلاحية المطلوبة | الوظيفة |
|---|---|---|
| `GET /settings/learner-device-policy` | `LearnerDevicesRead` (2001) | قراءة نافذة الخمول الحالية بالـ أيام (`inactivityDays`) |
| `PUT /settings/learner-device-policy` | `LearnerDevicesUpdate` (2003) | تعديل `inactivityDays` من 1 إلى 365 يومًا |
| `GET /learners/{learnerId}/devices` | `LearnerDevicesRead` (2001) | جلب قائمة أجهزة متعلم محدد مع نافذة الخمول وحالة كل جهاز |
| `GET /learners/{learnerId}/devices/{deviceId}` | `LearnerDevicesRead` (2001) | جلب بيانات جهاز محدد لمتعلم معين |
| `DELETE /learners/{learnerId}/devices/{deviceId}` | `LearnerDevicesDelete` (2004) | حذف جهاز محدد لمتعلم وتفريغ مكانه فورًا |
| `DELETE /learners/{learnerId}/devices` | `LearnerDevicesDelete` (2004) | تصفير كافة الأجهزة المسجلة للمتعلم |
| `GET /devices` | `LearnerDevicesRead` (2001) | جلب كافة أجهزة المتعلمين في النظام مع ترقيم صفحات (Pagination) ودعم البحث وفلترة المتعلم |
| `GET /devices/{id}` | `LearnerDevicesRead` (2001) | جلب بيانات جهاز محدد بالمعرف العام `id` |

### معاملات الاستعلام (Query Parameters) لـ `GET /api/v1/admin/devices`

| المعامل | النوع | افتراضي | الوصف |
|---|---|---|---|
| `pageNumber` | int | 1 | رقم الصفحة |
| `pageSize` | int | 10 | عدد العناصر في الصفحة (الحد الأقصى 50) |
| `search` | string | null | بحث نصي في (اسم الجهاز `deviceName` أو مفتاحه `deviceKey` أو إيميل المتعلم `learnerEmail` أو اسمه `learnerFullName`) |
| `learnerId` | Guid? | null | فلترة أجهزة متعلم محدد فقط |

---

### تفاصيل حقول الجهاز (`LearnerDeviceDto`)

كل كائن جهاز يرجع بالبيانات التالية:

| الحقل | النوع | الوصف |
|---|---|---|
| `id` | `Guid` | المعرف الفريد لسجل الجهاز في قاعدة البيانات |
| `learnerId` | `Guid` | معرف المتعلم صاحب الجهاز |
| `learnerEmail` | `string` | البريد الإلكتروني للمتعلم |
| `learnerFullName` | `string` | الاسم الكامل للمتعلم |
| `deviceKey` | `string` | معرّف الجهاز المرسل في `X-Device-Id` (GUID) |
| `deviceName` | `string?` | اسم الجهاز (مثل: "Mohamed's iPhone 15" أو "Office Chrome") |
| `deviceType` | `string` | نوع الجهاز: `"Mobile"` أو `"Web"` (يُستخرج من الهيدر أو يُستنتج من `User-Agent`) |
| `isMobile` | `bool` | هل الجهاز هاتف محمول / لوحي (`true` للموبايل، `false` للويب والديسكتوب) |
| `firstSeenAt` | `DateTime` | تاريخ أول تسجيل واستخدام لهذا الجهاز |
| `lastSeenAt` | `DateTime` | تاريخ آخر ظهور أو نشاط (Login / Refresh) |
| `isActiveNow` | `bool` | هل الجهاز نشط حالياً وضمن نافذة الخمول ويحتسب ضمن حد الجهازين |

---

### أمثلة الردود (Response Examples)

#### 1) مثال `GET /api/v1/admin/learners/{learnerId}/devices`

```json
{
  "success": true,
  "message": "Learner devices retrieved successfully",
  "data": {
    "inactivityDays": 30,
    "devices": [
      {
        "id": "e2a144e5-4a6c-48be-8f3b-6bcfc70f38b2",
        "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "learnerEmail": "mariam@gmail.com",
        "learnerFullName": "Mariam Ahmed",
        "deviceKey": "11111111-2222-4333-8444-555555555555",
        "deviceName": "Mariam's iPhone 15 Pro",
        "deviceType": "Mobile",
        "isMobile": true,
        "firstSeenAt": "2026-11-23T10:00:00",
        "lastSeenAt": "2026-11-25T14:30:00",
        "isActiveNow": true
      },
      {
        "id": "b3f944d1-5c8e-4a7f-9b2c-7befe81f49a1",
        "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "learnerEmail": "mariam@gmail.com",
        "learnerFullName": "Mariam Ahmed",
        "deviceKey": "22222222-3333-4444-5555-666666666666",
        "deviceName": "Chrome on Windows",
        "deviceType": "Web",
        "isMobile": false,
        "firstSeenAt": "2026-10-15T08:00:00",
        "lastSeenAt": "2026-10-20T12:00:00",
        "isActiveNow": false
      }
    ]
  },
  "statusCode": 200
}
```

#### 2) مثال `GET /api/v1/admin/devices/{id}` أو `GET /api/v1/admin/learners/{learnerId}/devices/{deviceId}`

```json
{
  "success": true,
  "data": {
    "id": "e2a144e5-4a6c-48be-8f3b-6bcfc70f38b2",
    "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "learnerEmail": "mariam@gmail.com",
    "learnerFullName": "Mariam Ahmed",
    "deviceKey": "11111111-2222-4333-8444-555555555555",
    "deviceName": "Mariam's iPhone 15 Pro",
    "deviceType": "Mobile",
    "isMobile": true,
    "firstSeenAt": "2026-11-23T10:00:00",
    "lastSeenAt": "2026-11-25T14:30:00",
    "isActiveNow": true
  },
  "statusCode": 200
}
```

#### 3) مثال `GET /api/v1/admin/devices?pageNumber=1&pageSize=10`

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "e2a144e5-4a6c-48be-8f3b-6bcfc70f38b2",
        "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "learnerEmail": "mariam@gmail.com",
        "learnerFullName": "Mariam Ahmed",
        "deviceKey": "11111111-2222-4333-8444-555555555555",
        "deviceName": "Mariam's iPhone 15 Pro",
        "deviceType": "Mobile",
        "isMobile": true,
        "firstSeenAt": "2026-11-23T10:00:00",
        "lastSeenAt": "2026-11-25T14:30:00",
        "isActiveNow": true
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalCount": 1,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  },
  "statusCode": 200
}
```

- `isActiveNow = false` معناها الجهاز خارج الحسبة حاليًا (خمول) — ممكن يتسجل من جديد في أول login إذا فيه مكان.
- التواريخ في ردود الأدمن (GET) بترجع **محلية بدون offset** حسب هيدر `X-TimeZone-Id` (أو `timezoneid`) — زي باقي الـ API. اعرضها مباشرة من غير إضافة `Z`.

---

## 11) مصائد لازم كل فريق يعرفها

- ❌ **متولّدش Device ID جديد في كل login** — كل دخول هياخد مكان جديد والفلتر هيتقفل بسرعة غلط.
- ❌ **متولّدش ID جديد بعد logout** — الـ logout مش بيفرّغ المكان.
- ❌ **متبعتش هيدر مختلف بين login و refresh** — لازم نفس الـ GUID من نفس التخزين.
- ❌ **متخلیش التطبيق يكمل "مسجل دخول" بعد رسالة نجاح الاشتراك** — الجلسات بتتصفّر وتوقع 401.
- ⚠️ **الويب:** مسح الـ localStorage (أو وضع incognito) = جهاز جديد من رؤية السيرفر. مسح بيانات الموقع من تاب واحد يأثر على كل التابات (نفس الـ origin).
- ⚠️ **الموبايل:** إعادة التثبيت أو مسح بيانات التطبيق = ID جديد = جهاز جديد. ساعة ما الحد يتملى، الطريق الوحيد: نافذة الخمول أو الأدمن.
- ⚠️ الـ `403` مش دايمًا "جهاز زيادة" — في فرق بين `DeviceLimitReached` (الأماكن مليانة) و`DeviceNotRegistered` (الجهاز اتشال وده في refresh بس). اقرأ الرسالة/الحالة واتعامل صح.
- ℹ️ الهيدر مالوش أي تأثير على أي endpoint تاني — مطلوب بس في **login** و**refresh**.
- ℹ️ مدرسين/أدمن/زوار: مالهمش علاقة بالقيد — عادي يبعتوا الهيدر أو لأ، بيتجاهل.
- ℹ️ التسجيل (Register) مبياخدش Device ID — المتعلم بيسجل بدون توكنات أصلًا، والـ login هو نقطة الدخول الوحيدة المسقفة.

---

## 12) Checklist نهائي للتطبيق

- [ ] دالة واحدة `getDeviceId()` تولّد مرة واحدة وتخزن دايمًا (localStorage / SharedPreferences / Keychain).
- [ ] الهيدر `X-Device-Id` مبعوت في **login** و**refresh** — بنفس القيمة.
- [ ] عند `403 DeviceLimitReached` → شاشة رسالة واضحة (من غير ما تمسح الجهاز الحالي).
- [ ] عند `403 DeviceNotRegistered` أو `401` → امسح الجلسة → شاشة الدخول.
- [ ] بعد نجاح الاشتراك (200/201) → جلسة جديدة: logout محلي → شاشة الدخول.
- [ ] الـ logout العادي لا يمسح الـ Device ID.
