\# Project Specification: Phase 1 Procurement \& Vendor Invoice Portal (.NET + PostgreSQL)



\## 1. Overview \& Vision

Build a multi-tenant \*\*Procure-to-Pay (P2P) \& Vendor Invoice Portal\*\* backend API using \*\*.NET (C#)\*\* and \*\*PostgreSQL\*\*. 

\- \*\*Phase 1 (Current Scope):\*\* Master data management (`Material`, `Vendor`) and P2P transactional workflow (`PurchaseRequisition` -> `PurchaseOrder` -> `GoodsReceipt` -> `VendorInvoice` verification).

\- \*\*Future Phases (Architectural Readiness):\*\* Will evolve into a store inventory management product (Phase 2: `GoodsReceipt` increases stock) and an online seller storefront (Phase 3: finished goods sold to customers).



\---



\## 2. Architecture \& Tech Stack

\- \*\*Architecture:\*\* Modular Monolith following \*\*Clean Architecture\*\* and \*\*Domain-Driven Design (DDD)\*\* principles.

\- \*\*Framework:\*\* .NET 8/9 Web API (C#).

\- \*\*Database:\*\* Native local \*\*PostgreSQL\*\* (no Docker dependency).

\- \*\*ORM \& Migrations:\*\* \*\*Entity Framework Core\*\* with \*\*Npgsql.EntityFrameworkCore.PostgreSQL\*\* (Code-First Migrations committed to Git).

\- \*\*Database Schema Isolation:\*\* Use PostgreSQL schema `procurement` for Phase 1 tables and `shared` for tenants.

\- \*\*Multi-Tenancy:\*\* Every entity (except `Tenant`) includes `TenantId`. Enforce tenant isolation via EF Core Global Query Filters.



\---



\## 3. Solution \& Folder Structure

Create the following solution structure:



```text

src/

├── Shared/

│   └── Shared.Kernel/                  # Base classes (AuditableEntity), Tenant entity, ITenantProvider, Domain Events

├── Modules/

│   └── Procurement/

│       ├── Procurement.Domain/         # Pure C# Entities, Enums, Domain logic (ZERO EF Core dependencies)

│       ├── Procurement.Application/    # Use Cases / CQRS handlers, DTOs, Repository interfaces, Validators

│       ├── Procurement.Infrastructure/ # ProcurementDbContext, Fluent API Configurations, EF Migrations, Repositories

│       └── Procurement.Api/            # REST Controllers / Minimal API endpoints for Procurement

└── Host.Api/                           # Entry point, Program.cs, DI wiring, Swagger/OpenAPI, Auto-migration on startup

```



\---



\## 4. Database \& Git Workflow Rules (No Docker)

1\. \*\*Git-Tracked Schema:\*\* All schema changes must be generated via `dotnet ef migrations add <MigrationName>` inside `Procurement.Infrastructure` and committed to Git.

2\. \*\*Startup Migration:\*\* In `Host.Api/Program.cs`, run `dbContext.Database.Migrate()` automatically when `app.Environment.IsDevelopment()`.

3\. \*\*Credentials Safety:\*\* 

&#x20;  - Commit `appsettings.Development.template.json` with a placeholder connection string.

&#x20;  - Add `appsettings.Development.json` to `.gitignore`.

&#x20;  - Use .NET User Secrets (`ConnectionStrings:DefaultConnection`) for local PostgreSQL credentials.



\---



\## 5. Domain Model Specifications (Clean Naming)

Translate SAP-style P2P concepts into clean, readable C# entities and snake\_case PostgreSQL tables/columns. Keep Domain entities completely free of EF Core data annotations.



\### 5.1 Base Classes (`Shared.Kernel`)

\- \*\*`Tenant`\*\*: `Id` (Guid), `BusinessName` (string), `TaxRegistrationNumber` (string), `CreatedAtUtc` (DateTime).

\- \*\*`AuditableEntity`\*\* (Abstract):

&#x20; - `Id` (Guid)

&#x20; - `TenantId` (Guid)

&#x20; - `CreatedAtUtc` (DateTime)

&#x20; - `CreatedBy` (string)

&#x20; - `UpdatedAtUtc` (DateTime?)

&#x20; - `UpdatedBy` (string?)



\### 5.2 Master Data (`Procurement.Domain`)

1\. \*\*`Material`\*\* (Table: `procurement.materials`)

&#x20;  - `MaterialCode` (string, unique per Tenant)

&#x20;  - `Description` (string)

&#x20;  - `UnitOfMeasure` (string, e.g., `PCS`, `KG`, `BOX`)

&#x20;  - `MaterialType` (string, e.g., `RAW`, `FIN`, `SERV`)

&#x20;  - `MaterialGroup` (string)

2\. \*\*`Vendor`\*\* (Table: `procurement.vendors`)

&#x20;  - `VendorCode` (string, unique per Tenant)

&#x20;  - `Name` (string)

&#x20;  - `Address` (string?)

&#x20;  - `BankAccountNumber` (string?)



\### 5.3 Transactional Entities (`Procurement.Domain`)

Split document headers and line items into separate tables using private backing fields (`\_items`) and encapsulated domain methods to enforce business rules and total recalculations.



3\. \*\*`PurchaseRequisition`\*\* \& \*\*`PurchaseRequisitionItem`\*\* (Tables: `procurement.purchase\_requisitions`, `procurement.purchase\_requisition\_items`)

&#x20;  - Header: `RequisitionNumber` (string, unique per Tenant), `Status` (Enum: `Draft`, `Approved`, `ConvertedToPO`, `Rejected`), `TotalEstimatedAmount` (decimal).

&#x20;  - Item: `PurchaseRequisitionId` (Guid), `LineNumber` (int), `MaterialId` (Guid), `MaterialDescription` (string), `Quantity` (decimal), `UnitOfMeasure` (string), `PreferredVendorId` (Guid?), `EstimatedNetPrice` (decimal).



4\. \*\*`PurchaseOrder`\*\* \& \*\*`PurchaseOrderItem`\*\* (Tables: `procurement.purchase\_orders`, `procurement.purchase\_order\_items`)

&#x20;  - Header: `OrderNumber` (string, unique per Tenant), `VendorId` (Guid), `PurchaseRequisitionId` (Guid?), `ReferenceDocumentNumber` (string?), `Status` (Enum: `Draft`, `Issued`, `PartiallyReceived`, `Completed`, `Cancelled`), `TotalNetAmount` (decimal).

&#x20;  - Item: `PurchaseOrderId` (Guid), `LineNumber` (int), `MaterialId` (Guid), `MaterialDescription` (string), `Quantity` (decimal), `UnitOfMeasure` (string), `UnitPrice` (decimal), `NetPrice` (decimal = `Quantity \* UnitPrice`).



5\. \*\*`GoodsReceipt`\*\* \& \*\*`GoodsReceiptItem`\*\* (Tables: `procurement.goods\_receipts`, `procurement.goods\_receipt\_items`)

&#x20;  - Header: `DocumentNumber` (string, unique per Tenant), `PurchaseOrderId` (Guid), `ReferenceNumber` (string?), `ReceivedDateUtc` (DateTime), `TotalNetAmount` (decimal).

&#x20;  - Item: `GoodsReceiptId` (Guid), `LineNumber` (int), `PurchaseOrderItemId` (Guid), `MaterialId` (Guid), `ReceivedQuantity` (decimal), `NetAmount` (decimal).



6\. \*\*`VendorInvoice`\*\* (Table: `procurement.vendor\_invoices`)

&#x20;  - Fields: `InvoiceNumber` (string, unique per Tenant), `VendorId` (Guid), `PurchaseOrderId` (Guid?), `GoodsReceiptId` (Guid?), `VendorReferenceNumber` (string?), `NetAmount` (decimal), `Status` (Enum: `PendingVerification`, `Verified`, `Disputed`, `Paid`).

&#x20;  - Behavior: Include domain method `VerifyAndApprove(string verifiedBy)` that validates amounts against linked `GoodsReceipt` / `PurchaseOrder` (3-way matching) before marking as `Verified`.



\---



\## 6. EF Core Fluent API Rules (`Procurement.Infrastructure`)

\- Implement `IEntityTypeConfiguration<T>` for every entity in `Procurement.Infrastructure/Persistence/Configurations/`.

\- Map all C# `Enum` properties using `.HasConversion<string>()` with max length `30`.

\- Configure decimal precisions explicitly:

&#x20; - Monetary fields (`UnitPrice`, `NetPrice`, `NetAmount`, `TotalNetAmount`): `.HasPrecision(18, 2)`

&#x20; - Quantity fields (`Quantity`, `ReceivedQuantity`): `.HasPrecision(18, 3)`

\- Use `DeleteBehavior.Restrict` for foreign keys pointing to `Vendor`, `Material`, `PurchaseOrder`, and `GoodsReceipt`.

\- Use `DeleteBehavior.Cascade` for header-to-line-item relationships (`PurchaseRequisition` -> `Items`, `PurchaseOrder` -> `Items`, `GoodsReceipt` -> `Items`).

\- Apply `HasQueryFilter(e => e.TenantId == \_currentTenantId)` on all `AuditableEntity` types in `ProcurementDbContext`.



\---



\## 7. Phase 1 API Endpoints to Scaffold

Implement RESTful endpoints in `Procurement.Api` (grouped under `/api/procurement/...`):

1\. \*\*Tenants (Dev Bootstrap):\*\* `POST /api/tenants` (create tenant \& return `TenantId` for testing via `X-Tenant-Id` header).

2\. \*\*Materials:\*\* `GET`, `POST`, `PUT` `/api/procurement/materials`

3\. \*\*Vendors:\*\* `GET`, `POST`, `PUT` `/api/procurement/vendors`

4\. \*\*Purchase Requisitions:\*\* `GET`, `POST` `/api/procurement/requisitions`, `POST /api/procurement/requisitions/{id}/approve`

5\. \*\*Purchase Orders:\*\* `GET`, `POST` `/api/procurement/purchase-orders` (from scratch or from an approved requisition)

6\. \*\*Goods Receipts:\*\* `GET`, `POST` `/api/procurement/goods-receipts` (against an open Purchase Order)

7\. \*\*Vendor Invoices:\*\* `GET`, `POST` `/api/procurement/vendor-invoices`, `POST /api/procurement/vendor-invoices/{id}/verify`



\---



\## 8. Execution Instructions for AI Coding Assistant

1\. Scaffold the .NET solution and class libraries matching Section 3.

2\. Install required NuGet packages (`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`, `Swashbuckle.AspNetCore`).

3\. Implement `Shared.Kernel` with `ITenantProvider` (reading `X-Tenant-Id` HTTP header with a fallback dev tenant ID) and `AuditableEntity`.

4\. Implement all entities and business rules in `Procurement.Domain`.

5\. Implement `ProcurementDbContext` and Fluent API configurations in `Procurement.Infrastructure`.

6\. Create the initial EF Core migration (`InitialProcurementSchema`).

7\. Implement Application services/handlers and API controllers with Swagger enabled.



