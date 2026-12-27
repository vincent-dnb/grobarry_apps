namespace Shared.Kernel;

public abstract class AuditableEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid TenantId { get; protected set; }
    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
    public string CreatedBy { get; protected set; } = "system";
    public DateTime? UpdatedAtUtc { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    protected AuditableEntity() { }

    protected AuditableEntity(Guid tenantId, string createdBy)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("TenantId is required.", nameof(tenantId));
        TenantId = tenantId;
        CreatedBy = string.IsNullOrWhiteSpace(createdBy) ? "system" : createdBy;
    }

    public void SetTenant(Guid tenantId) => TenantId = tenantId;

    public void MarkUpdated(string updatedBy)
    {
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = string.IsNullOrWhiteSpace(updatedBy) ? "system" : updatedBy;
    }
}
