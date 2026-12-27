using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Kernel;

namespace Procurement.Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants", "shared");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BusinessName).IsRequired().HasMaxLength(250);
        builder.Property(e => e.TaxRegistrationNumber).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => e.TaxRegistrationNumber).IsUnique();
        builder.Property(e => e.CreatedAtUtc).IsRequired();
    }
}
