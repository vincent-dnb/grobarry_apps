using Microsoft.EntityFrameworkCore;
using Procurement.Domain;
using Shared.Kernel;

namespace Procurement.Infrastructure.Persistence;

public sealed class ProcurementDbContext : DbContext
{
    private readonly Guid _currentTenantId;

    public ProcurementDbContext(DbContextOptions<ProcurementDbContext> options, ITenantProvider tenantProvider)
        : base(options) => _currentTenantId = tenantProvider.TenantId;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<PurchaseRequisition> PurchaseRequisitions => Set<PurchaseRequisition>();
    public DbSet<PurchaseRequisitionItem> PurchaseRequisitionItems => Set<PurchaseRequisitionItem>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptItem> GoodsReceiptItems => Set<GoodsReceiptItem>();
    public DbSet<VendorInvoice> VendorInvoices => Set<VendorInvoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProcurementDbContext).Assembly);

        modelBuilder.Entity<Material>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<Vendor>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<PurchaseRequisition>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<PurchaseRequisitionItem>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<PurchaseOrder>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<PurchaseOrderItem>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<GoodsReceipt>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<GoodsReceiptItem>().HasQueryFilter(e => e.TenantId == _currentTenantId);
        modelBuilder.Entity<VendorInvoice>().HasQueryFilter(e => e.TenantId == _currentTenantId);

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.TenantId == Guid.Empty)
                    entry.Property(nameof(AuditableEntity.TenantId)).CurrentValue = _currentTenantId;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
