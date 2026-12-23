# Admin Invoices — Frontend Integration Guide

This guide explains how the Admin frontend integrates with the **Invoices** endpoints (CRUD + printable A4 PDF) and how invoices are created automatically by the backend.

---

## Base URL & Auth

- **Base Path:** `/api/v1/admin/invoices`
- **Authorization:** Bearer Token (`Admin` or `SubAdmin`)
- **Permissions (`AdminPermission`):**
  - `InvoicesRead` (`1402`) — list, view details, download PDF
  - `InvoicesAdd` (`1403`) — create invoice manually
  - `InvoicesUpdate` (`1404`) — update invoice
  - `InvoicesDelete` (`1405`) — delete (soft-delete) invoice
- **Currency:** Always fixed to **`USD`** on the backend (do not send `currency` in requests).

---

## Invoice Status Enum (`InvoiceStatus`)

| Value | Name | Meaning |
|---|---|---|
| `0` | `Draft` | Draft invoice |
| `1` | `Pending` | Awaiting payment (default on manual create) |
| `2` | `Paid` | Paid (`paidAtUtc` is set automatically) |
| `3` | `Cancelled` | Cancelled |
| `4` | `Refunded` | Refunded |

---

## Endpoints

### 1. List Invoices (Paginated)
- **Method:** `GET /api/v1/admin/invoices`
- **Permission:** `InvoicesRead` (`1402`)
- **Query Params (all optional):**
  - `learnerId` (`uuid`)
  - `status` (`0..4`)
  - `search` (`string`) — searches invoice number / learner name / email
  - `pageNumber` (`number`, default `1`)
  - `pageSize` (`number`, default `10`)

### 2. Get Invoice By ID
- **Method:** `GET /api/v1/admin/invoices/{id}`
- **Permission:** `InvoicesRead` (`1402`)
- **Response (`200 OK`):**
```json
{
  "isSuccess": true,
  "message": "...",
  "data": {
    "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "invoiceNumber": "INV-2026-50781",
    "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "learnerFullName": "Mohamed Saber",
    "learnerEmail": "mohamedsaber@gmail.com",
    "currency": "USD",
    "subTotal": 50.00,
    "discountAmount": 0.00,
    "taxAmount": 0.00,
    "totalAmount": 50.00,
    "status": 2,
    "issuedAtUtc": "2026-12-22T13:00:00Z",
    "dueDateUtc": null,
    "paidAtUtc": "2026-12-22T13:00:00Z",
    "notes": "Auto-generated from package purchase",
    "createdAt": "2026-12-22T13:00:00Z",
    "items": [
      {
        "id": "11111111-1111-1111-1111-111111111111",
        "description": "Package: Private Starter — 5 Lessons (Pilot) (5h)",
        "quantity": 1,
        "unitPrice": 50.00,
        "lineTotal": 50.00
      }
    ]
  }
}
```

### 3. Create Invoice Manually
- **Method:** `POST /api/v1/admin/invoices`
- **Permission:** `InvoicesAdd` (`1403`)
- **Request Body:**
```json
{
  "learnerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "discountAmount": 0,
  "taxAmount": 0,
  "status": 1,
  "dueDateUtc": "2026-12-30T00:00:00Z",
  "notes": "Manual invoice",
  "items": [
    {
      "description": "Private 50-min sessions (4 lessons)",
      "quantity": 4,
      "unitPrice": 15
    }
  ]
}
```
> **Note:** `invoiceNumber`, `currency` (`"USD"`), `subTotal`, `lineTotal`, and `totalAmount` are calculated automatically by the backend.

### 4. Update Invoice
- **Method:** `PUT /api/v1/admin/invoices/{id}`
- **Permission:** `InvoicesUpdate` (`1404`)
- **Request Body:**
```json
{
  "discountAmount": 5,
  "taxAmount": 0,
  "status": 2,
  "dueDateUtc": "2026-12-30T00:00:00Z",
  "notes": "Updated after payment",
  "items": [
    {
      "description": "Private 50-min sessions (4 lessons)",
      "quantity": 4,
      "unitPrice": 15
    }
  ]
}
```
> **Note:** When `status` is changed to `Paid` (`2`) and `paidAtUtc` is null, the backend sets `paidAtUtc` automatically.

### 5. Delete Invoice
- **Method:** `DELETE /api/v1/admin/invoices/{id}`
- **Permission:** `InvoicesDelete` (`1405`)
- **Behavior:** Soft-deletes the invoice.

### 6. Download / Print Invoice PDF (A4)
- **Method:** `GET /api/v1/admin/invoices/{id}/pdf`
- **Permission:** `InvoicesRead` (`1402`)
- **Response:** `application/pdf` binary stream (`INV-2026-XXXXX.pdf`).

---

## Automatic Invoice Generation

Invoices are created **automatically** by the backend (with currency `USD`) when:
1. **Student purchases a package** (`POST /api/v1/learner/packages/subscribe`) → `status: Paid`
2. **Student subscribes to a plan** (`POST /api/v1/learner/subscriptions/subscribe`) → `status: Paid` (includes coupon discount if applied)
3. **Admin assigns or refunds sessions** (`POST /api/v1/admin/packages/assign-sessions`) → `status: Refunded` (for refunds) or `Paid` (for assigned bonus sessions)

---

## Quick Usage Example (`fetch`) — Print/Download PDF

```ts
export async function downloadInvoicePdf(token: string, invoiceId: string) {
  const res = await fetch(`/api/v1/admin/invoices/${invoiceId}/pdf`, {
    method: 'GET',
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  if (!res.ok) {
    throw new Error(`Failed to load PDF (${res.status})`);
  }

  const blob = await res.blob();
  const url = URL.createObjectURL(blob);
  window.open(url, '_blank');
  // Or trigger download:
  // const a = document.createElement('a');
  // a.href = url;
  // a.download = `invoice-${invoiceId}.pdf`;
  // a.click();
}
```
