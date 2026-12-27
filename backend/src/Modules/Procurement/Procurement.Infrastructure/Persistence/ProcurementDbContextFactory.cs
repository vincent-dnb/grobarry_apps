using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Shared.Kernel;

namespace Procurement.Infrastructure.Persistence;

public sealed class ProcurementDbContextFactory : IDesignTimeDbContextFactory<ProcurementDbContext>
{
    public ProcurementDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ProcurementDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=procurement_portal;Username=postgres;Password=postgres")
            .Options;
        return new ProcurementDbContext(options, new DesignTimeTenantProvider());
    }

    private sealed class DesignTimeTenantProvider : ITenantProvider
    {
        public Guid TenantId { get; } = Guid.Parse("11111111-1111-1111-1111-111111111111");
    }
}
