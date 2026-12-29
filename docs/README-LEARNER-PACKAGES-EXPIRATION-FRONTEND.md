# Learner Packages Expiration Update — Frontend Guide

## Overview

The learner package response (`LearnerPackageDto`) now includes package expiration details, and expired packages are automatically returned as **inactive** (`isActive: false`), even if the background expiration job has not run yet.

## Affected Endpoints

| Method | Endpoint | Notes |
| --- | --- | --- |
| `GET` | `/api/v1/learner/packages/my-balances` | Main endpoint requested. Returns updated `isActive`, plus `expiresAtUtc` and `isExpired`. |
| `POST` | `/api/v1/learner/packages/subscribe` | Returns the newly created package with `expiresAtUtc` and `isExpired`. |
| `GET` | `/api/v1/learner/packages/wallet` | Uses the same `LearnerPackageDto` inside wallet package lists, with updated `isActive`, `expiresAtUtc`, and `isExpired`. |
| `GET` | `/api/v1/learner/home` | Uses the same `LearnerPackageDto` for balance calculation, with updated `isActive`, `expiresAtUtc`, and `isExpired`. |

## New Fields in `LearnerPackageDto`

| Field | Type | Description |
| --- | --- | --- |
| `expiresAtUtc` | `string` (ISO 8601 UTC DateTime) | Exact expiration date/time of the package in UTC (e.g., `"2026-12-29T12:00:00Z"`). |
| `isExpired` | `boolean` | `true` if the package is marked expired in the database **or** `expiresAtUtc <= nowUtc`; otherwise `false`. |

## Updated Behavior for `isActive`

Previously, `isActive` reflected only the stored database flag.

Now, for `my-balances`, `wallet`, and `home`:

```text
isExpired = db.IsExpired || db.ExpiresAtUtc <= nowUtc
isActive  = db.IsActive && !db.IsExpired && db.ExpiresAtUtc > nowUtc
```

- If a package is **expired**, the API returns:
  - `"isExpired": true`
  - `"isActive": false`
- If a package is **still valid** and active, the API returns:
  - `"isExpired": false`
  - `"isActive": true`

> **Note:** `my-balances` still returns all packages (active and inactive/expired) as the student's subscription history. Filter by `isActive` / `isExpired` on the UI as needed.

## Example Response (`GET /api/v1/learner/packages/my-balances`)

```json
{
  "success": true,
  "message": "Packages retrieved successfully.",
  "data": [
    {
      "id": "11111111-1111-1111-1111-111111111111",
      "instructorId": null,
      "instructorFullName": "All Instructors",
      "packageName": "8 Sessions Plan",
      "type": 1,
      "totalHours": 8,
      "remainingHours": 5,
      "remainingFullSessions": 5,
      "remainingHalfSessions": 10,
      "hourlyRateSnapshot": 100,
      "totalPrice": 800,
      "isActive": true,
      "expiresAtUtc": "2027-01-20T12:00:00Z",
      "isExpired": false,
      "createdAt": "2026-12-21T12:00:00Z"
    },
    {
      "id": "22222222-2222-2222-2222-222222222222",
      "instructorId": null,
      "instructorFullName": "All Instructors",
      "packageName": "4 Sessions Plan",
      "type": 1,
      "totalHours": 4,
      "remainingHours": 0,
      "remainingFullSessions": 0,
      "remainingHalfSessions": 0,
      "hourlyRateSnapshot": 100,
      "totalPrice": 400,
      "isActive": false,
      "expiresAtUtc": "2026-12-01T12:00:00Z",
      "isExpired": true,
      "createdAt": "2026-11-01T12:00:00Z"
    }
  ]
}
```

## Frontend Recommendations

1. **Display status badge:**
   - If `isExpired === true` → show **Expired** (and treat as inactive).
   - Else if `isActive === false` → show **Inactive** (e.g., exhausted hours).
   - Else → show **Active**.
2. **Display expiration time:**
   - Convert `expiresAtUtc` from UTC to the user's local timezone for display.
3. **Booking / actions:**
   - Disable booking or auto-renew actions for any package where `isExpired === true` or `isActive === false`.
