# Group Sessions — Sold Out & Capacity Update (Frontend Guide)

تحديث بسيط في استجابة الجروبات (`SessionDto`) وقائمة الجروبات المتاحة لتوضيح حالة الامتلاء (`Sold Out`) والمقاعد المتبقية مباشرة من الـ Backend.

## 1. قواعد الجروب (Business Rules)
- **الحد الأقصى للحجوزات:** 4 طلاب (`seatCapacity = 4`). عند اكتمال 4 حجوزات يصبح الجروب **Sold Out**.
- **الحد الأدنى لبدء الجروب:** 3 حجوزات مدفوعة (`GroupSessionMinParticipants = 3`). إذا اكتمل 3 ولم يحجز الرابع، يبدأ الجروب بشكل طبيعي.
- **الحد الأدنى لدخول الحصة (Live):** طالب واحد. لا يوجد حد أدنى لعدد الحاضرين داخل الجلسة المباشرة لبدئها أو الانضمام إليها.

## 2. التغييرات في الـ API

### أ. حقول جديدة في `SessionDto`
تمت إضافة حقلين محسوبين تلقائيًا في كل `SessionDto`:

| الحقل | النوع | الوصف |
| --- | --- | --- |
| `remainingSeats` | `number` | عدد المقاعد المتبقية (`max(0, seatCapacity - seatsBooked)`). |
| `isSoldOut` | `boolean` | يكون `true` إذا كان نوع الجلسة `Group` وعدد المحجوز `>=` السعة (`seatsBooked >= seatCapacity`). |

مثال على الاستجابة:
```json
{
  "id": "00000000-0000-0000-0000-000000000000",
  "type": 2,
  "seatCapacity": 4,
  "seatsBooked": 4,
  "remainingSeats": 0,
  "isSoldOut": true,
  "myBookingId": null,
  "myBookingStatus": null
}
```

### ب. قائمة الجروبات المتاحة (`GET /api/v1/sessions/group`)
- سابقًا كان الـ Backend **يُخفي** الجروبات الممتلئة (`seatsBooked < seatCapacity`).
- الآن **تظهر الجروبات الممتلئة** في القائمة مع `isSoldOut: true` و`remainingSeats: 0`.
- محاولة حجز جروب ممتلئ ما زالت **مرفوضة** من الـ Backend (يرجع Validation Error من `JoinGroupSessionCommandValidator`).

## 3. المطلوب من الفرونت إند

1. **تحديث الـ TypeScript/Model الخاص بـ `SessionDto`:**
   إضافة `remainingSeats: number` و`isSoldOut: boolean`.

2. **عرض حالة `Sold Out` على كارت الجروب:**
   - إذا كان `session.isSoldOut === true`:
     - اعرض شارة **Sold Out / مكتمل**.
     - عطّل زر الحجز (`disabled`) حتى لو لم يكن لدى المستخدم حجز.
     - **استثناء:** إذا كان لدى المستخدم حجز مؤكد بالفعل (`myBookingStatus === Confirmed`)، اعرض له حالة حجزه/زر الدخول للحصة كالمعتاد ولا تمنعه بسبب `isSoldOut`.

3. **عرض عدد المقاعد المتبقية (اختياري/موصى به):**
   - إذا كان `!session.isSoldOut`: اعرض مثلًا `"متبقي X مقاعد"` باستخدام `session.remainingSeats` (أو `seatsBooked / seatCapacity`).

4. **لا تضف أي تحقق يمنع دخول الحصة اللايف بسبب عدد الحاضرين:**
   - اسمح للطالب أو المدرس بدخول الحصة بمجرد تحقق شروط الوقت والحجز والدفع (`live.canJoinNow === true`) حتى لو كان هناك طالب واحد فقط.
