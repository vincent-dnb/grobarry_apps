using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Procurement.Domain;

namespace Procurement.Infrastructure.Persistence.Configurations;

public sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("purchase_orders", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.OrderNumber).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.OrderNumber }).IsUnique();
        builder.Property(e => e.ReferenceDocumentNumber).HasMaxLength(100);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(e => e.TotalNetAmount).HasPrecision(18, 2);
        builder.Property(e => e.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(200);
        builder.HasOne<Vendor>().WithMany().HasForeignKey(e => e.VendorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PurchaseRequisition>().WithMany().HasForeignKey(e => e.PurchaseRequisitionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.ToTable("purchase_order_items", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.MaterialDescription).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Quantity).HasPrecision(18, 3);
        builder.Property(e => e.UnitOfMeasure).IsRequired().HasMaxLength(30);
        builder.Property(e => e.UnitPrice).HasPrecision(18, 2);
        builder.Property(e => e.NetPrice).HasPrecision(18, 2);
        builder.HasIndex(e => new { e.PurchaseOrderId, e.LineNumber }).IsUnique();
        builder.HasOne<Material>().WithMany().HasForeignKey(e => e.MaterialId).OnDelete(DeleteBehavior.Restrict);
    }
}
