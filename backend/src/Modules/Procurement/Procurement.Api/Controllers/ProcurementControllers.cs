using Microsoft.AspNetCore.Mvc;
using Procurement.Application;
using Procurement.Domain;
using Procurement.Infrastructure.Persistence;
using Shared.Kernel;

namespace Procurement.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public sealed class TenantsController : ControllerBase
{
    private readonly ProcurementDbContext _dbContext;
    public TenantsController(ProcurementDbContext dbContext) => _dbContext = dbContext;

    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var tenant = new Tenant(request.BusinessName, request.TaxRegistrationNumber);
        _dbContext.Tenants.Add(tenant);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { tenantId = tenant.Id });
    }
}

[ApiController]
[Route("api/procurement/materials")]
public sealed class MaterialsController : ControllerBase
{
    private readonly ProcurementService _service;
    public MaterialsController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Material>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetMaterialsAsync(cancellationToken));

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Material>>> GetPage(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 5,
        [FromQuery] string sortBy = "materialCode",
        [FromQuery] string sortDirection = "asc",
        CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await _service.GetMaterialsPageAsync(
                pageIndex, pageSize, sortBy, sortDirection, cancellationToken));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<Material>> Create(CreateMaterialRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreateMaterialAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Material>> Update(Guid id, UpdateMaterialRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var material = await _service.UpdateMaterialAsync(id, request, cancellationToken);
            return material is null ? NotFound() : Ok(material);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }
}

[ApiController]
[Route("api/procurement/vendors")]
public sealed class VendorsController : ControllerBase
{
    private readonly ProcurementService _service;
    public VendorsController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Vendor>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetVendorsAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<Vendor>> Create(CreateVendorRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreateVendorAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Vendor>> Update(Guid id, UpdateVendorRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var vendor = await _service.UpdateVendorAsync(id, request, cancellationToken);
            return vendor is null ? NotFound() : Ok(vendor);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }
}

[ApiController]
[Route("api/procurement/requisitions")]
public sealed class RequisitionsController : ControllerBase
{
    private readonly ProcurementService _service;
    public RequisitionsController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PurchaseRequisition>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetRequisitionsAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<PurchaseRequisition>> Create(CreateRequisitionRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreateRequisitionAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<PurchaseRequisition>> Approve(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var requisition = await _service.ApproveRequisitionAsync(id, cancellationToken);
            return requisition is null ? NotFound() : Ok(requisition);
        }
        catch (InvalidOperationException exception) { return BadRequest(new { error = exception.Message }); }
    }
}

[ApiController]
[Route("api/procurement/purchase-orders")]
public sealed class PurchaseOrdersController : ControllerBase
{
    private readonly ProcurementService _service;
    public PurchaseOrdersController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrder>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetPurchaseOrdersAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<PurchaseOrder>> Create(CreatePurchaseOrderRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreatePurchaseOrderAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }
}

[ApiController]
[Route("api/procurement/goods-receipts")]
public sealed class GoodsReceiptsController : ControllerBase
{
    private readonly ProcurementService _service;
    public GoodsReceiptsController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GoodsReceipt>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetGoodsReceiptsAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<GoodsReceipt>> Create(CreateGoodsReceiptRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreateGoodsReceiptAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }
}

[ApiController]
[Route("api/procurement/vendor-invoices")]
public sealed class VendorInvoicesController : ControllerBase
{
    private readonly ProcurementService _service;
    public VendorInvoicesController(ProcurementService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VendorInvoice>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetVendorInvoicesAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<VendorInvoice>> Create(CreateVendorInvoiceRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.CreateVendorInvoiceAsync(request, cancellationToken)); }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        { return BadRequest(new { error = exception.Message }); }
    }

    [HttpPost("{id:guid}/verify")]
    public async Task<ActionResult<VendorInvoice>> Verify(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var invoice = await _service.VerifyInvoiceAsync(id, cancellationToken);
            return invoice is null ? NotFound() : Ok(invoice);
        }
        catch (InvalidOperationException exception) { return BadRequest(new { error = exception.Message }); }
    }
}
