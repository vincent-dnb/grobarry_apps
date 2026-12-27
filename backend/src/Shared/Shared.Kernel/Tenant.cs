namespace Shared.Kernel;

public sealed class Tenant
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string BusinessName { get; private set; } = null!;
    public string TaxRegistrationNumber { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private Tenant() { }

    public Tenant(string businessName, string taxRegistrationNumber)
    {
        if (string.IsNullOrWhiteSpace(businessName)) throw new ArgumentException("Business name is required.", nameof(businessName));
        if (string.IsNullOrWhiteSpace(taxRegistrationNumber)) throw new ArgumentException("Tax registration number is required.", nameof(taxRegistrationNumber));
        BusinessName = businessName.Trim();
        TaxRegistrationNumber = taxRegistrationNumber.Trim();
    }
}
