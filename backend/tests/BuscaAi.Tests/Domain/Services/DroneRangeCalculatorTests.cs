using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Services;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Domain.Services;

public class DroneRangeCalculatorTests
{
    private static Drone CreateDrone(int maxRangeMeters, int batteryPercentage, double latitude, double longitude)
    {
        var drone = new Drone(Guid.NewGuid(), "DJI-Test", maxPayloadGrams: 2000, maxRangeMeters: maxRangeMeters);
        drone.UpdateTelemetry(latitude, longitude, batteryPercentage);
        return drone;
    }

    [Fact]
    public void HasSufficientRange_WithFullBatteryAndShortTrip_ReturnsTrue()
    {
        // Drone parado no ponto de retirada; entrega a poucos metros de distância.
        var drone = CreateDrone(maxRangeMeters: 10_000, batteryPercentage: 100, latitude: -23.5505, longitude: -46.6333);

        var result = DroneRangeCalculator.HasSufficientRange(drone, -23.5505, -46.6333, -23.5510, -46.6340);

        result.Should().BeTrue();
    }

    [Fact]
    public void HasSufficientRange_WithLowBattery_ReturnsFalse()
    {
        var drone = CreateDrone(maxRangeMeters: 10_000, batteryPercentage: 5, latitude: -23.5505, longitude: -46.6333);

        // Destino distante o suficiente para exceder a autonomia restante (5% de 10km = 500m).
        var result = DroneRangeCalculator.HasSufficientRange(drone, -23.5505, -46.6333, -23.60, -46.70);

        result.Should().BeFalse();
    }

    [Fact]
    public void HasSufficientRange_WithoutTelemetry_ReturnsFalse()
    {
        var drone = new Drone(Guid.NewGuid(), "DJI-Test", maxPayloadGrams: 2000, maxRangeMeters: 10_000);

        var result = DroneRangeCalculator.HasSufficientRange(drone, -23.5505, -46.6333, -23.5510, -46.6340);

        result.Should().BeFalse();
    }
}
