using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class FleetOperator : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string LicenseNumber { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private FleetOperator() { }

    public FleetOperator(string name, string licenseNumber)
    {
        Name = name;
        LicenseNumber = licenseNumber;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
}
