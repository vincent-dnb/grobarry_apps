using Shared.Kernel;

namespace Procurement.Domain;

public sealed class GoodsReceipt : AuditableEntity
{
    private readonly List<GoodsReceiptItem> _items = new();
    public string DocumentNumber { get; private set; } = null!;
    public Guid PurchaseOrderId { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public DateTime ReceivedDateUtc { get; private set; }
    public decimal TotalNetAmount { get; private set; }
    public IReadOnlyCollection<GoodsReceiptItem> Items => _items.AsReadOnly();

    private GoodsReceipt() { }

    public GoodsReceipt(Guid tenantId, string documentNumber, Guid purchaseOrderId, string? referenceNumber, DateTime receivedDateUtc, string createdBy)
        : base(tenantId, createdBy)
    {
        if (string.IsNullOrWhiteSpace(documentNumber)) throw new ArgumentException("Document number is required.", nameof(documentNumber));
        if (purchaseOrderId == Guid.Empty) throw new ArgumentException("Purchase order is required.", nameof(purchaseOrderId));
        DocumentNumber = documentNumber.Trim();
        PurchaseOrderId = purchaseOrderId;
        ReferenceNumber = referenceNumber?.Trim();
        ReceivedDateUtc = receivedDateUtc == default ? DateTime.UtcNow : receivedDateUtc.ToUniversalTime();
    }

    public GoodsReceiptItem AddItem(int lineNumber, Guid purchaseOrderItemId, Guid materialId, decimal receivedQuantity, decimal netAmount)
    {
        if (receivedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(receivedQuantity), "Received quantity must be greater than zero.");
        if (netAmount < 0) throw new ArgumentOutOfRangeException(nameof(netAmount), "Net amount cannot be negative.");
        if (_items.Any(i => i.LineNumber == lineNumber)) throw new InvalidOperationException("Line number must be unique.");
        var item = new GoodsReceiptItem(Id, TenantId, lineNumber, purchaseOrderItemId, materialId, receivedQuantity, netAmount);
        _items.Add(item);
        RecalculateTotal();
        return item;
    }

    private void RecalculateTotal() => TotalNetAmount = _items.Sum(i => i.NetAmount);
}

public sealed class GoodsReceiptItem : AuditableEntity
{
    public Guid GoodsReceiptId { get; private set; }
    public int LineNumber { get; private set; }
    public Guid PurchaseOrderItemId { get; private set; }
    public Guid MaterialId { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public decimal NetAmount { get; private set; }

    private GoodsReceiptItem() { }

    internal GoodsReceiptItem(Guid goodsReceiptId, Guid tenantId, int lineNumber, Guid purchaseOrderItemId, Guid materialId,
        decimal receivedQuantity, decimal netAmount) : base(tenantId, "system")
    {
        GoodsReceiptId = goodsReceiptId;
        LineNumber = lineNumber;
        PurchaseOrderItemId = purchaseOrderItemId;
        MaterialId = materialId;
        ReceivedQuantity = receivedQuantity;
        NetAmount = netAmount;
    }
}
