# Landing Page API — Frontend Integration Guide

هذا الدليل يشرح للفرونت إند كيفية التعامل مع آخر تحديث تم رفعه في الباك إند الخاص بـ **Landing Page** (الـ Public والـ Admin Endpoints)، بالإضافة إلى التغييرات المرتبطة به.

> **ملاحظة مهمة (Breaking Change):**
> تم إزالة `AboutUsController` و `ArticlesController` كـ controllers منفصلة، وأصبحت بيانات `aboutUs` و `articles` تأتي مباشرة ضمن استجابة `GET /api/v1/landing-page`.

---

## 1. Public Endpoints

### 1.1 جلب بيانات الـ Landing Page بالكامل
- **Method & URL:** `GET /api/v1/landing-page`
- **Auth:** غير مطلوب (`AllowAnonymous`)
- **Response (`200 OK`):** `ApiResponse<LandingPageDto>`

```json
{
  "success": true,
  "data": {
    "hero": {
      "id": "guid",
      "title": "string",
      "description": "string",
      "imageUrl": "string"
    },
    "aboutUs": {
      "...": "AboutUsDetailsDto"
    },
    "statistics": [
      {
        "id": "guid",
        "label": "string",
        "value": "string",
        "icon": "string | null",
        "displayOrder": 1
      }
    ],
    "features": [
      {
        "id": "guid",
        "title": "string",
        "description": "string",
        "icon": "string | null",
        "displayOrder": 1
      }
    ],
    "howItWorks": [
      {
        "id": "guid",
        "stepNumber": 1,
        "title": "string",
        "description": "string",
        "icon": "string | null",
        "displayOrder": 1
      }
    ],
    "testimonials": [
      {
        "id": "guid",
        "authorName": "string",
        "authorRole": "string | null",
        "authorImageUrl": "string | null",
        "content": "string",
        "rating": 5,
        "displayOrder": 1
      }
    ],
    "faqs": [
      {
        "id": "guid",
        "question": "string",
        "answer": "string",
        "order": 1
      }
    ],
    "featuredCourses": [
      {
        "id": "guid",
        "title": "string",
        "description": "string",
        "coverUrl": "string | null",
        "price": 0,
        "level": "string"
      }
    ],
    "featuredInstructors": [
      {
        "id": "guid",
        "fullName": "string",
        "specialization": "string",
        "bio": "string",
        "profileImageUrl": "string | null",
        "ratingAverage": 4.8,
        "totalReviews": 120
      }
    ],
    "articles": [
      {
        "...": "ArticleListItemDto"
      }
    ],
    "footer": {
      "id": "guid",
      "twitterUrl": "string | null",
      "snapchatUrl": "string | null",
      "tikTokUrl": "string | null",
      "youTubeUrl": "string | null",
      "instagramUrl": "string | null",
      "facebookUrl": "string | null",
      "copyrightText": "string | null"
    },
    "sectionOrder": [
      {
        "sectionKey": "hero",
        "displayOrder": 1,
        "isVisible": true
      }
    ]
  }
}
```

#### كيفية استخدام `sectionOrder` في الفرونت إند:
- استخدم مصفوفة `sectionOrder` لترتيب الأقسام ديناميكياً حسب `displayOrder`.
- اعرض القسم فقط إذا كانت `isVisible === true`.
- القوائم (`statistics`, `features`, `howItWorks`, `testimonials`) مرتبة بالفعل أو تحتوي على `displayOrder` لترتيبها.

---

### 1.2 إرسال تقييم / رأي من المتعلم أو المدرب
- **Method & URL:** `POST /api/v1/landing-page/testimonials`
- **Auth:** مطلوب (`Bearer Token`) — Roles: `Learner` أو `Instructor`
- **Request Body:**
```json
{
  "content": "منصة رائعة جداً",
  "rating": 5
}
```
- **Validation:** `rating` يجب أن يكون بين `1` و `5`.
- **Response (`200 OK`):** `ApiResponse<TestimonialDto>`
- **ملاحظة:** التقييمات المرسلة من المستخدمين قد تحتاج موافقة الأدمن (`approve`) قبل ظهورها في الـ Landing Page.

---

## 2. Admin Endpoints

جميع الـ endpoints التالية تتطلب:
- **Auth:** `Bearer Token`
- **Role:** `Admin`
- **Base Route:** `/api/v1/admin/landing-page`

### 2.1 تحديث/إنشاء قسم الـ Hero
- **Method & URL:** `PUT /api/v1/admin/landing-page/hero`
- **Request Body:**
```json
{
  "title": "عنوان البانر الرئيسي",
  "description": "وصف مختصر",
  "imageUrl": "https://..."
}
```
- **Response (`200 OK`):** `ApiResponse<HeroDto>`

### 2.2 تحديث/إنشاء الـ Footer
- **Method & URL:** `PUT /api/v1/admin/landing-page/footer`
- **Request Body:** (جميع الحقول اختيارية `nullable`)
```json
{
  "twitterUrl": "https://twitter.com/...",
  "snapchatUrl": "https://snapchat.com/...",
  "tikTokUrl": "https://tiktok.com/...",
  "youTubeUrl": "https://youtube.com/...",
  "instagramUrl": "https://instagram.com/...",
  "facebookUrl": "https://facebook.com/...",
  "copyrightText": "© 2026 LMS"
}
```
- **Response (`200 OK`):** `ApiResponse<FooterDto>`

### 2.3 تحديث ترتيب وظهور الأقسام (Section Order)
- **Method & URL:** `PUT /api/v1/admin/landing-page/sections/order`
- **Request Body:**
```json
{
  "sections": [
    { "sectionKey": "hero", "displayOrder": 1, "isVisible": true },
    { "sectionKey": "statistics", "displayOrder": 2, "isVisible": true },
    { "sectionKey": "features", "displayOrder": 3, "isVisible": false }
  ]
}
```
- **Response (`200 OK`):** `ApiResponse<List<SectionOrderDto>>`

---

### 2.4 إدارة الإحصائيات (Statistics)
- **إنشاء:** `POST /api/v1/admin/landing-page/statistics`
  ```json
  {
    "label": "طالب مسجل",
    "value": "10,000+",
    "icon": "users",
    "displayOrder": 1
  }
  ```
  - **Response:** `ApiResponse<StatisticDto>`
- **حذف:** `DELETE /api/v1/admin/landing-page/statistics/{id}` (`id` من نوع `Guid`)
  - **Response:** `ApiResponse<bool>`

---

### 2.5 إدارة المميزات (Features)
- **إنشاء:** `POST /api/v1/admin/landing-page/features`
  ```json
  {
    "title": "تعلم مرن",
    "description": "شاهد الدروس في أي وقت",
    "icon": "clock",
    "displayOrder": 1
  }
  ```
  - **Response:** `ApiResponse<FeatureDto>`
- **حذف:** `DELETE /api/v1/admin/landing-page/features/{id}` (`id` من نوع `Guid`)
  - **Response:** `ApiResponse<bool>`

---

### 2.6 إدارة خطوات العمل (How It Works)
- **إنشاء:** `POST /api/v1/admin/landing-page/how-it-works`
  ```json
  {
    "stepNumber": 1,
    "title": "أنشئ حسابك",
    "description": "سجل في دقائق معدودة",
    "icon": "user-plus",
    "displayOrder": 1
  }
  ```
  - **Response:** `ApiResponse<HowItWorksStepDto>`
- **حذف:** `DELETE /api/v1/admin/landing-page/how-it-works/{id}` (`id` من نوع `Guid`)
  - **Response:** `ApiResponse<bool>`

---

### 2.7 إدارة الآراء (Testimonials)
- **إنشاء رأي مباشرة من الأدمن:** `POST /api/v1/admin/landing-page/testimonials`
  ```json
  {
    "authorName": "أحمد محمد",
    "authorRole": "طالب",
    "authorImageUrl": "https://...",
    "content": "تجربة ممتازة",
    "rating": 5,
    "displayOrder": 1
  }
  ```
  - **Response:** `ApiResponse<TestimonialDto>`
- **الموافقة على رأي مرسل من مستخدم:** `PUT /api/v1/admin/landing-page/testimonials/{id}/approve` (`id` من نوع `Guid`)
  - **Response:** `ApiResponse<bool>`
- **حذف:** `DELETE /api/v1/admin/landing-page/testimonials/{id}` (`id` من نوع `Guid`)
  - **Response:** `ApiResponse<bool>`
