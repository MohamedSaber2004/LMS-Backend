# Policies, General Policy & Direct-Link Security (Frontend Guide)

دليل ربط الفرونت إند لتحديثات السياسات:
1. فصل كيان **`GeneralPolicy`** (السياسة العامة والقانونية على الـ Landing Page).
2. فصل **`Policy`** (الشروط والأحكام، الخصوصية، الاسترجاع) حسب الفئة **`Audience`** (`Learner` / `Instructor`).
3. تأمين الروابط المباشرة (`Direct Links Security`) بحيث لا تفتح سياسات المدرس للطالب أو لغير المسجل، والعكس.

---

## 1. السياسة العامة (`GeneralPolicy` — Landing Page)

| الاستخدام | Method | Endpoint | Auth |
| --- | --- | --- | --- |
| عرض السياسة العامة للزوار | `GET` | `/api/v1/general-policies` | Public (`AllowAnonymous`) |
| تعديل السياسة العامة (أدمن) | `PUT` | `/api/v1/admin/general-policies` | `Admin` / `SubAdmin` (`PoliciesUpdate`) |

### Body للـ `PUT`:
```json
{
  "title": "General Policy",
  "sections": [
    {
      "title": "Platform Overview",
      "body": "..."
    }
  ]
}
```

### Response:
```json
{
  "data": {
    "type": 0,
    "title": "General Policy",
    "lastUpdatedAtUtc": "2026-12-27T12:00:00Z",
    "sections": [
      { "title": "Platform Overview", "body": "..." }
    ]
  }
}
```

---

## 2. سياسات الداشبورد (`Policy` — حسب `Audience`)

### أ. لوحة تحكم الطالب (`UserType.Learner` فقط)
| السياسة | Method | Endpoint | Auth |
| --- | --- | --- | --- |
| Terms & Conditions | `GET` | `/api/v1/policies/terms` | `Learner` فقط |
| Privacy Policy | `GET` | `/api/v1/policies/privacy` | `Learner` فقط |
| Refund Policy | `GET` | `/api/v1/policies/refund` | `Learner` فقط |

### ب. لوحة تحكم المدرس (`UserType.Instructor` فقط)
| السياسة | Method | Endpoint | Auth |
| --- | --- | --- | --- |
| Terms & Conditions | `GET` | `/api/v1/policies/instructor/terms` | `Instructor` فقط |
| Privacy Policy | `GET` | `/api/v1/policies/instructor/privacy` | `Instructor` فقط |
| Refund Policy | `GET` | `/api/v1/policies/instructor/refund` | `Instructor` فقط |

> **ملاحظة أمنية:** أي محاولة لفتح رابط سياسة المدرس بدون تسجيل دخول أو بحساب طالب ترجع **`401 Unauthorized`** أو **`403 Forbidden`**. والعكس صحيح.

### ج. إدارة الأدمن (`PoliciesAdminController`)
- `PUT /api/v1/policies/admin/terms`
- `PUT /api/v1/policies/admin/privacy`
- `PUT /api/v1/policies/admin/refund`

**حقل جديد مطلوب في الـ Body:**
```json
{
  "audience": 1,
  "title": "Terms & Conditions",
  "sections": [
    { "title": "Section 1", "body": "..." }
  ]
}
```
- `1` = `Learner`
- `2` = `Instructor`

---

## 3. المطلوب من الفرونت إند

1. **Landing Page:**
   - إضافة قسم/صفحة للسياسة العامة تستدعي `GET /api/v1/general-policies`.
2. **لوحة تحكم المدرس:**
   - إضافة قسم **Policies** في القائمة الجانبية يستدعي `/api/v1/policies/instructor/{terms|privacy|refund}`.
3. **لوحة تحكم الطالب:**
   - التأكد من إرسال التوكن (`Authorization: Bearer ...`) عند استدعاء `/api/v1/policies/{terms|privacy|refund}`.
4. **لوحة تحكم الأدمن:**
   - فصل التعديل إلى قسمين أو تبويبين واضحين:
     - **General Policy (Landing Page)** → `/api/v1/admin/general-policies`.
     - **Dashboard Policies** → اختيار `Audience` (`Learner = 1` أو `Instructor = 2`) قبل الحفظ.
5. **حماية الروابط المباشرة (Route Guards):**
   - إضافة Auth + Role Guard على صفحات الداشبورد (وخصوصًا صفحات السياسات) بحيث إذا فتح مستخدم غير مصرح له أو غير مسجل رابطًا مباشرًا، يتم منعه وإعادة توجيهه فورًا لصفحة الدخول أو `403`.
