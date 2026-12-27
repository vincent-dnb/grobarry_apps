\# Frontend Specification: Phase 1 Procurement \& Vendor Invoice Portal (Angular)



\## 1. Overview \& Vision

Build a modular, multi-tenant \*\*Procure-to-Pay (P2P) \& Vendor Invoice Portal\*\* web application using \*\*Angular\*\*.

\- \*\*Phase 1 (Current Scope):\*\* Master data UI (`Materials`, `Vendors`) and P2P transactional workflows (`Purchase Requisitions` -> `Purchase Orders` -> `Goods Receipts` -> `Vendor Invoice` 3-way match verification).

\- \*\*Future Phases (Architectural Readiness):\*\* Feature-based lazy-loaded routing so `Inventory` (Phase 2) and `Storefront` (Phase 3) can be added as isolated feature modules without refactoring Phase 1.



\---



\## 2. Tech Stack \& Conventions

\- \*\*Framework:\*\* Latest \*\*Angular\*\* (Standalone Components, Signals for local/reactive state, Typed Reactive Forms).

\- \*\*Styling \& UI:\*\* \*\*Angular Material\*\* or \*\*Tailwind CSS\*\* (clean enterprise dashboard layout with responsive data tables, status badges, and slide-over/modal forms).

\- \*\*HTTP \& State:\*\* Angular `HttpClient` with functional `HttpInterceptor`s for multi-tenancy (`X-Tenant-Id`) and global error handling.

\- \*\*API Integration:\*\* Connects to the .NET backend (`http://localhost:5000/api` or environment-configured base URL).



\---



\## 3. Folder Structure (Feature-Sliced \& Modular)

Mirror the backend Modular Monolith structure using lazy-loaded feature routes:



```text

src/

└── app/

&#x20;   ├── core/                               # App-wide singletons (loaded once)

&#x20;   │   ├── interceptors/

&#x20;   │   │   ├── tenant.interceptor.ts       # Attaches 'X-Tenant-Id' header to every API request

&#x20;   │   │   └── error.interceptor.ts        # Global HTTP error notifications / toast alerts

&#x20;   │   ├── services/

&#x20;   │   │   └── tenant-context.service.ts   # Stores active TenantId (Signal + localStorage)

&#x20;   │   └── layout/

&#x20;   │       ├── main-layout.component.ts    # Sidebar navigation, top header with Tenant switcher

&#x20;   │       └── sidebar-nav.config.ts       # Navigation items (grouped by Procurement, Master Data)

&#x20;   │

&#x20;   ├── shared/                             # Reusable UI \& utilities (no business logic)

&#x20;   │   ├── components/

&#x20;   │   │   ├── status-badge.component.ts   # Color-coded pills (Draft, Approved, Verified, Disputed)

&#x20;   │   │   ├── page-header.component.ts    # Title, breadcrumbs, primary action button

&#x20;   │   │   └── confirm-dialog.component.ts # Reusable confirmation modal

&#x20;   │   └── models/

&#x20;   │       └── api-response.model.ts       # Shared pagination \& error interfaces

&#x20;   │

&#x20;   ├── features/                           # Lazy-loaded domain modules

&#x20;   │   └── procurement/

&#x20;   │       ├── procurement.routes.ts       # Child routes for Phase 1

&#x20;   │       ├── models/                     # TypeScript interfaces matching .NET DTOs

&#x20;   │       │   ├── material.model.ts

&#x20;   │       │   ├── vendor.model.ts

&#x20;   │       │   ├── purchase-requisition.model.ts

&#x20;   │       │   ├── purchase-order.model.ts

&#x20;   │       │   ├── goods-receipt.model.ts

&#x20;   │       │   └── vendor-invoice.model.ts

&#x20;   │       ├── services/                   # Typed API data services

&#x20;   │       │   ├── material.service.ts

&#x20;   │       │   ├── vendor.service.ts

&#x20;   │       │   ├── requisition.service.ts

&#x20;   │       │   ├── purchase-order.service.ts

&#x20;   │       │   ├── goods-receipt.service.ts

&#x20;   │       │   └── vendor-invoice.service.ts

&#x20;   │       └── pages/

&#x20;   │           ├── dashboard/              # P2P summary cards (Pending PRs, Open POs, Unverified Invoices)

&#x20;   │           ├── materials/              # Material list + Create/Edit drawer/modal

&#x20;   │           ├── vendors/                # Vendor list + Create/Edit drawer/modal

&#x20;   │           ├── requisitions/           # Requisition list, dynamic line-item form, Approve action

&#x20;   │           ├── purchase-orders/        # PO list, Create PO (standalone or from Approved PR), detail view

&#x20;   │           ├── goods-receipts/         # GR list, Receive against Open PO form

&#x20;   │           └── vendor-invoices/        # Invoice list, Create Invoice, 3-Way Match Verify view

&#x20;   │

&#x20;   └── app.routes.ts                       # Top-level lazy routes (/procurement, future /inventory, /store)

```



\---



\## 4. Core Multi-Tenancy \& Dev Bootstrap Setup

1\. \*\*`TenantContextService` (`core/services/tenant-context.service.ts`):\*\*

&#x20;  - Holds `currentTenantId = signal<string | null>(localStorage.getItem('tenantId'))`.

&#x20;  - Provides a top-bar \*\*Dev Tenant Switcher / Quick Create Tenant\*\* modal calling `POST /api/tenants` so developers/testers can easily switch between businesses without hardcoding IDs.

2\. \*\*`tenantInterceptor` (`core/interceptors/tenant.interceptor.ts`):\*\*

&#x20;  - Clones every outgoing `/api/procurement/\*` request and injects `X-Tenant-Id: <currentTenantId>`.



\---



\## 5. TypeScript Models (Aligned with Backend Entities)

Create strict TypeScript interfaces matching the clean backend domain names:

\- \*\*`Material`:\*\* `id`, `materialCode`, `description`, `unitOfMeasure`, `materialType`, `materialGroup`

\- \*\*`Vendor`:\*\* `id`, `vendorCode`, `name`, `address?`, `bankAccountNumber?`

\- \*\*`PurchaseRequisition` \& `PurchaseRequisitionItem`:\*\* `id`, `requisitionNumber`, `status` (`'Draft' | 'Approved' | 'ConvertedToPO' | 'Rejected'`), `totalEstimatedAmount`, `items\[]`

\- \*\*`PurchaseOrder` \& `PurchaseOrderItem`:\*\* `id`, `orderNumber`, `vendorId`, `vendorName`, `purchaseRequisitionId?`, `referenceDocumentNumber?`, `status` (`'Draft' | 'Issued' | 'PartiallyReceived' | 'Completed' | 'Cancelled'`), `totalNetAmount`, `items\[]`

\- \*\*`GoodsReceipt` \& `GoodsReceiptItem`:\*\* `id`, `documentNumber`, `purchaseOrderId`, `purchaseOrderNumber`, `referenceNumber?`, `receivedDateUtc`, `totalNetAmount`, `items\[]`

\- \*\*`VendorInvoice`:\*\* `id`, `invoiceNumber`, `vendorId`, `vendorName`, `purchaseOrderId?`, `goodsReceiptId?`, `vendorReferenceNumber?`, `netAmount`, `status` (`'PendingVerification' | 'Verified' | 'Disputed' | 'Paid'`)



\---



\## 6. Key UX \& Form Requirements

1\. \*\*Dynamic Line-Item Forms (`FormArray`):\*\*

&#x20;  - For \*\*Purchase Requisitions\*\*, \*\*Purchase Orders\*\*, and \*\*Goods Receipts\*\*, build reusable reactive `FormArray` tables where users can add/remove line rows.

&#x20;  - Selecting a `Material` from a dropdown auto-populates `MaterialDescription` and `UnitOfMeasure`.

&#x20;  - Auto-calculate row `NetPrice` (`Quantity \* UnitPrice`) and document `TotalNetAmount` reactively using Signals or `valueChanges`.

&#x20;  - Use material theme, switchable color layouts, primary and default is green shade.

&#x20;  - UI should be desktop and mobile friendly.


2\. \*\*Document Conversion \& 3-Way Match UX:\*\*

&#x20;  - \*\*Requisition -> PO:\*\* On an `Approved` Purchase Requisition, provide a \*\*"Convert to PO"\*\* button that pre-fills the Create Purchase Order form with the requisition's items and preferred vendor.

&#x20;  - \*\*PO -> Goods Receipt:\*\* On an `Issued` Purchase Order, provide a \*\*"Record Goods Receipt"\*\* button that pre-fills expected quantities from the PO items.

&#x20;  - \*\*Vendor Invoice Verification:\*\* Show a side-by-side \*\*3-Way Match Comparison Card\*\* (PO Net Amount vs. Goods Receipt Net Amount vs. Vendor Invoice Net Amount) with a \*\*"Verify \& Approve"\*\* button calling `POST /api/procurement/vendor-invoices/{id}/verify`.



\---



\## 7. Execution Instructions for AI Coding Assistant

1\. Scaffold a new standalone Angular workspace (`ng new procurement-portal --standalone --routing --style=scss`).

2\. Set up environment files (`environment.ts`) pointing to the .NET API URL.

3\. Implement `core/` layout, `TenantContextService`, `tenantInterceptor`, and `errorInterceptor`.

4\. Create all TypeScript models and typed HTTP services in `features/procurement/`.

5\. Build the lazy-loaded routes and pages for Dashboard, Materials, Vendors, Requisitions, Purchase Orders, Goods Receipts, and Vendor Invoices.

6\. Ensure responsive tables, loading spinners, empty states, and clear status badges across all views.



