# Chunked Upload — دليل الفرونت

رفع الملفات الكبيرة (فيديوهات الدروس وغيرها) على أجزاء متوازية بدل request واحد ضخم.
الفرونت هو اللي بيقسّم الملف، والسيرفر بيستقبل الأجزاء على التوازي ويجمعهم وينفّذ عليهم نفس التحقق والضغط الموجود، وبيرجّع نفس شكل الـ token اللي بيرجّعه `POST /attachments` العادي.

> **مهم:** الـ endpoint القديم `POST /api/v1/attachments/upload` شغّال زي ما هو. الـ chunking اختياري — استخدمه للملفات الكبيرة (فوق ~10MB تقريبًا).

---

## 1) الـ Endpoints

| # | Method | Route | Body | بيرجّع |
|---|--------|-------|------|--------|
| 1 | `POST` | `/api/v1/attachments/chunked/initiate` | JSON | `uploadId`, `chunkSize`, `totalChunks` |
| 2 | `PUT` | `/api/v1/attachments/chunked/{uploadId}/{index}` | **binary** (chunk) | `true` |
| 3 | `POST` | `/api/v1/attachments/chunked/{uploadId}/complete` | لا شيء | token الملف المخزَّن |
| 4 | `DELETE` | `/api/v1/attachments/chunked/{uploadId}` | لا شيء | `true` |

- كلهم محتاجين `Authorization: Bearer <access_token>` زي باقي الـ API.
- كل المفاتيح الزمنية وأسماء الحقول في JSON بـ camelCase، والتعدادات (enum) أرقام.

---

## 2) الخطوات بالتفصيل

### الخطوة 1 — Initiate

```http
POST /api/v1/attachments/chunked/initiate
Authorization: Bearer <token>
Content-Type: application/json

{
  "fileName": "lesson.mp4",
  "totalSize": 46137344,
  "mediaType": 1,
  "place": 1
}
```

مثال الرد لملف 44MB:

```json
{
  "success": true,
  "errors": {},
  "data": {
    "uploadId": "9f1c2d3e4b5a46c7a8d9e0f1a2b3c4d5",
    "chunkSize": 4194304,
    "totalChunks": 11
  },
  "message": null,
  "statusCode": 200
}
```

- `mediaType`: `0` صورة، `1` فيديو، `2` صوت، `3` مستند.
- `place`: مجلد التخزين — عادةً نفس رقم الـ mediaType (`0` Images، `1` Videos، `2` Audios، `3` Documents).
- السيرفر بيرفض الاسم/النوع/الحجم غير المسموح هنا فورًا (بدل ما ترفع 44MB وتفشل في الآخر).
- `chunkSize` و`totalChunks` **تستخدمهم زي ما رجعوا** — متحسبهمش بنفسك.

### الخطوة 2 — ارفع الأجزاء بالتوازي

```http
PUT /api/v1/attachments/chunked/9f1c...c4d5/0
Authorization: Bearer <token>
Content-Type: application/octet-stream

<أول 4MB من الملف كـ raw bytes>
```

- `index` يبدأ من **0**.
- كل الأجزاء لازم تكون **بالظبط** `chunkSize` بايت، ما عدا الأخير: `totalSize - chunkSize * (totalChunks - 1)`.
- ممنوع `multipart/form-data` — body خام فقط.
- اعمل **4 أجزاء متوازية** كحد أقصى (ممكن 5–6 لو الشاشة مش بتعمل رفع تاني في نفس اللحظة).
- الـ PUT idempotent: إعادة إرسال نفس الجزء آمنة (بتستبدل القديم)، فاعمل retry عادي عند فشل الشبكة.

### الخطوة 3 — Complete

```http
POST /api/v1/attachments/chunked/9f1c...c4d5/complete
Authorization: Bearer <token>
```

الرد:

```json
{
  "success": true,
  "errors": {},
  "data": "1_3f2a91b7c4d54e2f9a0b1c2d3e4f5a6b.mp4",
  "message": "",
  "statusCode": 200
}
```

- `data` هو نفس شكل الـ token اللي بيرجّعه `POST /attachments/upload` العادي (`{place}_{اسم المخزن}`).
- السيرفر بيجمع الأجزاء بالترتيب، ويتحقق من الملف، ويضغطه (نفس منطق الرفع العادي)، وبعدها بيمسح الأجزاء المؤقتة.
- استدعاء `complete` **مرة واحدة بس**. بعد النجاح الجلسة بتتمسح، وأي استدعاء تاني بيرجع `404`.

### الخطوة 4 — إلغاء (اختياري)

لو المستخدم لغى الرفع أو حصل خطأ نهائي:

```http
DELETE /api/v1/attachments/chunked/9f1c...c4d5
Authorization: Bearer <token>
```

- الجلسات غير المكتملة بتتمسح تلقائيًا بعد **24 ساعة**.

---

## 3) Helper جاهز للنسخ (fetch)

```js
/**
 * رفع ملف بالـ chunking.
 * بيرجّع الـ token النهائي اللي بيتبعت في VideoUrl / CoverUrl / StudyBookUrl.
 */
async function uploadChunked({
  file,
  mediaType,          // 0 image | 1 video | 2 audio | 3 document
  place,              // 0..3 عادةً = mediaType
  baseUrl,            // https://lms-api.runasp.net
  getAccessToken,     // async () => string
  onProgress,         // (done, total) => void
  signal,             // AbortSignal (اختياري)
  concurrency = 4,
}) {
  const base = `${baseUrl}/api/v1/attachments`;
  const auth = { Authorization: `Bearer ${await getAccessToken()}` };

  // 1) initiate
  const initRes = await fetch(`${base}/chunked/initiate`, {
    method: 'POST',
    headers: { ...auth, 'Content-Type': 'application/json' },
    body: JSON.stringify({ fileName: file.name, totalSize: file.size, mediaType, place }),
    signal,
  });
  const init = await initRes.json();
  if (!initRes.ok || !init.success) {
    throw new Error(init.message || `initiate failed (${initRes.status})`);
  }

  const { uploadId, chunkSize, totalChunks } = init.data;

  const abortSession = () =>
    fetch(`${base}/chunked/${uploadId}`, { method: 'DELETE', headers: auth }).catch(() => {});

  try {
    // 2) رفع الأجزاء بالتوازي
    let next = 0;
    let done = 0;

    const putChunk = async (index) => {
      for (let attempt = 1; ; attempt++) {
        try {
          const start = index * chunkSize;
          const blob = file.slice(start, Math.min(file.size, start + chunkSize));

          const res = await fetch(`${base}/chunked/${uploadId}/${index}`, {
            method: 'PUT',
            headers: { ...auth, 'Content-Type': 'application/octet-stream' },
            body: blob,
            signal,
          });

          if (res.ok) return;

          const body = await res.json().catch(() => ({}));
          const error = new Error(body.message || `chunk ${index} failed (${res.status})`);
          // أخطاء منطقية: إعادة المحاولة مش هتنفع
          if ([400, 403, 404].includes(res.status)) error.fatal = true;
          throw error;
        } catch (e) {
          if (e.name === 'AbortError' || e.fatal || attempt >= 3) throw e;
          await new Promise((r) => setTimeout(r, 500 * attempt)); // backoff
        }
      }
    };

    const worker = async () => {
      while (true) {
        const index = next++;
        if (index >= totalChunks) return;
        await putChunk(index);
        onProgress?.(++done, totalChunks);
      }
    };

    await Promise.all(
      Array.from({ length: Math.min(concurrency, totalChunks) }, () => worker())
    );

    // 3) complete
    const doneRes = await fetch(`${base}/chunked/${uploadId}/complete`, {
      method: 'POST',
      headers: auth,
      signal,
    });
    const result = await doneRes.json();
    if (!doneRes.ok || !result.success) {
      throw new Error(result.message || `complete failed (${doneRes.status})`);
    }

    return result.data; // الـ token النهائي
  } catch (e) {
    await abortSession(); // الأجزاء المؤقتة بتتمسح برضه لو المستخدم لغى
    throw e;
  }
}
```

### مثال استخدام مع شاشة إضافة درس

```js
// 1) ارفع الفيديو الأول
const token = await uploadChunked({
  file: selectedVideo,
  mediaType: 1,
  place: 1,
  baseUrl: API_BASE,
  getAccessToken: () => authStore.getToken(),
  onProgress: (done, total) => setProgress(Math.round((done / total) * 100)),
});

// 2) استخدمه في نفس الـ endpoint الموجود — مفيش أي تغيير في الـ contract
await api.post('/api/v1/courses/{courseId}/lessons', {
  courseId,
  title: 'Lesson 1',
  videoUrl: token,   // بدل ما ترفع VideoFile
  order: 1,
});
```

نفس الفكرة مع:
- `coverUrl` في إضافة/تعديل الكورس (mediaType = 0، place = 0).
- `studyBookUrl` في الدرس (mediaType = 3، place = 3).

---

## 4) قواعد لازم تلتزم بها

| القاعدة | السبب |
|---|---|
| الأجزاء غير الأخيرة = `chunkSize` بالظبط | السيرفر بيرفض أي جزء بحجم مختلف |
| الجزء الأخير = `totalSize % chunkSize` | نفس السبب |
| `Content-Type: application/octet-stream` | الـ PUT بياخد body خام |
| لا ترسل `multipart/form-data` | مش مدعوم على endpoints الـ chunked |
| التوازي 4 (بحد أقصى 6) | أكتر من كده بيبطّأ الاستضافة |
| `complete` مرة واحدة | بعد النجاح الجلسة بتتمسح |
| الـ retry على مستوى الجزء فقط | مش لازم تعيد الرفع من الأول |
| متغيرش اسم الملف أو الامتداد بعد initiate | التحقق والضغط معتمدين على الامتداد |

### الأنواع المسموحة والسقوف

| mediaType | الامتدادات | أقصى حجم |
|---|---|---|
| Image (0) | jpg, jpeg, png, gif, bmp, webp | 20MB |
| Video (1) | mp4, avi, mkv, mov, wmv | 1GB |
| Audio (2) | mp3, wav, ogg, m4a, aac | 300MB |
| Document (3) | pdf, doc, docx, xls, xlsx, txt, zip, rar | 100MB |

---

## 5) الأخطاء المتوقعة

| HTTP | المعنى | التصرف |
|---|---|---|
| `400` | امتداد/حجم غير مسموح (في initiate)، أو جزء بحجم غلط، أو ملف ناقص في complete | صحّح الطلب؛ إعادة المحاولة مش هتنفع |
| `401` | التوكن منتهي/غير صالح | اعمل refresh وسجّل دخول تاني |
| `403` | الجلسة بتاعة مستخدم تاني | متبعتش `uploadId` بين مستخدمين |
| `404` | الجلسة مش موجودة أو انتهت (24 ساعة) أو اتعملها complete قبل كده | ابدأ من الأول (initiate جديد) |

في كل خطأ الرد بيبقى بنفس شكل `ApiResponse`: `{ success: false, errors: {...}, message: "...", statusCode }`.

---

## 6) ملاحظات مهمة

1. **السرعة:** التوازي بيقلل زمن الرفع على الاتصالات اللي بتعاني من latency/فقد حزم (غالبًا 2–4× أسرع). إجمالي البايتات ما بيتغيرش، فلو سرعة الرفع عند المستخدم نفسها هي السقف، الفرق هيبقى بسيط.
2. **الضغط تلقائي:** بعد `complete` السيرفر بيضغط الملف بنفس منطق الرفع العادي. صوت WAV ممكن يتحول M4A — والـ token اللي بيترجع هو الصح دايمًا لأنه بيعكس اسم الملف النهائي.
3. **الـ token الناتج هو نفسه** اللي كنت هتجيبه من `POST /attachments/upload`، فكل الشاشات الحالية شغالة بيه زي ما هي.
4. **مفيش تغيير في أي endpoint قديم.** الـ chunking مسار إضافي فقط.
5. **التسجيل (intro video + certificates)** لسه بياخد files مباشرة ومش داخل في المسار ده حاليًا.
