using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Procurement.Domain;

namespace Procurement.Infrastructure.Persistence.Configurations;

public sealed class PurchaseRequisitionConfiguration : IEntityTypeConfiguration<PurchaseRequisition>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisition> builder)
    {
        builder.ToTable("purchase_requisitions", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.RequisitionNumber).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.RequisitionNumber }).IsUnique();
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(e => e.TotalEstimatedAmount).HasPrecision(18, 2);
        builder.Property(e => e.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(200);
        builder.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.PurchaseRequisitionId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class PurchaseRequisitionItemConfiguration : IEntityTypeConfiguration<PurchaseRequisitionItem>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisitionItem> builder)
    {
        builder.ToTable("purchase_requisition_items", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.MaterialDescription).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Quantity).HasPrecision(18, 3);
        builder.Property(e => e.UnitOfMeasure).IsRequired().HasMaxLength(30);
        builder.Property(e => e.EstimatedNetPrice).HasPrecision(18, 2);
        builder.HasIndex(e => new { e.PurchaseRequisitionId, e.LineNumber }).IsUnique();
        builder.HasOne<Material>().WithMany().HasForeignKey(e => e.MaterialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Vendor>().WithMany().HasForeignKey(e => e.PreferredVendorId).OnDelete(DeleteBehavior.Restrict);
    }
}
