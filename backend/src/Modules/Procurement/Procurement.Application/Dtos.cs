namespace Procurement.Application;

public sealed record CreateTenantRequest(string BusinessName, string TaxRegistrationNumber);
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int PageIndex, int PageSize);
public sealed record CreateMaterialRequest(string MaterialCode, string Description, string UnitOfMeasure, string MaterialType, string MaterialGroup);
public sealed record UpdateMaterialRequest(string MaterialCode, string Description, string UnitOfMeasure, string MaterialType, string MaterialGroup);
public sealed record CreateVendorRequest(string VendorCode, string Name, string? Address, string? BankAccountNumber);
public sealed record UpdateVendorRequest(string VendorCode, string Name, string? Address, string? BankAccountNumber);

public sealed record RequisitionItemRequest(int LineNumber, Guid MaterialId, string MaterialDescription, decimal Quantity,
    string UnitOfMeasure, Guid? PreferredVendorId, decimal EstimatedNetPrice);
public sealed record CreateRequisitionRequest(string RequisitionNumber, IReadOnlyCollection<RequisitionItemRequest> Items);

public sealed record PurchaseOrderItemRequest(int LineNumber, Guid MaterialId, string MaterialDescription, decimal Quantity,
    string UnitOfMeasure, decimal UnitPrice);
public sealed record CreatePurchaseOrderRequest(string OrderNumber, Guid VendorId, Guid? PurchaseRequisitionId,
    string? ReferenceDocumentNumber, IReadOnlyCollection<PurchaseOrderItemRequest> Items);

public sealed record GoodsReceiptItemRequest(int LineNumber, Guid PurchaseOrderItemId, Guid MaterialId, decimal ReceivedQuantity, decimal NetAmount);
public sealed record CreateGoodsReceiptRequest(string DocumentNumber, Guid PurchaseOrderId, string? ReferenceNumber,
    DateTime? ReceivedDateUtc, IReadOnlyCollection<GoodsReceiptItemRequest> Items);

public sealed record CreateVendorInvoiceRequest(string InvoiceNumber, Guid VendorId, Guid? PurchaseOrderId,
    Guid? GoodsReceiptId, string? VendorReferenceNumber, decimal NetAmount);
