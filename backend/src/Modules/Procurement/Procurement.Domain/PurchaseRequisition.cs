using Shared.Kernel;

namespace Procurement.Domain;

public sealed class PurchaseRequisition : AuditableEntity
{
    private readonly List<PurchaseRequisitionItem> _items = new();
    public string RequisitionNumber { get; private set; } = null!;
    public PurchaseRequisitionStatus Status { get; private set; } = PurchaseRequisitionStatus.Draft;
    public decimal TotalEstimatedAmount { get; private set; }
    public IReadOnlyCollection<PurchaseRequisitionItem> Items => _items.AsReadOnly();

    private PurchaseRequisition() { }

    public PurchaseRequisition(Guid tenantId, string requisitionNumber, string createdBy)
        : base(tenantId, createdBy)
    {
        if (string.IsNullOrWhiteSpace(requisitionNumber)) throw new ArgumentException("Requisition number is required.", nameof(requisitionNumber));
        RequisitionNumber = requisitionNumber.Trim();
    }

    public PurchaseRequisitionItem AddItem(int lineNumber, Guid materialId, string materialDescription, decimal quantity,
        string unitOfMeasure, Guid? preferredVendorId, decimal estimatedNetPrice)
    {
        if (Status != PurchaseRequisitionStatus.Draft) throw new InvalidOperationException("Items can only be added to a draft requisition.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (estimatedNetPrice < 0) throw new ArgumentOutOfRangeException(nameof(estimatedNetPrice), "Estimated net price cannot be negative.");
        if (_items.Any(i => i.LineNumber == lineNumber)) throw new InvalidOperationException("Line number must be unique.");
        var item = new PurchaseRequisitionItem(Id, TenantId, lineNumber, materialId, materialDescription, quantity, unitOfMeasure, preferredVendorId, estimatedNetPrice);
        _items.Add(item);
        RecalculateTotal();
        return item;
    }

    public void Approve(string approvedBy)
    {
        if (Status != PurchaseRequisitionStatus.Draft) throw new InvalidOperationException("Only draft requisitions can be approved.");
        if (_items.Count == 0) throw new InvalidOperationException("An approved requisition must contain at least one item.");
        Status = PurchaseRequisitionStatus.Approved;
        MarkUpdated(approvedBy);
    }

    public void MarkConvertedToPo(string updatedBy)
    {
        if (Status != PurchaseRequisitionStatus.Approved) throw new InvalidOperationException("Only an approved requisition can be converted to a purchase order.");
        Status = PurchaseRequisitionStatus.ConvertedToPO;
        MarkUpdated(updatedBy);
    }

    private void RecalculateTotal() => TotalEstimatedAmount = _items.Sum(i => i.Quantity * i.EstimatedNetPrice);
}

public sealed class PurchaseRequisitionItem : AuditableEntity
{
    public Guid PurchaseRequisitionId { get; private set; }
    public int LineNumber { get; private set; }
    public Guid MaterialId { get; private set; }
    public string MaterialDescription { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = null!;
    public Guid? PreferredVendorId { get; private set; }
    public decimal EstimatedNetPrice { get; private set; }

    private PurchaseRequisitionItem() { }

    internal PurchaseRequisitionItem(Guid requisitionId, Guid tenantId, int lineNumber, Guid materialId, string materialDescription,
        decimal quantity, string unitOfMeasure, Guid? preferredVendorId, decimal estimatedNetPrice)
        : base(tenantId, "system")
    {
        PurchaseRequisitionId = requisitionId;
        LineNumber = lineNumber;
        MaterialId = materialId;
        MaterialDescription = materialDescription.Trim();
        Quantity = quantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        PreferredVendorId = preferredVendorId;
        EstimatedNetPrice = estimatedNetPrice;
    }
}
