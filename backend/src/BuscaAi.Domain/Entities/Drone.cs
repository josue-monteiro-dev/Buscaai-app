using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class Drone : BaseEntity
{
    public Guid FleetOperatorId { get; private set; }
    public Guid? CurrentStationId { get; private set; }
    public string Model { get; private set; } = null!;
    public int MaxPayloadGrams { get; private set; }
    public int MaxRangeMeters { get; private set; }
    public int BatteryPercentage { get; private set; }
    public DroneStatus Status { get; private set; }
    public double? LastLatitude { get; private set; }
    public double? LastLongitude { get; private set; }

    private Drone() { }

    public Drone(Guid fleetOperatorId, string model, int maxPayloadGrams, int maxRangeMeters, Guid? currentStationId = null)
    {
        FleetOperatorId = fleetOperatorId;
        Model = model;
        MaxPayloadGrams = maxPayloadGrams;
        MaxRangeMeters = maxRangeMeters;
        CurrentStationId = currentStationId;
        BatteryPercentage = 100;
        Status = DroneStatus.Available;
    }

    public bool CanCarry(int itemWeightGrams) => itemWeightGrams <= MaxPayloadGrams;

    public void UpdateTelemetry(double latitude, double longitude, int batteryPercentage)
    {
        LastLatitude = latitude;
        LastLongitude = longitude;
        BatteryPercentage = batteryPercentage;
    }

    public void ChangeStatus(DroneStatus status) => Status = status;
}
