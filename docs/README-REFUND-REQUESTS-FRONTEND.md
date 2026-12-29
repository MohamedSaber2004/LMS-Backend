# Refund Requests — Frontend Integration Guide

## Overview

Currently, package refunds work as a **manual review workflow**:
1. The **Learner** submits a refund request for one of their packages.
2. The **Admin / SubAdmin** reviews the request, transfers the money outside the system (currently manual), and records the decision with a transaction reference.
3. When **Approved**, the package is immediately deactivated and its remaining sessions are zeroed out.
4. When **Rejected**, the package stays active with its remaining balance untouched.

> **Future Payment Gateway Note:** A payment gateway will be integrated later to automate refunds. Keep status badges, transaction reference displays, and approval forms decoupled from "manual transfer" wording so switching to automated gateway refunds later requires minimal UI changes (see [Preparing for Payment Gateway Integration](#preparing-for-payment-gateway-integration)).

---

## Roles & Permissions

| Role | Access |
| --- | --- |
| **Learner** | Submit refund requests for own packages and view own request history. |
| **Admin / SubAdmin** | `FinancesRead` to list/view all requests. `PackagesUpdate` to approve or reject requests. |
| **Instructor** | No access to refund requests. |

---

## Enums

### `RefundRequestStatus`
| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `PendingReview` | Submitted, waiting for admin decision. |
| `2` | `Approved` | Final state. Refund approved and package deactivated/zeroed. |
| `3` | `Rejected` | Final state. Refund rejected; package remains active. |

### `RefundEligibilityType`
Calculated automatically by the backend when the request is created:

| Value | Name | Rule |
| --- | --- | --- |
| `1` | `FullWithin14Days` | No sessions used (`remainingSessions == totalSessions`) **and** within 14 days of purchase (`createdAt`). |
| `2` | `PartialReviewRequired` | At least one session has been used (`remainingSessions < totalSessions`). |
| `3` | `OutsideWindowReviewRequired` | No sessions used, but more than 14 days have passed since purchase. |

---

## API Endpoints

### Learner Endpoints

#### 1. Submit Refund Request
`POST /api/v1/learner/refund-requests`

**Request Body:**
```json
{
  "learnerPackageId": "guid",
  "requestedAmount": 400.00,
  "learnerReason": "I cannot continue the remaining sessions."
}
```

| Field | Type | Required | Rules |
| --- | --- | --- | --- |
| `learnerPackageId` | `guid` | Yes | Must belong to the current learner. |
| `requestedAmount` | `decimal?` | No | If provided, must be `> 0`. If omitted, backend calculates proportionally: `round(totalPrice * remainingSessions / totalSessions, 2)`. |
| `learnerReason` | `string` | Yes | Max 1000 characters. |

**Errors:**
- `400 Bad Request` — Validation failed.
- `404 Not Found` — Package does not exist or does not belong to the learner.
- `409 Conflict` — A `PendingReview` refund request already exists for this package.

---

#### 2. List My Refund Requests
`GET /api/v1/learner/refund-requests?page=1&pageSize=20`

Returns paginated `RefundRequestDto[]` for the authenticated learner.

---

### Admin Endpoints

#### 1. List All Refund Requests
`GET /api/v1/admin/refund-requests`  
**Permission:** `FinancesRead`

**Query Params:**
- `page` (default `1`)
- `pageSize` (default `20`, max `100`)
- `status` (optional: `1 | 2 | 3`)
- `eligibilityType` (optional: `1 | 2 | 3`)
- `learnerId` (optional: `guid`)

#### 2. Get Refund Request Details
`GET /api/v1/admin/refund-requests/{id}`  
**Permission:** `FinancesRead`

#### 3. Approve Refund Request
`POST /api/v1/admin/refund-requests/{id}/approve`  
**Permission:** `PackagesUpdate`

**Request Body:**
```json
{
  "approvedAmount": 400.00,
  "refundTransactionReference": "BANK-TXN-20261229-001",
  "adminDecisionNotes": "Transferred via bank account."
}
```

| Field | Type | Required | Rules |
| --- | --- | --- | --- |
| `approvedAmount` | `decimal` | Yes | Must be `> 0`. |
| `refundTransactionReference` | `string` | Yes | Max 200 characters (proof of refund transfer). |
| `adminDecisionNotes` | `string?` | No | Max 1000 characters. |

**Side Effects:**
- Request status becomes `Approved` (final).
- Package is marked expired/inactive and its `remainingSessions` and `remainingHours` become `0`.
- A negative `AdminAdjustment` entry is added to `PackageCreditTransactions` with the transaction reference.

**Errors:** `400` if status is not `PendingReview` or validation fails; `404` if not found.

#### 4. Reject Refund Request
`POST /api/v1/admin/refund-requests/{id}/reject`  
**Permission:** `PackagesUpdate`

**Request Body:**
```json
{
  "adminDecisionNotes": "Package was fully used."
}
```

| Field | Type | Required | Rules |
| --- | --- | --- | --- |
| `adminDecisionNotes` | `string` | Yes | Max 1000 characters. |

**Side Effects:**
- Request status becomes `Rejected` (final).
- Package is **not** modified.

**Errors:** `400` if status is not `PendingReview` or validation fails; `404` if not found.

---

## Response Model (`RefundRequestDto`)

```json
{
  "id": "guid",
  "learnerId": "guid",
  "learnerName": "Ahmed Ali",
  "learnerPackageId": "guid",
  "packageName": "8 Sessions Plan",
  "packageTotalSessions": 8,
  "packageRemainingSessions": 4,
  "packageTotalPrice": 800.00,
  "requestedAmount": 400.00,
  "approvedAmount": null,
  "status": 1,
  "eligibilityType": 2,
  "learnerReason": "Need to pause my studies.",
  "refundTransactionReference": null,
  "adminDecisionNotes": null,
  "reviewedByUserId": null,
  "reviewedAtUtc": null,
  "createdAt": "2026-12-29T12:00:00Z"
}
```

---

## Frontend Constraints & UX Rules

1. **Prevent duplicate pending requests in UI:** Disable the "Request Refund" button for a package if it already has a request with `status === 1 (PendingReview)`.
2. **Always show eligibility badge** to Admin (`FullWithin14Days`, `PartialReviewRequired`, `OutsideWindowReviewRequired`) to speed up review.
3. **Final states are read-only:** Hide/disable Approve & Reject buttons when `status !== 1`.
4. **Admin validation before submit:**
   - On Approve: require `approvedAmount > 0` and non-empty `refundTransactionReference`. Consider showing a **warning** if `approvedAmount > packageTotalPrice` (backend currently does not enforce this cap).
   - On Reject: require non-empty `adminDecisionNotes`.
5. **Learner validation before submit:**
   - Require `learnerReason`.
   - If allowing custom `requestedAmount`, validate `requestedAmount > 0` (and consider capping/warning against `packageTotalPrice` on the client side).
6. **Rejected requests can be re-submitted:** Backend only blocks duplicates when an existing request is `PendingReview`.
7. **Expired/exhausted packages:** Backend currently accepts refund requests on expired or zero-balance packages for manual review; decide in UX whether to warn or allow learners to submit them.

---

## Preparing for Payment Gateway Integration

When a payment gateway (e.g., Stripe, Paymob, Moyasar, etc.) is added later, the refund flow will evolve from **fully manual** to **automated / hybrid** (some refunds triggered via gateway API, possibly settled asynchronously via webhooks).

To make that transition painless on the frontend:

1. **Use generic status mapping (don't hardcode only 3 statuses in switch statements):**
   - Have a fallback renderer for future statuses such as `Processing`, `Failed`, or `Refunded` (e.g., async gateway payouts).
2. **Treat `refundTransactionReference` as a generic reference:**
   - Label it **"Transaction / Refund Reference"** instead of "Bank Transfer Number" so it seamlessly holds either a manual bank reference today or a gateway refund ID (e.g., `re_...`) tomorrow.
3. **Keep the Approve action flexible:**
   - Wrap the approve dialog in a reusable component so later you can toggle between:
     - **Manual Refund** (`refundTransactionReference` required)
     - **Automatic Gateway Refund** (reference returned by the gateway backend, no manual input needed).
4. **Do not assume immediate balance finality for async flows:**
   - Today `POST /approve` finishes synchronously. With a gateway, the response may return a pending/processing state until a webhook confirms settlement — design the UI to refetch request status and package balance (`GET /api/v1/learner/packages/my-balances`) after action.
5. **Plan for extra optional fields in `RefundRequestDto`:**
   - Read DTO fields defensively so future additions like `refundMethod`, `gatewayProvider`, `gatewayStatus`, or `failureReason` don't break existing screens.
