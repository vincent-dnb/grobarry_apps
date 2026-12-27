using Shared.Kernel;

namespace Procurement.Domain;

public sealed class Vendor : AuditableEntity
{
    public string VendorCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public string? BankAccountNumber { get; private set; }

    private Vendor() { }

    public Vendor(Guid tenantId, string vendorCode, string name, string? address, string? bankAccountNumber, string createdBy)
        : base(tenantId, createdBy)
    {
        Update(vendorCode, name, address, bankAccountNumber);
    }

    public void Update(string vendorCode, string name, string? address, string? bankAccountNumber)
    {
        if (string.IsNullOrWhiteSpace(vendorCode)) throw new ArgumentException("Vendor code is required.", nameof(vendorCode));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Vendor name is required.", nameof(name));
        VendorCode = vendorCode.Trim();
        Name = name.Trim();
        Address = address?.Trim();
        BankAccountNumber = bankAccountNumber?.Trim();
    }
}
