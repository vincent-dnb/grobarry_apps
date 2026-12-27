using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Procurement.Domain;

namespace Procurement.Infrastructure.Persistence.Configurations;

public sealed class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("materials", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.MaterialCode).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.UnitOfMeasure).IsRequired().HasMaxLength(30);
        builder.Property(e => e.MaterialType).IsRequired().HasMaxLength(30);
        builder.Property(e => e.MaterialGroup).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.MaterialCode }).IsUnique();
        ConfigureAudit(builder);
    }
    private static void ConfigureAudit<T>(EntityTypeBuilder<T> builder) where T : class
    {
        builder.Property("CreatedBy").IsRequired().HasMaxLength(200);
        builder.Property("CreatedAtUtc").IsRequired();
        builder.Property("UpdatedBy").HasMaxLength(200);
    }
}

public sealed class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("vendors", "procurement");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.VendorCode).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(250);
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.BankAccountNumber).HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.VendorCode }).IsUnique();
        builder.Property(e => e.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(200);
    }
}
