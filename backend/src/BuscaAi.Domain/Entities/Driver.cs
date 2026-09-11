using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class Driver : BaseEntity
{
    public Guid UserId { get; private set; }
    public string DocumentNumber { get; private set; } = null!;
    public string VehicleType { get; private set; } = null!;
    public bool IsOnline { get; private set; }
    public double? LastLatitude { get; private set; }
    public double? LastLongitude { get; private set; }

    private Driver() { }

    public Driver(Guid userId, string documentNumber, string vehicleType)
    {
        UserId = userId;
        DocumentNumber = documentNumber;
        VehicleType = vehicleType;
        IsOnline = false;
    }

    public void GoOnline() => IsOnline = true;

    public void GoOffline() => IsOnline = false;

    public void UpdateLocation(double latitude, double longitude)
    {
        LastLatitude = latitude;
        LastLongitude = longitude;
    }
}
