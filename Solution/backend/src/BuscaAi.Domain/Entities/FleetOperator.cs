using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class FleetOperator : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = null!;
    public string LicenseNumber { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private FleetOperator() { }

    public FleetOperator(string name, string licenseNumber, Guid? userId = null)
    {
        UserId = userId;
        Name = name;
        LicenseNumber = licenseNumber;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
}
