using Shared.Kernel;

namespace Procurement.Domain;

public sealed class VendorInvoice : AuditableEntity
{
    public string InvoiceNumber { get; private set; } = null!;
    public Guid VendorId { get; private set; }
    public Guid? PurchaseOrderId { get; private set; }
    public Guid? GoodsReceiptId { get; private set; }
    public string? VendorReferenceNumber { get; private set; }
    public decimal NetAmount { get; private set; }
    public VendorInvoiceStatus Status { get; private set; } = VendorInvoiceStatus.PendingVerification;

    private VendorInvoice() { }

    public VendorInvoice(Guid tenantId, string invoiceNumber, Guid vendorId, Guid? purchaseOrderId, Guid? goodsReceiptId,
        string? vendorReferenceNumber, decimal netAmount, string createdBy) : base(tenantId, createdBy)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber)) throw new ArgumentException("Invoice number is required.", nameof(invoiceNumber));
        if (vendorId == Guid.Empty) throw new ArgumentException("Vendor is required.", nameof(vendorId));
        if (netAmount < 0) throw new ArgumentOutOfRangeException(nameof(netAmount), "Net amount cannot be negative.");
        InvoiceNumber = invoiceNumber.Trim();
        VendorId = vendorId;
        PurchaseOrderId = purchaseOrderId;
        GoodsReceiptId = goodsReceiptId;
        VendorReferenceNumber = vendorReferenceNumber?.Trim();
        NetAmount = netAmount;
    }

    public void VerifyAndApprove(string verifiedBy, PurchaseOrder? purchaseOrder, GoodsReceipt? goodsReceipt)
    {
        if (Status != VendorInvoiceStatus.PendingVerification) throw new InvalidOperationException("Only pending invoices can be verified.");
        if (!PurchaseOrderId.HasValue && !GoodsReceiptId.HasValue)
            throw new InvalidOperationException("An invoice must be linked to a purchase order or goods receipt.");
        if (PurchaseOrderId.HasValue && purchaseOrder is null)
            throw new InvalidOperationException("Linked purchase order was not found.");
        if (GoodsReceiptId.HasValue && goodsReceipt is null)
            throw new InvalidOperationException("Linked goods receipt was not found.");
        if (purchaseOrder is not null)
        {
            if (purchaseOrder.Id != PurchaseOrderId) throw new InvalidOperationException("Invoice and purchase order do not match.");
            if (purchaseOrder.VendorId != VendorId) throw new InvalidOperationException("Invoice vendor does not match the purchase order.");
            if (purchaseOrder.TotalNetAmount != NetAmount) throw new InvalidOperationException("Invoice amount does not match the purchase order.");
        }
        if (goodsReceipt is not null)
        {
            if (goodsReceipt.Id != GoodsReceiptId) throw new InvalidOperationException("Invoice and goods receipt do not match.");
            if (goodsReceipt.PurchaseOrderId != PurchaseOrderId) throw new InvalidOperationException("Goods receipt does not match the purchase order.");
            if (goodsReceipt.TotalNetAmount != NetAmount) throw new InvalidOperationException("Invoice amount does not match the goods receipt.");
        }
        Status = VendorInvoiceStatus.Verified;
        MarkUpdated(verifiedBy);
    }
}
