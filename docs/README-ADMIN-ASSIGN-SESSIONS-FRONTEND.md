# Admin Assign / Refund Sessions to Student Wallet — Frontend Integration Guide

This guide explains how the Admin frontend integrates with the endpoint to assign or refund **25-minute** or **50-minute** sessions to a student's wallet.

---

## Endpoint

- **Method:** `POST`
- **URL:** `/api/v1/admin/packages/assign-sessions`
- **Authorization:** Bearer Token (`Admin` or `SubAdmin` with permission `PackagesUpdate` = `603`)
- **Content-Type:** `application/json`

---

## Request Body

```json
{
  "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "packageId": null,
  "duration": 50,
  "sessionCount": 1,
  "sessionType": 0,
  "instructorId": null,
  "reason": "Teacher did not conduct the session"
}
```

### Fields

| Field | Type | Required | Description |
|---|---|---|---|
| `learnerId` | `string (uuid)` | Yes | The target student's ID (`Learner.Id`). |
| `packageId` | `string (uuid) \| null` | No | Target a specific `LearnerPackage` (works for both active and exhausted packages). If `null`, the backend automatically picks the learner's latest active package for `sessionType`, or falls back to their latest exhausted package. |
| `duration` | `number` | Yes | Session duration enum (`AcademicSessionDuration`): **`25`** (25-minute session = 1 unit / `0.5h`) or **`50`** (50-minute session = 2 units / `1.0h`). |
| `sessionCount` | `number` | Yes | Number of sessions to assign/refund. Must be `> 0`. |
| `sessionType` | `number` | No | `SessionType` enum (default: `0` = `OneToOne`). |
| `instructorId` | `string (uuid) \| null` | No | Optional instructor ID when creating a brand-new package (only used if the learner has no package at all). |
| `reason` | `string` | Yes | Audit reason saved in `PackageHourAdjustments` (max 500 characters). |

---

## Automatic Backend Behavior

The frontend **does not** need to send an `isRefund` flag. The backend automatically decides:

1. **Package lookup:**
   - If `packageId` is provided → loads that package for `learnerId` (even if it is exhausted/inactive). Returns `404` if not found.
   - If `packageId` is `null` → picks the latest **active** package for `(learnerId, sessionType)`. If none is active, picks the latest **exhausted/inactive** package.
   - If no package exists at all → creates a new `LearnerPackage` with name `"Admin Assigned (25 min)"` or `"Admin Assigned (50 min)"`.
2. **Refund vs. Assign:**
   - If `package.RemainingSessions + addedUnits <= package.TotalSessions` → **Refund** (`isRefund: true`): increments only `RemainingSessions`/`RemainingHours` and reactivates the package if it was exhausted.
   - Otherwise → **Assign** (`isRefund: false`): increments both `TotalSessions` and `RemainingSessions` and reactivates the package if it was exhausted.
3. **Audit trail:**
   - Every operation creates a row in `PackageHourAdjustments` with `OldRemainingHours`, `NewRemainingHours`, and `Reason`.

---

## Success Response (`200 OK`)

```json
{
  "isSuccess": true,
  "message": "Sessions refunded successfully.",
  "data": {
    "packageId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "duration": 50,
    "assignedSessionCount": 1,
    "addedCreditUnits": 2,
    "isRefund": true,
    "reactivatedPackage": true,
    "oldRemainingHours": 0.0,
    "newRemainingHours": 1.0,
    "remainingSessions": 2
  }
}
```

### Response Fields (`data`)

| Field | Type | Description |
|---|---|---|
| `packageId` | `string (uuid)` | The updated or newly created package ID. |
| `learnerId` | `string (uuid)` | The student's ID. |
| `duration` | `number` | `25` or `50`. |
| `assignedSessionCount` | `number` | The number of sessions requested by the admin. |
| `addedCreditUnits` | `number` | Internal 30-min credit units added (`sessionCount × 1` for 25 min, `sessionCount × 2` for 50 min). |
| `isRefund` | `boolean` | `true` if handled as a refund, `false` if added as new sessions. |
| `reactivatedPackage` | `boolean` | `true` if an exhausted (`IsActive = false`) package was reactivated. |
| `oldRemainingHours` | `number` | Balance in hours before the operation. |
| `newRemainingHours` | `number` | Balance in hours after the operation. |
| `remainingSessions` | `number` | Total remaining internal 30-min credit units. |

---

## Error Responses

- **`400 Bad Request`:** Validation error (empty `learnerId`, invalid `duration`/`sessionType`, `sessionCount <= 0`, empty `reason`, or `reason` > 500 chars).
- **`401 Unauthorized` / `403 Forbidden`:** Missing/invalid token or missing `PackagesUpdate` (`603`) permission.
- **`404 Not Found`:** Learner not found, or provided `packageId` does not belong to `learnerId`.

---

## Quick Usage Example (`fetch`)

```ts
export async function assignSessionsToStudent(
  token: string,
  payload: {
    learnerId: string;
    packageId?: string | null;
    duration: 25 | 50;
    sessionCount: number;
    sessionType?: number;
    instructorId?: string | null;
    reason: string;
  }
) {
  const res = await fetch('/api/v1/admin/packages/assign-sessions', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify({
      packageId: null,
      sessionType: 0,
      instructorId: null,
      ...payload,
    }),
  });

  if (!res.ok) {
    throw await res.json();
  }

  return res.json();
}
```
