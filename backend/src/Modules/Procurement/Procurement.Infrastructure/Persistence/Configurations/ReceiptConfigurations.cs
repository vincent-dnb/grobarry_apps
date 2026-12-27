using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Procurement.Domain;

namespace Procurement.Infrastructure.Persistence.Configurations;

public sealed class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("goods_receipts", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.DocumentNumber }).IsUnique();
        builder.Property(e => e.ReferenceNumber).HasMaxLength(100);
        builder.Property(e => e.ReceivedDateUtc).IsRequired();
        builder.Property(e => e.TotalNetAmount).HasPrecision(18, 2);
        builder.Property(e => e.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(200);
        builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(e => e.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.GoodsReceiptId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        builder.ToTable("goods_receipt_items", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.ReceivedQuantity).HasPrecision(18, 3);
        builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        builder.HasIndex(e => new { e.GoodsReceiptId, e.LineNumber }).IsUnique();
        builder.HasOne<PurchaseOrderItem>().WithMany().HasForeignKey(e => e.PurchaseOrderItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Material>().WithMany().HasForeignKey(e => e.MaterialId).OnDelete(DeleteBehavior.Restrict);
    }
}
