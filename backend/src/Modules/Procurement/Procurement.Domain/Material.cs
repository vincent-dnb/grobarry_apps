using Shared.Kernel;

namespace Procurement.Domain;

public sealed class Material : AuditableEntity
{
    public string MaterialCode { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string UnitOfMeasure { get; private set; } = null!;
    public string MaterialType { get; private set; } = null!;
    public string MaterialGroup { get; private set; } = null!;

    private Material() { }

    public Material(Guid tenantId, string materialCode, string description, string unitOfMeasure, string materialType, string materialGroup, string createdBy)
        : base(tenantId, createdBy)
    {
        Update(materialCode, description, unitOfMeasure, materialType, materialGroup);
    }

    public void Update(string materialCode, string description, string unitOfMeasure, string materialType, string materialGroup)
    {
        if (string.IsNullOrWhiteSpace(materialCode)) throw new ArgumentException("Material code is required.", nameof(materialCode));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.", nameof(description));
        if (string.IsNullOrWhiteSpace(unitOfMeasure)) throw new ArgumentException("Unit of measure is required.", nameof(unitOfMeasure));
        if (string.IsNullOrWhiteSpace(materialType)) throw new ArgumentException("Material type is required.", nameof(materialType));
        if (string.IsNullOrWhiteSpace(materialGroup)) throw new ArgumentException("Material group is required.", nameof(materialGroup));
        MaterialCode = materialCode.Trim();
        Description = description.Trim();
        UnitOfMeasure = unitOfMeasure.Trim();
        MaterialType = materialType.Trim();
        MaterialGroup = materialGroup.Trim();
    }
}
