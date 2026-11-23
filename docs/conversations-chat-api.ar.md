# Conversations / Chat API — دليل الفرونت بالعربي

التاريخ: 2026-11-22
الموديول: شات فردي (One-to-One) بين المتعلم والمدرس — REST + SignalR Hub

---

## 1) معلومات عامة

- **REST Base URL:** `https://lms-api.runasp.net/api/v1`
- **Hub URL:** `https://lms-api.runasp.net/hubs/conversations`
  - المسار ده **مش** تحت `api/v1`. السيرفر بيعتمد عليه بالحرف في قراءة التوكن من الـ query string.
- **الصلاحية:** `Learner` أو `Instructor` معتمد (`IsInstructorApproved=true`).
  - متعلم ↔ مدرس معتمد فقط.
  - أي متعلم نشط يقدر يبدأ محادثة مع أي مدرس نشط، والعكس مسموح به أيضًا داخل نفس القاعدة.
  - مستخدم غير نشط أو محذوف أو مدرس محظور → الطلب بيُرفض.
  - مدرس لسه تحت المراجعة → `403` برسالة `InstructorRegistrationPending`.
- **مفيش `learnerId` ولا `instructorId` في الـ requests.** السيرفر بيجيب المستخدم الحالي من التوكن.
- **شكل الرد الموحّد (REST والـ Hub):**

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

> في الـ Hub مفيش HTTP status لكل invoke؛ اقرأ `success` و `errors` من نفس الشكل. `statusCode` هنا للتوضيح فقط.

- **الـ Enums بتطلع أرقام:**

| Enum | القيم |
|---|---|
| `ConversationType` | Direct=0, Group=1 (المجموعات لسه مش مفعّلة) |
| `MediaKind` | Image=0, Video=1, Audio=2, Document=3 |

- **الباجنيشن:** `pageNumber` (default 1) و `pageSize` (default 20، أقصى 50):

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

- **⚠️ التواريخ في الشات:**
  - التخزين دايمًا **UTC**.
  - **GET فقط** (REST أو Hub) بيرجع التواريخ **وقت محلي بدون offset**، مثال `2026-11-22T12:00:00`. القيمة دي أصلًا محلية؛ اعرضها مباشرة أو بـ `new Date(value)` من غير ما تضيف `Z`.
  - لأي REST GET ابعت `X-TimeZone-Id: Africa/Cairo` أو `timezoneid: Africa/Cairo` في الـ header. الـ response header `timezoneid` بيقولك المنطقة اللي اتستخدمت.
  - لو مش باعت timezone في REST، السيرفر بيستخدم بلد المستخدم أو `Africa/Cairo` كـ fallback.
  - **الأحداث اللحظية وردود POST** (`MessageReceived`, `ConversationUpdated`, `ConversationStarted`, `ReadChanged`، وإرسال/بدء المحادثة وتعليم كمقروء) لسه **UTC صريحة بتنتهي بـ `Z`**، مثال `2026-11-22T10:00:00Z`؛ لأن نفس الرسالة بتوصل لأكتر من مستخدم في مناطق مختلفة. في الفرونت استخدم `new Date(value)` لها، **ومتضيفش `Z` تاني**.

---

## 2) الـ REST Endpoints

> كل الـ GET endpoints تحت بتحوّل التواريخ للمنطقة اللي بتبعت في `X-TimeZone-Id` أو `timezoneid` header. الـ response header `timezoneid` بيرجع المنطقة المستخدمة.

### 2.1) `POST /conversations` — بدء محادثة

**Body:**

| حقل | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `counterpartUserId` | guid | نعم | `ApplicationUser.Id` للطرف التاني (مش `Instructor.Id` ولا `Learner.Id`) |

- العملية **Idempotent**: لو فيه محادثة Direct موجودة بين نفس الطرفين بيرجعها.
- لو المحادثة كانت محذوفة (Soft-deleted) بيرجّعها تاني.
- ممنوع تبدأ محادثة مع نفسك، مع مستخدم غير نشط، أو مع مدرس محظور.
- المحادثة مع مدرس محظور بترجع رسالة فيها وقت انتهاء الحظر بالـ UTC.

```json
POST /api/v1/conversations
Authorization: Bearer <token>
Content-Type: application/json

{
  "counterpartUserId": "2f0d9f7e-6c1a-4a8b-9b2d-7a5e4c3b2a10"
}
```

---

### 2.2) `GET /conversations` — قائمة محادثاتي

**Query:** `pageNumber`, `pageSize` فقط.

- مرتبة بالأحدث نشاطًا أولًا (آخر رسالة، أو تاريخ الإنشاء لو مفيش رسائل).
- `data.items[]` عناصرها `ConversationDto` (تفاصيلها في القسم 4).

---

### 2.3) `GET /conversations/{id}` — محادثة واحدة

- المسار `id` هو `Conversation.Id`.
- غير المشارك → `404` (مش بنأكد وجود المحادثة للأجانب).
- الرد بيحتوي على المشاركين، آخر رسالة، وعدد غير المقروء **للمستخدم الحالي**.

---

### 2.4) `GET /conversations/{id}/messages` — رسائل المحادثة

**Query:**

| اسم | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `pageNumber` | int | لا | default 1، صفحة 1 = أحدث الرسائل |
| `pageSize` | int | لا | default 30، أقصى 50 |

- الرسائل بترجع **من الأقدم للأحدث** داخل الصفحة.
- صفحة 1 هي الأحدث، وكل صفحة بعدها أقدم.
- لو `hasMore=true`، فيه رسائل أقدم؛ اطلب `pageNumber + 1`.
- وصول رسائل جديدة أثناء التصفح بيغيّر ترتيب الصفحات؛ اعمل dedupe بالـ `id`، واعتبر الصفحة 1 هي المرجع عند التحديث.

```json
{
  "items": [],
  "pageNumber": 1,
  "pageSize": 30,
  "hasMore": false
}
```

> `pageNumber` و`pageSize` في الرد هما القيمتين بعد التطبيع (أقل قيمة مسموحة وأقصى حجم صفحة).

---

### 2.5) `POST /conversations/{id}/messages` — إرسال رسالة

**Body:**

| حقل | نوع | إلزامي | ملاحظات |
|---|---|---|---|
| `body` | string? | لا | نص الرسالة، أقصى 2000 حرف بعد/قبل التحقق |
| `mediaKind` | int? | لازم لو فيه `attachmentUrl` | 0=Image, 1=Video, 2=Audio, 3=Document |
| `attachmentUrl` | string? | لا | المسار اللي رجع من `/attachments/upload` |
| `attachmentName` | string? | لازم لو `mediaKind=3` | الاسم الأصلي للملف، أقصى 255 حرف |

- لازم `body` أو `attachmentUrl` (واحد على الأقل).
- `attachmentUrl` لازم يكون ملف مرفوع فعلًا على السيرفر: إما بصيغة `{place}_{fileName}` زي ما رجع من `/attachments/upload`، أو بصيغة الفولدر `Images/{fileName}` — والاتنين لازم يكونوا تحت فولدر نفس `mediaKind`.
- `conversationId` في الـ URL هو المصدر؛ أي قيمة في الـ body بتتجاهل.
- الرسالة بترجع كـ `ConversationMessageDto`.

```json
POST /api/v1/conversations/{conversationId}/messages
Authorization: Bearer <token>
Content-Type: application/json

{
  "body": "أهلاً، عندي سؤال",
  "mediaKind": null,
  "attachmentUrl": null,
  "attachmentName": null
}
```

---

### 2.6) `POST /conversations/{id}/read` — تعليم كمقروء

**مفيش Body.** الـ URL لوحده كفاية.

- السيرفر بيعلّم كل الرسائل الموجودة حاليًا في المحادثة كمقروءة.
- كل رسالة مستلمة ولسه مقروءتش بيتحدث عليها عمود `ReadAt` في الداتابيز في نفس الطلب، والخادم بيرجع `isRead` لكل رسالة في كل الـ GETs والأحداث.
- المرسل بيتعلّم له تلقائيًا كمقروء بعد الإرسال.
- المستقبل لازم ينادي الـ endpoint ده أو `MarkRead` من الـ Hub عند فتح المحادثة/قراءتها.
- الرد `ReadChangedDto` وفيه وقت آخر قراءة بالـ UTC.

```http
POST /api/v1/conversations/{conversationId}/read
Authorization: Bearer <token>
```

```json
{
  "conversationId": "3d6f9d2e-6a2b-4c1e-8b7a-1f2e3d4c5b6a",
  "userId": "9b2c7e1f-4a3d-4f6e-8c5b-2d1e0f9a8b7c",
  "lastReadAt": "2026-11-22T10:00:00Z"
}
```

---

### 2.7) `GET /conversations/unread-count` — إجمالي غير المقروء

بيرجع إجمالي الرسائل غير المقروءة عبر **كل** محادثات المستخدم:

```json
{
  "unreadCount": 7
}
```

---

## 3) Attachment Flow (نص + مرفقات)

1. ارفع الملف على:
   `POST /api/v1/attachments/upload` (multipart/form-data)
   - `file`
   - `mediaType`: 0..3
   - `place`: **نفس رقم `mediaType`** (`0` للصور، `1` للفيديو، `2` للصوت، `3` للمستندات)
2. الـ response بيرجع `data` نصي بصيغة `{place}_{fileName}`، مثال: `0_9b2c8f...jpg`.
3. ابعت الرسالة بـ:
   - `mediaKind` = نفس الرقم
   - `attachmentUrl` = الـ `data` اللي رجع زي ما هو
   - `attachmentName` = الاسم الأصلي (إلزامي للمستند)
4. السيرفر بيحوّل المسار لصيغة `Images/{fileName}` قبل الحفظ، فالرسالة الراجعة من الـ API فيها:
   `attachmentUrl = "Images/9b2c8f...jpg"`
5. لعرض الملف استخدم `attachmentUrl` اللي جوه الرسالة:
   `https://lms-api.runasp.net/files/{message.attachmentUrl}`

> لو بعت `attachmentUrl` بصيغة `{place}_{fileName}` لازم الـ prefix يطابق `mediaKind`، وغير كده هيترفض. صيغة الفولدر `Images/{fileName}` مقبولة برضه طول ما الملف موجود تحت فولدر نفس النوع.

---

## 4) أشكال الـ DTOs

### `ConversationDto`

| حقل | نوع | معنى |
|---|---|---|
| `id` | guid | معرف المحادثة |
| `type` | int | Direct=0، Group=1 (محجوز) |
| `participants` | array | الطرفان (المستخدم الحالي والطرف التاني) |
| `lastMessage` | object? | آخر رسالة، أو `null` |
| `unreadCount` | int | غير المقروء للمستخدم الحالي في المحادثة دي |
| `createdAt` | string | وقت محلي في GET، وUTC بـ `Z` في الأحداث وردود POST |
| `lastActivityAt` | string | وقت آخر رسالة أو وقت الإنشاء لو مفيش رسائل؛ نفس قاعدة الـ GET/الأحداث |

### `ConversationParticipantDto`

| حقل | نوع | معنى |
|---|---|---|
| `userId` | guid | `ApplicationUser.Id` |
| `instructorId` | guid? | `Instructor.Id` لو المستخدم مدرس |
| `learnerId` | guid? | `Learner.Id` لو المستخدم متعلم |
| `fullName` | string | الاسم الكامل |
| `profilePictureUrl` | string? | صورة البروفايل |
| `isInstructor` | bool | هل عنده بروفايل مدرس |
| `isOnline` | bool | متصل بالـ Hub دلوقتي (Best effort) |

> القائمة فيها المستخدم الحالي نفسه. في الواجهة اعرض الطرف الآخر بـ `participants.find(p => p.userId !== myUserId)`.

### `ConversationMessageDto`

| حقل | نوع | معنى |
|---|---|---|
| `id` | guid | معرف الرسالة |
| `conversationId` | guid | المحادثة |
| `senderUserId` | guid | المُرسل |
| `body` | string? | النص |
| `mediaKind` | int? | نوع المرفق |
| `attachmentUrl` | string? | مسار المرفق |
| `attachmentName` | string? | اسم المرفق |
| `sentAt` | string | وقت محلي في GET، وUTC بـ `Z` في الأحداث وردود POST |
| `isRead` | bool | هل الطرف الآخر قرأ الرسالة (بيتحدث من `MarkRead` ويفضل ظاهر بعد أي reload) |

### `ReadChangedDto`

`conversationId`, `userId`, `lastReadAt` (UTC بـ `Z`).

---

## 5) SignalR Hub

### الاتصال

```js
const timeZoneId = Intl.DateTimeFormat().resolvedOptions().timeZone;

const connection = new signalR.HubConnectionBuilder()
  .withUrl(
    `https://lms-api.runasp.net/hubs/conversations?timezoneid=${encodeURIComponent(timeZoneId)}`,
    { accessTokenFactory: () => token }
  )
  .withAutomaticReconnect()
  .build();

await connection.start();
```

- التوكن بيتبعت تلقائيًا كـ `access_token` في الـ query string للـ WebSocket.
- المسار لازم يكون `/hubs/conversations` بالحرف؛ أي مسار تاني مش هيتعرف على التوكن.
- `timezoneid` في الـ query string بيخلي ميثودز GET من الـ Hub ترجع تواريخ محلية. الهيدر المخصص مش مضمون مع WebSocket في المتصفح، فاستخدم الـ query.
- لو `timezoneid` مش موجود، ميثودز GET من الـ Hub بترجع UTC بـ `Z`.
- لو الـ API والفرونت على أصل مختلف، ظبط CORS/credentials من إعدادات السيرفر.
- الاتصال بمستخدم غير مؤهل (أدمن/مدرس غير معتمد/توكن غير صالح) بيتم رفضه/إغلاقه.

### قواعد مهمة

- أحداث **المستخدم** (`ConversationStarted`, `ConversationUpdated`, `UnreadChanged`) بتوصل لكل اتصالات المستخدم تلقائيًا بمجرد الاتصال.
- أحداث **المحادثة** (`MessageReceived`, `ReadChanged`) بتوصل فقط للاتصالات اللي عملت `JoinConversation` للمحادثة.
- بعد أي Reconnect: أعد `JoinConversation` للمحادثة المفتوحة، ثم هات `GetMessages` صفحة 1 واعمل dedupe بالـ `id` لحد ما تغطي آخر رسالة كنت عارفها؛ للرسائل الأقدم زوّد `pageNumber`.
- كل الميثودز بترجع نفس شكل `ApiResponse`؛ افحص `success`.

### الميثودز

| Method | Arguments | وظيفتها |
|---|---|---|
| `GetConversations` | `pageNumber=1, pageSize=20` | نفس قائمة REST |
| `GetConversation` | `conversationId` | نفس تفاصيل REST |
| `GetMessages` | `conversationId, pageNumber=1, pageSize=30` | نفس رسائل REST |
| `GetUnreadCount` | — | إجمالي غير المقروء |
| `JoinConversation` | `conversationId` | انضمام لـ group المحادثة + التحقق من العضوية |
| `LeaveConversation` | `conversationId` | مغادرة group المحادثة |
| `SendMessage` | `conversationId, body=null, mediaKind=null, attachmentUrl=null, attachmentName=null` | إرسال رسالة |
| `MarkRead` | `conversationId` | تعليم كل الرسائل الحالية كمقروءة |

> للاحتياط مع SignalR، ابعت كل الـ arguments صريحة حتى لو `null`، إلا لو بتستخدم عميل بيدعم الـ optional arguments.

**أمثلة:**

```js
// نص فقط
await connection.invoke("SendMessage", conversationId, "أهلاً", null, null, null);

// مرفق فقط — attachmentUrl هو data الراجع من /attachments/upload زي ما هو
await connection.invoke(
  "SendMessage", conversationId, null, 0, "0_9b2c.jpg", "photo.jpg"
);

// مستند (الاسم إلزامي)
await connection.invoke(
  "SendMessage", conversationId, null, 3, "3_9b2c.pdf", "cv.pdf"
);

// فتح المحادثة
const access = await connection.invoke("JoinConversation", conversationId);
// access.data.conversationId

// قراءة
await connection.invoke("MarkRead", conversationId);
```

### الأحداث القادمة من السيرفر

| Event | Payload | مين بيستلمه |
|---|---|---|
| `MessageReceived` | `ConversationMessageDto` | connections في conversation group (بعد `JoinConversation`) |
| `ConversationStarted` | `ConversationDto` | كل اتصالات الطرفين عند أول إنشاء/إعادة تفعيل (اعمل upsert بالـ `id`) |
| `ConversationUpdated` | `ConversationDto` | كل اتصالات الطرفين |
| `UnreadChanged` | `{ conversationId, unreadCount }` | المستقبل عند وصول رسالة، والقارئ بعد `MarkRead` |
| `ReadChanged` | `{ conversationId, userId, lastReadAt }` | connections في conversation group |

**ملاحظات:**
- `ConversationStarted` بيتبعت للطرفين؛ الجهاز اللي بدأ المحادثة بياخد الـ response من الـ REST كمان، فاعمل upsert بالـ `id` ومتعملش إضافة مكررة.
- `ConversationUpdated` بيوصل للمرسل أيضًا بعد إرسال رسالة (لتحديث آخر رسالة).
- المرسل لا يستلم `UnreadChanged` لرسالته، لأن آخر قراءة بتتحدث له تلقائيًا.
- `MarkRead` بيبعت `UnreadChanged` لصاحب القراءة كمان، عشان تحديث الـ badge على كل أجهزته.
- `ReadChanged` مش هيوصل لو المستقبل مش عامل `JoinConversation`؛ لو عايز read receipts في الواجهة، لازم يكون داخل الـ group.

**تسجيل المستمعين:**

```js
connection.on("MessageReceived", (message) => { /* append */ });
connection.on("ConversationUpdated", (conversation) => { /* update list */ });
connection.on("ConversationStarted", (conversation) => { /* add */ });
connection.on("UnreadChanged", (payload) => { /* badge */ });
connection.on("ReadChanged", (payload) => { /* read receipt */ });
```

---

## 6) سيناريو الفتح والاستقبال

1. `GET /conversations` (أو Hub `GetConversations`) لعرض القائمة.
2. عند فتح محادثة:
   - Hub: `JoinConversation(conversationId)`.
   - `GetMessages(conversationId)` صفحة 1 لأحدث 30 رسالة.
   - `MarkRead(conversationId)`.
3. استمع لـ `MessageReceived` وأضف الرسالة.
4. عند إرسال رسالة: استخدم `SendMessage`؛ لو حصل خطأ اعرض `errors` من الـ envelope.
5. عند العودة من انقطاع:
   - `JoinConversation` تاني.
   - `GetMessages(conversationId)` صفحة 1، واعمل dedupe بالـ `id` لحد ما تغطي آخر رسالة كنت عارفها.
   - لو محتاج رسائل أقدم، زوّد `pageNumber`؛ خد بالك إن الرسائل الجديدة بتحرّك الصفحات.
   - حدّث القائمة و`UnreadCount`.

---

## 7) قواعد وحالات حدّية

- **محادثة واحدة لكل ثنائي**: بدء المحادثة مرة تانية بيرجع نفس الـ `id`.
- **لا يوجد إنشاء مجموعات حاليًا**؛ حقل `type` موجود للمستقبل فقط.
- **لا توجد endpoints لتعديل/حذف رسالة** حاليًا.
- `body` يُعرض كنص عادي. اعمل Escape/Text rendering في الواجهة، ما تفسّرهوش كـ HTML.
- `isOnline` لحظي وقت الرد فقط، ومفيش event لتغير الاتصال. حدّثه عند إعادة تحميل القائمة.
- `lastReadAt` خاص بالمستخدم داخل المحادثة، ومش بيتشارك مع الطرف التاني إلا من خلال حدث `ReadChanged`.
- تعليم القراءة بيغطي كل الرسائل الموجودة وقت الطلب، مش رسالة محددة.
- الرسائل القديمة بتتقري بزيادة `pageNumber`؛ بعد الانقطاع أعِد تحميل صفحة 1 واعمل dedupe بالـ `id`؛ ترتيب الصفحات بيتغيّر لما توصل رسائل جديدة.
- المرفقات لازم تكون مرفوعة على نفس السيرفر اللي بيخدم المحادثة، ومسارها لازم يبدأ بفولدر النوع الصحيح.
- لو المستخدم اتحظر (ban) أو اتعمله deactivate، أي توكن جديد هيترفض عند الاتصال. الاتصال القديم المفتوح قبل التغيير مش مضمون يقطع فورًا؛ فالأفضل اعمل Logout/Reconnect وإلغاء الاتصال عند تغيير حالة الحساب.

---

## 8) ملخص الروابط

| العملية | REST |
|---|---|
| بدء محادثة | `POST /api/v1/conversations` |
| قائمة المحادثات | `GET /api/v1/conversations` |
| تفاصيل محادثة | `GET /api/v1/conversations/{id}` |
| رسائل | `GET /api/v1/conversations/{id}/messages` |
| إرسال رسالة | `POST /api/v1/conversations/{id}/messages` |
| تعليم كمقروء | `POST /api/v1/conversations/{id}/read` |
| إجمالي غير المقروء | `GET /api/v1/conversations/unread-count` |
| رفع مرفق | `POST /api/v1/attachments/upload` |
| Hub | `wss://lms-api.runasp.net/hubs/conversations` |
| ملف مرفق | `GET /files/{attachmentUrl}` |
