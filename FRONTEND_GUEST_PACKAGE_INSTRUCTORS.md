# Frontend Integration Guide: Assigned Instructors in Guest Package Catalog

## Overview
The public packages catalog endpoint now returns the list of **assigned instructors** for each package tier (when available), so both **Guest Mode** users and logged-in **Learners** can view them without requiring authentication.

## Endpoint
- **Method:** `GET`
- **URL:** `/api/v1/learner/packages/available-plans`
- **Auth:** Not required (`AllowAnonymous` — works in Guest Mode and for authenticated users)

## What Changed in the Response
Each item in the `data` array (`PackageCatalogItemDto`) now includes a new field:

- `instructors`: `Array<{ instructorId: string; fullName: string; profileImageUrl: string | null }>`
- `assignedInstructorsCount`: `number` (already existed — matches `instructors.length`)

> **Privacy Note:** Instructor `email` is intentionally **not** returned in this public endpoint.

### Example Response
```json
{
  "success": true,
  "message": "Package catalog retrieved successfully.",
  "data": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "8 Sessions Plan",
      "type": 1,
      "totalHours": 8,
      "totalFullSessions": 8,
      "totalHalfSessions": 16,
      "pricePerHour": 15,
      "totalPrice": 120,
      "description": "Monthly plan with 8 full sessions.",
      "assignedInstructorsCount": 2,
      "instructors": [
        {
          "instructorId": "11111111-1111-1111-1111-111111111111",
          "fullName": "Ahmed Ali",
          "profileImageUrl": "https://cdn.example.com/avatars/ahmed.jpg"
        },
        {
          "instructorId": "22222222-2222-2222-2222-222222222222",
          "fullName": "Sara Hassan",
          "profileImageUrl": null
        }
      ]
    }
  ]
}
```

## TypeScript Interfaces
Update the existing package catalog types:

```ts
export interface PackageCatalogInstructor {
  instructorId: string;
  fullName: string;
  profileImageUrl: string | null;
}

export interface PackageCatalogItem {
  id: string;
  name: string;
  type: number;
  totalHours: number;
  totalFullSessions: number;
  totalHalfSessions: number;
  pricePerHour: number;
  totalPrice: number;
  description: string;
  assignedInstructorsCount: number;
  instructors: PackageCatalogInstructor[];
}
```

## UI Changes Required
1. **Update API model/types** for `GET /api/v1/learner/packages/available-plans` to include `instructors`.
2. **Render assigned instructors** inside the package card or package details view (both in Guest Mode and Learner view):
   - If `instructors.length > 0`, show each instructor's `fullName` and avatar (`profileImageUrl` with a fallback placeholder when `null`).
   - If `instructors.length === 0`, hide the instructors section or show an empty state (e.g. "No instructors assigned yet").
3. **Remove any extra auth-gated calls** that previously attempted to fetch assigned instructors per package tier in Guest Mode.
4. **No breaking changes:** All previously returned fields remain unchanged.
