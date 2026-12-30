using Microsoft.EntityFrameworkCore;
using Procurement.Application.Abstractions;
using Procurement.Domain;
using Shared.Kernel;

namespace Procurement.Application;

public sealed class ProcurementService
{
    private readonly IProcurementStore _store;
    private readonly ITenantProvider _tenantProvider;

    public ProcurementService(IProcurementStore store, ITenantProvider tenantProvider)
    {
        _store = store;
        _tenantProvider = tenantProvider;
    }

    public async Task<IReadOnlyList<Material>> GetMaterialsAsync(CancellationToken cancellationToken)
        => await _store.Query<Material>().AsNoTracking().OrderBy(e => e.MaterialCode).ToListAsync(cancellationToken);

    public async Task<PagedResult<Material>> GetMaterialsPageAsync(
        int pageIndex,
        int pageSize,
        string sortBy,
        string sortDirection,
        CancellationToken cancellationToken)
    {
        if (pageIndex < 0) throw new ArgumentOutOfRangeException(nameof(pageIndex), "Page index cannot be negative.");
        if (pageSize is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");
        if (pageIndex > int.MaxValue / pageSize)
            throw new ArgumentOutOfRangeException(nameof(pageIndex), "Page index is too large.");

        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        if (!descending && !sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Sort direction must be 'asc' or 'desc'.", nameof(sortDirection));

        var query = _store.Query<Material>().AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var orderedQuery = sortBy.ToLowerInvariant() switch
        {
            "materialcode" => descending
                ? query.OrderByDescending(material => material.MaterialCode).ThenBy(material => material.Id)
                : query.OrderBy(material => material.MaterialCode).ThenBy(material => material.Id),
            "description" => descending
                ? query.OrderByDescending(material => material.Description).ThenBy(material => material.Id)
                : query.OrderBy(material => material.Description).ThenBy(material => material.Id),
            "unitofmeasure" => descending
                ? query.OrderByDescending(material => material.UnitOfMeasure).ThenBy(material => material.Id)
                : query.OrderBy(material => material.UnitOfMeasure).ThenBy(material => material.Id),
            "materialtype" => descending
                ? query.OrderByDescending(material => material.MaterialType).ThenBy(material => material.Id)
                : query.OrderBy(material => material.MaterialType).ThenBy(material => material.Id),
            "materialgroup" => descending
                ? query.OrderByDescending(material => material.MaterialGroup).ThenBy(material => material.Id)
                : query.OrderBy(material => material.MaterialGroup).ThenBy(material => material.Id),
            _ => throw new ArgumentException("Unsupported material sort field.", nameof(sortBy)),
        };

        var items = await orderedQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Material>(items, totalCount, pageIndex, pageSize);
    }

    public async Task<Material> CreateMaterialAsync(CreateMaterialRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<Material>().AnyAsync(e => e.MaterialCode == request.MaterialCode.Trim(), cancellationToken))
            throw new InvalidOperationException("Material code already exists for this tenant.");
        var material = new Material(_tenantProvider.TenantId, request.MaterialCode, request.Description, request.UnitOfMeasure,
            request.MaterialType, request.MaterialGroup, "api");
        await _store.AddAsync(material, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return material;
    }

    public async Task<Material?> UpdateMaterialAsync(Guid id, UpdateMaterialRequest request, CancellationToken cancellationToken)
    {
        var material = await _store.FindAsync<Material>(id, cancellationToken);
        if (material is null) return null;
        if (await _store.Query<Material>().AnyAsync(e => e.Id != id && e.MaterialCode == request.MaterialCode.Trim(), cancellationToken))
            throw new InvalidOperationException("Material code already exists for this tenant.");
        material.Update(request.MaterialCode, request.Description, request.UnitOfMeasure, request.MaterialType, request.MaterialGroup);
        material.MarkUpdated("api");
        await _store.SaveChangesAsync(cancellationToken);
        return material;
    }

    public async Task<IReadOnlyList<Vendor>> GetVendorsAsync(CancellationToken cancellationToken)
        => await _store.Query<Vendor>().AsNoTracking().OrderBy(e => e.VendorCode).ToListAsync(cancellationToken);

    public async Task<Vendor> CreateVendorAsync(CreateVendorRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<Vendor>().AnyAsync(e => e.VendorCode == request.VendorCode.Trim(), cancellationToken))
            throw new InvalidOperationException("Vendor code already exists for this tenant.");
        var vendor = new Vendor(_tenantProvider.TenantId, request.VendorCode, request.Name, request.Address, request.BankAccountNumber, "api");
        await _store.AddAsync(vendor, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return vendor;
    }

    public async Task<Vendor?> UpdateVendorAsync(Guid id, UpdateVendorRequest request, CancellationToken cancellationToken)
    {
        var vendor = await _store.FindAsync<Vendor>(id, cancellationToken);
        if (vendor is null) return null;
        if (await _store.Query<Vendor>().AnyAsync(e => e.Id != id && e.VendorCode == request.VendorCode.Trim(), cancellationToken))
            throw new InvalidOperationException("Vendor code already exists for this tenant.");
        vendor.Update(request.VendorCode, request.Name, request.Address, request.BankAccountNumber);
        vendor.MarkUpdated("api");
        await _store.SaveChangesAsync(cancellationToken);
        return vendor;
    }

    public async Task<IReadOnlyList<PurchaseRequisition>> GetRequisitionsAsync(CancellationToken cancellationToken)
        => await _store.Query<PurchaseRequisition>().Include(e => e.Items).AsNoTracking().OrderBy(e => e.RequisitionNumber).ToListAsync(cancellationToken);

    public async Task<PurchaseRequisition> CreateRequisitionAsync(CreateRequisitionRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<PurchaseRequisition>().AnyAsync(e => e.RequisitionNumber == request.RequisitionNumber.Trim(), cancellationToken))
            throw new InvalidOperationException("Requisition number already exists for this tenant.");
        if (request.Items.Count == 0) throw new InvalidOperationException("A requisition must contain at least one item.");
        var requisition = new PurchaseRequisition(_tenantProvider.TenantId, request.RequisitionNumber, "api");
        foreach (var item in request.Items)
        {
            if (!await _store.Query<Material>().AnyAsync(e => e.Id == item.MaterialId, cancellationToken))
                throw new InvalidOperationException($"Material {item.MaterialId} was not found.");
            requisition.AddItem(item.LineNumber, item.MaterialId, item.MaterialDescription, item.Quantity, item.UnitOfMeasure,
                item.PreferredVendorId, item.EstimatedNetPrice);
        }
        await _store.AddAsync(requisition, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return requisition;
    }

    public async Task<PurchaseRequisition?> ApproveRequisitionAsync(Guid id, CancellationToken cancellationToken)
    {
        var requisition = await _store.Query<PurchaseRequisition>().Include(e => e.Items).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (requisition is null) return null;
        requisition.Approve("api");
        await _store.SaveChangesAsync(cancellationToken);
        return requisition;
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetPurchaseOrdersAsync(CancellationToken cancellationToken)
        => await _store.Query<PurchaseOrder>().Include(e => e.Items).AsNoTracking().OrderBy(e => e.OrderNumber).ToListAsync(cancellationToken);

    public async Task<PurchaseOrder> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<PurchaseOrder>().AnyAsync(e => e.OrderNumber == request.OrderNumber.Trim(), cancellationToken))
            throw new InvalidOperationException("Purchase order number already exists for this tenant.");
        if (!await _store.Query<Vendor>().AnyAsync(e => e.Id == request.VendorId, cancellationToken))
            throw new InvalidOperationException("Vendor was not found.");
        if (request.Items.Count == 0) throw new InvalidOperationException("A purchase order must contain at least one item.");

        var requisition = request.PurchaseRequisitionId.HasValue
            ? await _store.Query<PurchaseRequisition>().Include(e => e.Items).FirstOrDefaultAsync(e => e.Id == request.PurchaseRequisitionId.Value, cancellationToken)
            : null;
        if (request.PurchaseRequisitionId.HasValue && requisition is null)
            throw new InvalidOperationException("Purchase requisition was not found.");
        if (requisition is not null && requisition.Status != PurchaseRequisitionStatus.Approved)
            throw new InvalidOperationException("The purchase requisition must be approved before converting it to a purchase order.");

        var order = new PurchaseOrder(_tenantProvider.TenantId, request.OrderNumber, request.VendorId, request.PurchaseRequisitionId,
            request.ReferenceDocumentNumber, "api");
        foreach (var item in request.Items)
        {
            if (!await _store.Query<Material>().AnyAsync(e => e.Id == item.MaterialId, cancellationToken))
                throw new InvalidOperationException($"Material {item.MaterialId} was not found.");
            order.AddItem(item.LineNumber, item.MaterialId, item.MaterialDescription, item.Quantity, item.UnitOfMeasure, item.UnitPrice);
        }
        requisition?.MarkConvertedToPo("api");
        await _store.AddAsync(order, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<IReadOnlyList<GoodsReceipt>> GetGoodsReceiptsAsync(CancellationToken cancellationToken)
        => await _store.Query<GoodsReceipt>().Include(e => e.Items).AsNoTracking().OrderBy(e => e.DocumentNumber).ToListAsync(cancellationToken);

    public async Task<GoodsReceipt> CreateGoodsReceiptAsync(CreateGoodsReceiptRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<GoodsReceipt>().AnyAsync(e => e.DocumentNumber == request.DocumentNumber.Trim(), cancellationToken))
            throw new InvalidOperationException("Goods receipt document number already exists for this tenant.");
        var order = await _store.Query<PurchaseOrder>().Include(e => e.Items).FirstOrDefaultAsync(e => e.Id == request.PurchaseOrderId, cancellationToken);
        if (order is null) throw new InvalidOperationException("Purchase order was not found.");
        if (order.Status is PurchaseOrderStatus.Cancelled or PurchaseOrderStatus.Completed)
            throw new InvalidOperationException("Goods receipts cannot be posted against a completed or cancelled purchase order.");
        if (request.Items.Count == 0) throw new InvalidOperationException("A goods receipt must contain at least one item.");

        var receipt = new GoodsReceipt(_tenantProvider.TenantId, request.DocumentNumber, request.PurchaseOrderId,
            request.ReferenceNumber, request.ReceivedDateUtc ?? DateTime.UtcNow, "api");
        foreach (var item in request.Items)
        {
            var poItem = order.Items.FirstOrDefault(e => e.Id == item.PurchaseOrderItemId);
            if (poItem is null) throw new InvalidOperationException($"Purchase order item {item.PurchaseOrderItemId} was not found.");
            if (item.MaterialId != poItem.MaterialId) throw new InvalidOperationException("Goods receipt material does not match the purchase order line.");
            receipt.AddItem(item.LineNumber, item.PurchaseOrderItemId, item.MaterialId, item.ReceivedQuantity, item.NetAmount);
        }

        var fullyReceived = true;
        foreach (var poItem in order.Items)
        {
            var previouslyReceived = await _store.Query<GoodsReceiptItem>()
                .Where(e => e.PurchaseOrderItemId == poItem.Id)
                .SumAsync(e => (decimal?)e.ReceivedQuantity, cancellationToken) ?? 0m;
            var newlyReceived = receipt.Items
                .Where(e => e.PurchaseOrderItemId == poItem.Id)
                .Sum(e => e.ReceivedQuantity);
            if (previouslyReceived + newlyReceived < poItem.Quantity)
            {
                fullyReceived = false;
                break;
            }
        }
        order.UpdateReceiptStatus(fullyReceived, "api");
        await _store.AddAsync(receipt, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return receipt;
    }

    public async Task<IReadOnlyList<VendorInvoice>> GetVendorInvoicesAsync(CancellationToken cancellationToken)
        => await _store.Query<VendorInvoice>().AsNoTracking().OrderBy(e => e.InvoiceNumber).ToListAsync(cancellationToken);

    public async Task<VendorInvoice> CreateVendorInvoiceAsync(CreateVendorInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (await _store.Query<VendorInvoice>().AnyAsync(e => e.InvoiceNumber == request.InvoiceNumber.Trim(), cancellationToken))
            throw new InvalidOperationException("Invoice number already exists for this tenant.");
        if (!await _store.Query<Vendor>().AnyAsync(e => e.Id == request.VendorId, cancellationToken))
            throw new InvalidOperationException("Vendor was not found.");
        var invoice = new VendorInvoice(_tenantProvider.TenantId, request.InvoiceNumber, request.VendorId, request.PurchaseOrderId,
            request.GoodsReceiptId, request.VendorReferenceNumber, request.NetAmount, "api");
        await _store.AddAsync(invoice, cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return invoice;
    }

    public async Task<VendorInvoice?> VerifyInvoiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await _store.FindAsync<VendorInvoice>(id, cancellationToken);
        if (invoice is null) return null;
        PurchaseOrder? order = null;
        GoodsReceipt? receipt = null;
        if (invoice.PurchaseOrderId.HasValue)
            order = await _store.FindAsync<PurchaseOrder>(invoice.PurchaseOrderId.Value, cancellationToken);
        if (invoice.GoodsReceiptId.HasValue)
            receipt = await _store.FindAsync<GoodsReceipt>(invoice.GoodsReceiptId.Value, cancellationToken);
        invoice.VerifyAndApprove("api", order, receipt);
        await _store.SaveChangesAsync(cancellationToken);
        return invoice;
    }
}
