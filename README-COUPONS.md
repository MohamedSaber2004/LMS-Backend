# Subscription Coupons & SubAdmin Permissions API

تم إنشاء دليل شامل ومفصل للفرونت إند (Web Dashboard) وتطبيق الهاتف (Flutter) في المسار:
👉 [docs/subscription-coupons-api.ar.md](file:///e:/LMS/docs/subscription-coupons-api.ar.md)

### ملخص سريع للـ Endpoints:

#### 1. لوحة تحكم الإدارة (Admin & SubAdmin Dashboard)
- Base Route: `/api/v1/admin/coupons`
- الصلاحيات: `CouponsRead (2401)`, `CouponsAdd (2402)`, `CouponsUpdate (2403)`, `CouponsDelete (2404)`.
- `GET /api/v1/admin/coupons` - عرض الكوبونات مع الفلاتر والـ Pagination.
- `GET /api/v1/admin/coupons/{id}` - عرض تفاصيل الكوبون وسجل استخدامات الطلاب.
- `POST /api/v1/admin/coupons` - إنشاء كوبون جديد (نسبة مئوية أو مبلغ ثابت، عام أو لخطة محددة).
- `PUT /api/v1/admin/coupons/{id}` - تعديل الكوبون وتفعيله/تعطيله.
- `DELETE /api/v1/admin/coupons/{id}` - حذف الكوبون (Soft delete).

#### 2. تطبيق الموبايل والطلاب (Flutter & Learner App)
- `GET /api/v1/learner/subscriptions/validate-coupon?planId={planId}&couponCode={code}`
- `POST /api/v1/learner/subscriptions/validate-coupon`
  - لفحص الكوبون وحساب الخصم والسعر النهائي قبل الدفع.
- `POST /api/v1/learner/subscriptions/subscribe`
  - إرسال `planId` مع `couponCode` (اختياري) لإتمام الاشتراك وتطبيق الخصم وتسجيل الاستخدام.

للاطلاع على الأمثلة ونماذج استدعاء Flutter (Dart Snippet) وهياكل الـ JSON، راجع [الدليل الكامل هنا](file:///e:/LMS/docs/subscription-coupons-api.ar.md).
