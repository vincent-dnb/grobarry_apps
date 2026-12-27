using Shared.Kernel;

namespace Procurement.Domain;

public sealed class PurchaseOrder : AuditableEntity
{
    private readonly List<PurchaseOrderItem> _items = new();
    public string OrderNumber { get; private set; } = null!;
    public Guid VendorId { get; private set; }
    public Guid? PurchaseRequisitionId { get; private set; }
    public string? ReferenceDocumentNumber { get; private set; }
    public PurchaseOrderStatus Status { get; private set; } = PurchaseOrderStatus.Draft;
    public decimal TotalNetAmount { get; private set; }
    public IReadOnlyCollection<PurchaseOrderItem> Items => _items.AsReadOnly();

    private PurchaseOrder() { }

    public PurchaseOrder(Guid tenantId, string orderNumber, Guid vendorId, Guid? purchaseRequisitionId,
        string? referenceDocumentNumber, string createdBy) : base(tenantId, createdBy)
    {
        if (string.IsNullOrWhiteSpace(orderNumber)) throw new ArgumentException("Order number is required.", nameof(orderNumber));
        if (vendorId == Guid.Empty) throw new ArgumentException("Vendor is required.", nameof(vendorId));
        OrderNumber = orderNumber.Trim();
        VendorId = vendorId;
        PurchaseRequisitionId = purchaseRequisitionId;
        ReferenceDocumentNumber = referenceDocumentNumber?.Trim();
    }

    public PurchaseOrderItem AddItem(int lineNumber, Guid materialId, string materialDescription, decimal quantity,
        string unitOfMeasure, decimal unitPrice)
    {
        if (Status != PurchaseOrderStatus.Draft) throw new InvalidOperationException("Items can only be added to a draft purchase order.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        if (_items.Any(i => i.LineNumber == lineNumber)) throw new InvalidOperationException("Line number must be unique.");
        var item = new PurchaseOrderItem(Id, TenantId, lineNumber, materialId, materialDescription, quantity, unitOfMeasure, unitPrice);
        _items.Add(item);
        RecalculateTotal();
        return item;
    }

    public void Issue(string updatedBy)
    {
        if (Status != PurchaseOrderStatus.Draft) throw new InvalidOperationException("Only draft purchase orders can be issued.");
        if (_items.Count == 0) throw new InvalidOperationException("An issued purchase order must contain at least one item.");
        Status = PurchaseOrderStatus.Issued;
        MarkUpdated(updatedBy);
    }

    public void UpdateReceiptStatus(bool fullyReceived, string updatedBy)
    {
        if (Status is PurchaseOrderStatus.Completed or PurchaseOrderStatus.Cancelled) return;
        Status = fullyReceived ? PurchaseOrderStatus.Completed : PurchaseOrderStatus.PartiallyReceived;
        MarkUpdated(updatedBy);
    }

    private void RecalculateTotal() => TotalNetAmount = _items.Sum(i => i.NetPrice);
}

public sealed class PurchaseOrderItem : AuditableEntity
{
    public Guid PurchaseOrderId { get; private set; }
    public int LineNumber { get; private set; }
    public Guid MaterialId { get; private set; }
    public string MaterialDescription { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = null!;
    public decimal UnitPrice { get; private set; }
    public decimal NetPrice { get; private set; }

    private PurchaseOrderItem() { }

    internal PurchaseOrderItem(Guid purchaseOrderId, Guid tenantId, int lineNumber, Guid materialId, string materialDescription,
        decimal quantity, string unitOfMeasure, decimal unitPrice) : base(tenantId, "system")
    {
        PurchaseOrderId = purchaseOrderId;
        LineNumber = lineNumber;
        MaterialId = materialId;
        MaterialDescription = materialDescription.Trim();
        Quantity = quantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        UnitPrice = unitPrice;
        NetPrice = quantity * unitPrice;
    }
}
