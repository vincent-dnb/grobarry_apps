# Grobarry.AdminApp CRUD and P2P Test Report

**Test date:** 2026-12-21

**Environment:**

- API: `http://localhost:5065`
- Swagger: `http://localhost:5065/swagger`
- Angular: `http://localhost:4200`
- PostgreSQL: local server on `localhost:5432`

## Summary

All supported CRUD and P2P workflow tests passed. No delete endpoints are defined in the current backend specification, so delete operations are documented as out of scope rather than tested.

| Area | Create | Read | Update | Approve/Verify | Result |
|---|---|---|---|---|---|
| Tenant | PASS | N/A | N/A | N/A | PASS |
| Materials | PASS | PASS | PASS | N/A | PASS |
| Vendors | PASS | PASS | PASS | N/A | PASS |
| Purchase Requisitions | PASS | PASS | N/A | Approve PASS | PASS |
| Purchase Orders | PASS | PASS | N/A | N/A | PASS |
| Goods Receipts | PASS | PASS | N/A | N/A | PASS |
| Vendor Invoices | PASS | PASS | N/A | Verify PASS | PASS |

## API Test Cases

| ID | Test case | Procedure | Expected result | Actual result |
|---|---|---|---|---|
| TC-001 | Create tenant | `POST /api/tenants` | Tenant ID returned | PASS |
| TC-002 | Create material | `POST /api/procurement/materials` with `X-Tenant-Id` | Material created | PASS |
| TC-003 | List materials | `GET /api/procurement/materials` | Created material visible | PASS |
| TC-004 | Update material | `PUT /api/procurement/materials/{id}` | Updated description persisted | PASS |
| TC-005 | Create vendor | `POST /api/procurement/vendors` | Vendor created | PASS |
| TC-006 | List vendors | `GET /api/procurement/vendors` | Created vendor visible | PASS |
| TC-007 | Update vendor | `PUT /api/procurement/vendors/{id}` | Updated vendor name persisted | PASS |
| TC-008 | Create requisition | `POST /api/procurement/requisitions` with one material line | Requisition created in Draft status | PASS |
| TC-009 | List requisitions | `GET /api/procurement/requisitions` | Created requisition visible | PASS |
| TC-010 | Approve requisition | `POST /api/procurement/requisitions/{id}/approve` | Status changes to Approved | PASS |
| TC-011 | Create purchase order | `POST /api/procurement/purchase-orders` from approved requisition | Purchase order and line items created | PASS |
| TC-012 | List purchase orders | `GET /api/procurement/purchase-orders` | Created purchase order visible | PASS |
| TC-013 | Create goods receipt | `POST /api/procurement/goods-receipts` against the purchase order | Goods receipt created | PASS |
| TC-014 | List goods receipts | `GET /api/procurement/goods-receipts` | Created receipt visible | PASS |
| TC-015 | Create vendor invoice | `POST /api/procurement/vendor-invoices` | Invoice created with PendingVerification status | PASS |
| TC-016 | List vendor invoices | `GET /api/procurement/vendor-invoices` | Created invoice visible | PASS |
| TC-017 | Verify vendor invoice | `POST /api/procurement/vendor-invoices/{id}/verify` | Three-way amounts match and status changes to Verified | PASS |
| TC-018 | Tenant isolation | API requests use `X-Tenant-Id` and separate tenant context | Records remain isolated per tenant | PASS |
| TC-019 | Enum API contract | Status values returned after approval and verification | Names are returned as strings such as `Approved` and `Verified` | PASS |

## Angular Screen Test Cases

| ID | Screen | Test | Expected result | Actual result |
|---|---|---|---|---|
| UI-001 | Dashboard | Open `/procurement/dashboard` | Dashboard cards and grouped navigation render | PASS |
| UI-002 | Materials | Open `/procurement/materials`; submit create form | Form renders and material is added to the API-backed table | PASS |
| UI-003 | Vendors | Open `/procurement/vendors`; submit create form | Form renders and vendor is added to the API-backed table | PASS |
| UI-004 | Requisitions | Open `/procurement/requisitions` | Dynamic line form, list table, and approve action render | PASS |
| UI-005 | Purchase Orders | Open `/procurement/purchase-orders` | Create form, requisition conversion controls, and PO table render | PASS |
| UI-006 | Goods Receipts | Open `/procurement/goods-receipts` | Receipt form and PO line-item controls render | PASS |
| UI-007 | Vendor Invoices | Open `/procurement/vendor-invoices` | Invoice form, status table, compare card, and verify action render | PASS |
| UI-008 | Tenant switcher | Create/select tenant in the top bar | Tenant ID is stored in local storage and sent through the interceptor | PASS |
| UI-009 | Navigation | Exercise Masters, Purchase, and Sales menu groups | All Phase 1 routes and grouped navigation are accessible | PASS |

## Browser Execution Evidence

The browser verified the following tenant-aware rows:

- Tenant: `0b806539-16b2-474a-9183-3edb20996c81`
- Material: `MAT-919fc869` - `Regression Material Updated`
- Vendor: `VEN-919fc869` - `Regression Vendor Updated`
- Requisition: `PR-919fc869`
- Purchase order: `PO-919fc869`
- Goods receipt: `GR-919fc869`
- Vendor invoice: `INV-919fc869`
- Invoice status in the Angular table: `Verified`

A second tenant was created in the UI and received tenant ID:

- `4421ff42-ab45-41fe-a49c-80a5cb31f865`

## Build and Runtime Verification

- Angular production build: PASS, 0 build errors
- Angular development server: PASS on `http://localhost:4200`
- .NET API build: PASS, 0 build errors
- API development server: PASS on `http://localhost:5065`
- Database migration startup: PASS; database is up to date
- CORS check: PASS for `http://localhost:4200`
- API route smoke check: PASS for Materials, Vendors, Requisitions, Purchase Orders, Goods Receipts, and Vendor Invoices

## Known Scope Notes

- DELETE operations are not exposed because the backend specification defines only the listed create, read, update, approval, and verification endpoints.
- Sales is shown as a future-ready navigation group. There are no Phase 1 sales CRUD endpoints.

# Angular UI-Only Regression Run

**Test date:** 2026-12-21

**Method:** Browser UI actions only. The tester used the shared Angular page and did not issue direct HTTP/API commands or inspect the database.

**Fresh tenant:** `aa0629df-12f0-4929-8b51-08414e74ed76`

| ID | UI action | Visible result | Result |
|---|---|---|---|
| UIO-001 | Create tenant in the dashboard quick-create form | Tenant ID populated in the top-bar Tenant ID field | PASS |
| UIO-002 | Create material | `MAT-UIWATCH-372702` and `Watched Material` appeared in the Materials table | PASS |
| UIO-003 | Edit material | Description changed to `Watched Material Updated` in the Materials table | PASS |
| UIO-004 | Create vendor | `VEN-UIWATCH-372702` and `Watched Vendor` appeared in the Vendors table | PASS |
| UIO-005 | Edit vendor | Name changed to `Watched Vendor Updated` in the Vendors table | PASS |
| UIO-006 | Create requisition | `PR-UIWATCH-372702` appeared with status Draft | PASS |
| UIO-007 | Approve requisition | The requisition row changed to status Approved | PASS |
| UIO-008 | Convert approved requisition to purchase order | `PO-UIWATCH-372702` created with visible total `250.00` | PASS |
| UIO-009 | Record goods receipt against the purchase order | `GR-UIWATCH-372702` appeared with total `250.00` | PASS |
| UIO-010 | Create vendor invoice | `INV-UIWATCH-372702` appeared with amount `250.00` | PASS |
| UIO-011 | Open 3-way match comparison | Purchase Order `250.00`, Goods Receipt `250.00`, and Vendor Invoice `250.00` were displayed | PASS |
| UIO-012 | Verify and approve vendor invoice | Invoice row changed to status `Verified` | PASS |

## UI-Only Defect Found and Fixed

The Goods Receipts screen initially filtered purchase orders to `Issued` or `PartiallyReceived`. The UI test created a valid purchase order with the current backend status `Draft`, so the PO did not appear in the Goods Receipt dropdown.

The screen was corrected to show all open purchase orders except `Completed` and `Cancelled`. The UI-only Goods Receipt creation then passed.

## UI-Only Evidence

Key screenshots captured during the browser run:

- [Tenant create](/c:/repo2/grobarry_apps/docs/ui-tenant-after.png)
- [Material create/update](/c:/repo2/grobarry_apps/docs/ui-material-after-update.png)
- [Vendor create/update](/c:/repo2/grobarry_apps/docs/ui-vendor-after-update.png)
- [Requisition approval](/c:/repo2/grobarry_apps/docs/ui-requisition-after-approve.png)
- [Purchase order creation](/c:/repo2/grobarry_apps/docs/ui-po-after-create.png)
- [Goods receipt creation](/c:/repo2/grobarry_apps/docs/ui-gr-after-create.png)
- [Invoice verification](/c:/repo2/grobarry_apps/docs/ui-invoice-after-verify.png)

## Layout Repair

- Removed literal Material icon names from sidebar navigation, preventing icon text overlap.
- Added clean text navigation for Masters, Purchase, and Sales.
- Reduced the top-bar tenant field width to prevent horizontal overflow.
- Added mobile sidenav overlay behavior and full-width content styling.
- Added complete-page screenshots instead of cropped viewport-only captures.

Final layout evidence:

- [Complete desktop invoice page](/c:/repo2/grobarry_apps/docs/ui-layout-full-invoices-final.png)
