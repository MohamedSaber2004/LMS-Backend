# دليل تكامل الإشعارات للفرونت إند والموبايل (SignalR + REST)

> **تنبيه مهم:** واجهة الفرونت إند والموبايل موجودة خارج هذا المستودع (Repo)، ولذلك تحتاج الواجهة إلى إضافة اتصال الـ SignalR واستدعاء نقاط النهاية التالية يدويًا.

---

## 1) البث اللحظي عبر SignalR Hub

- **الرابط (Hub URL):** `/hubs/notifications`
- **المصادقة (Authentication):** مطلوب JWT Token صالح عبر Header `Authorization: Bearer <token>` أو عبر Query String `?access_token=<token>` (مطلوب خصوصًا في اتصالات WebSockets بالمتصفح).
- **ملاحظة وقت الإقفال:** البث اللحظي يعمل أثناء فتح التطبيق واتصاله بالـ Hub. إرسال Push Notifications والتطبيق مغلق (FCM / APNs) غير مشمول في هذا الإصدار.

### الحدث المُستقبل (Server → Client)

- **اسم الحدث (Event Name):** `NotificationReceived`
- **شكل البيانات (Payload — camelCase):**

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "title": "عنوان الإشعار",
  "body": "نص الإشعار",
  "createdAt": "2026-12-01T09:30:00Z"
}
```

> **ملاحظة التوقيت:** حقل `createdAt` في حدث الـ SignalR يُرسل بتوقيت **UTC** (`Z`) حتى يتمكن كل عميل متصل من تحويله إلى منطقته الزمنية المحلية، بينما تواريخ الـ REST API تُعاد بالتوقيت المحلي لطلب المستخدم كباقي الـ endpoints.

### مثال اتصال (JavaScript / TypeScript `@microsoft/signalr`)

```ts
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${API_BASE_URL}/hubs/notifications`, {
    accessTokenFactory: () => getAccessToken(),
  })
  .withAutomaticReconnect()
  .build();

connection.on("NotificationReceived", (payload: {
  id: string;
  title: string;
  body: string;
  createdAt: string;
}) => {
  // تحديث عداد غير المقروء + إضافة الإشعار لقائمة الإشعارات / عرض Toast
  console.log("New notification:", payload);
});

await connection.start();
```

---

## 2) واجهات المستلم (كل الأدوار الأربعة — `[Authorize]`)

Base Route: `/api/v1/notifications`

### أ) جلب صندوق الإشعارات (طلب واحد مجمّع)
`GET /api/v1/notifications?pageNumber=1&pageSize=20&isRead=false` (`isRead` اختياري)

يرجع:
- `unreadCount`: إجمالي عدد الإشعارات غير المقروءة للمستخدم الحالي.
- `items`: كائن `PagginatedResult` يحتوي على `id`, `title`, `body`, `isRead`, `readAt`, `createdAt`.
- `actions`: خريطة بالروابط المتاحة:
  - `markAsRead`: `{ "method": "POST", "url": "/api/v1/notifications/{notificationId}/read" }`
  - `markAllAsRead`: `{ "method": "POST", "url": "/api/v1/notifications/read-all" }`

### ب) تعليم إشعار واحد كمقروء (Idempotent)
`POST /api/v1/notifications/{id}/read`

يرجع: `{ "notificationId": "...", "isRead": true, "readAt": "..." }`

### ج) تعليم كل الإشعارات كمقروءة (Idempotent)
`POST /api/v1/notifications/read-all`

يرجع: `{ "markedCount": 5 }`

---

## 3) واجهات الأدمن / SubAdmin

Base Route: `/api/v1/admin/notifications`

الصلاحيات المطلوبة للـ SubAdmin:
- `NotificationsRead = 2501`
- `NotificationsAdd = 2502`

### أ) إرسال إشعار فوري (`NotificationsAdd = 2502`)
`POST /api/v1/admin/notifications`

```json
{
  "title": "صيانة مجدولة",
  "body": "سيتم تحديث المنصة مساء اليوم.",
  "audience": 0,
  "userIds": null
}
```

قيم `audience` (`NotificationAudience`):
- `0` = `AllUsers` (كل الحسابات النشطة بكل الأدوار)
- `1` = `SubAdmins`
- `2` = `Instructors`
- `3` = `Learners`

- عند ترك `userIds` بقيمة `null` أو مصفوفة فارغة `[]`: يُرسل الإشعار لكل المستخدمين النشطين في الجمهور المختار.
- عند إرسال `userIds`: يُرسل لهؤلاء المستخدمين فقط بعد التحقق من أنهم موجودون ونشطون وينتمون لدور الجمهور المختار.
- لاختيار مستخدمين محددين في شاشة الأدمن، يُستخدم الـ endpoint الموجود: `GET /api/v1/users/pagginated?Role=...` (بصلاحية `UsersRead`).

### ب) سجل الإشعارات المرسلة (`NotificationsRead = 2501`)
`GET /api/v1/admin/notifications?audience=3&search=...&pageNumber=1&pageSize=20`

### ج) تفاصيل إشعار (`NotificationsRead = 2501`)
`GET /api/v1/admin/notifications/{id}` (يرجع إجمالي المستلمين + `readCount` + `unreadCount`).

---

## 4) تسجيل FCM Device Token (من الفرونت والموبايل)

### أ) أثناء تسجيل الدخول (`POST /api/v1/authentication/login`)
يمكن للفرونت/الموبايل إرسال `fcmDeviceToken` و `platform` اختياريًا في body تسجيل الدخول:

```json
{
  "email": "user@example.com",
  "password": "Password123!",
  "fcmDeviceToken": "eXaMpLe_FcM_DeViCe_ToKeN...",
  "platform": 0
}
```

قيم `platform` (`FcmPlatform` enum):
- `0` = `Web`
- `1` = `Android`
- `2` = `Ios`

### ب) عند تحديث التوكن أثناء الجلسة (`POST /api/v1/notifications/device-token`)
للمستخدم المسجل (`[Authorize]`) عند استدعاء `onTokenRefresh` في Firebase SDK:

```json
{
  "fcmDeviceToken": "eXaMpLe_FcM_DeViCe_ToKeN...",
  "platform": 1
}
```

### ج) عند تسجيل الخروج (`POST /api/v1/authentication/logout`)
يمكن إرسال `fcmDeviceToken` اختياريًا لتعطيل التوكن الخاص بهذا الجهاز عند الخروج:

```json
{
  "refreshToken": "...",
  "fcmDeviceToken": "eXaMpLe_FcM_DeViCe_ToKeN..."
}
```

