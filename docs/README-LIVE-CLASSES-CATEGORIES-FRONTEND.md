# Live Classes — Categories, Status Badges & Attendance Summary (Frontend Guide)

دليل ربط الفرونت إند لتصنيف الحصص في صفحة **Live Classes** داخل لوحة تحكم المدرس (`Teacher Dashboard`) بناءً على ملاحظات المدرسين، وإضافة ملخص الحضور (`attendanceSummary`) على الحصص المنتهية.

---

## 1. سبب التعديل
- سابقًا كان الفرونت إند يعرض شارة **`Scheduled`** على حصص قد انتهى موعدها بالفعل (مثل `Nov 2, 2026`) عندما يكون `session.live === null`.
- كان يعرض النص التقني **`NotStarted`** القادم من `live.status` على الحصص المستقبلية بدل تصنيفها الواضح (`Upcoming` / `Scheduled`).
- الحصص المنتهية لم تكن تعرض ملخصًا سريعًا يوضح هل حضر الطالب أم لا.

---

## 2. التحديث في الـ Backend (`SessionDto`)

تمت إضافة حقل اختياري جديد في `SessionDto` (يُرسل عند توفر بيانات حضور للحصة، ويُحذف تلقائيًا من الـ JSON عند `null`):

```json
{
  "attendanceSummary": {
    "totalBooked": 1,
    "attendedCount": 1,
    "lateCount": 0,
    "absentCount": 0
  }
}
```

| الحقل | النوع | الوصف |
| --- | --- | --- |
| `totalBooked` | `number` | إجمالي الحجوزات المؤكدة (`Confirmed`) في الحصة. |
| `attendedCount` | `number` | عدد الطلاب الذين حضروا في الموعد (`Present`). |
| `lateCount` | `number` | عدد الطلاب الذين حضروا متأخرين (`Late`). |
| `absentCount` | `number` | عدد الطلاب الغائبين (`Absent`). |

---

## 3. قواعد تصنيف الحصة (Tabs & Badges) في الفرونت إند

يُرجى حساب التصنيف باستخدام **توقيت المستخدم المحلي** بالترتيب التالي (أول شرط يتحقق يُطبق):

```ts
type ClassCategory = 'live' | 'upcoming' | 'scheduled' | 'past';

function getClassCategory(session: SessionDto, now = new Date()): ClassCategory {
  const startsAt = new Date(session.startsAtUtc);
  const endsAt = new Date(session.endsAtUtc);
  const liveStatus = session.live?.status;

  // 1) Past / Ended (الأولوية الأعلى لمنع ظهور Scheduled على حصص منتهية)
  if (
    endsAt < now ||
    liveStatus === 'Ended' ||
    liveStatus === 'Abandoned' ||
    session.status === 'Completed' ||
    session.status === 'NoShow' ||
    session.status === 'Cancelled'
  ) {
    return 'past';
  }

  // 2) Live / Ready
  if (liveStatus === 'Live' || session.live?.canJoinNow) {
    return 'live';
  }

  // 3) Upcoming: حصص نفس اليوم فقط
  const isSameDay =
    startsAt.getFullYear() === now.getFullYear() &&
    startsAt.getMonth() === now.getMonth() &&
    startsAt.getDate() === now.getDate();

  if (isSameDay) {
    return 'upcoming';
  }

  // 4) Scheduled: الحصص المستقبلية بدءًا من الغد فما فوق
  return 'scheduled';
}
```

### النص الظاهر على الشارة (Badge) لكل تصنيف:
- **`past`:** لا تعرض `Scheduled` أبدًا. اعرض الحالة الفعلية (`Ended` / `Completed` / `No Show` / `Cancelled`).
- **`live`:** اعرض `Live` (إذا `live.status === 'Live'`) أو `Ready to Join` (إذا `live.canJoinNow === true`).
- **`upcoming`:** اعرض **`Upcoming`** (ولا تعرض كلمة `NotStarted`).
- **`scheduled`:** اعرض **`Scheduled`** (بدءًا من الغد فما فوق، ولا تعرض `NotStarted`).

---

## 4. المطلوب في الـ UI (صفحة Live Classes للمدرس)

1. **إعادة ترتيب التبويبات (Tabs):**
   - `All Classes`
   - `Upcoming` (حصص اليوم فقط)
   - `Scheduled` (حصص الغد فما فوق)
   - `Past / Ended` (الحصص المنتهية)
   - بالنسبة لـ `Live / Ready`: يمكن إبقاؤه يظهر فقط عند وجود حصة `Live` أو `canJoinNow === true` حاليًا (مع عدّاد)، أو دمجه داخل `Upcoming` مع زر **`Join Now`** بارز.

2. **عرض ملخص الحضور على كروت `Past / Ended`:**
   - إذا كان `session.attendanceSummary` موجودًا:
     - مثال لحصة فردية (`totalBooked === 1`):
       - `attendedCount > 0` → `Student Attended`
       - `lateCount > 0` → `Student Late`
       - `absentCount > 0` → `Student Absent`
     - مثال لحصة جروب (`totalBooked > 1`):
       - اعرض `Attended: ${attendedCount + lateCount} / ${totalBooked}` (مع توضيح الغياب/التأخير في Tooltip أو `Room Details`).
   - إذا كان `attendanceSummary` غير موجود (`undefined` / `null`):
     - اعرض حالة الحصة فقط (`Ended` / `Cancelled` / `No Show`) مع زر `Room Details`.

3. **إزالة النص التقني `NotStarted`:**
   - استبدله دائمًا بـ `Upcoming` (لحصص اليوم) أو `Scheduled` (لحصص الغد فما فوق).
