namespace Shared.Kernel;

public interface ITenantProvider
{
    Guid TenantId { get; }
}
