using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Entities;

namespace BuscaAi.Domain.Services;

// Valida a autonomia do drone para o trajeto completo (ida + entrega + retorno), com margem de segurança (seção 15 do PRODUCT_SPEC).
public static class DroneRangeCalculator
{
    public static double CalculateRequiredRangeMeters(
        double droneLatitude, double droneLongitude,
        double pickupLatitude, double pickupLongitude,
        double deliveryLatitude, double deliveryLongitude)
    {
        var toPickupKm = DistanceCalculator.CalculateKm(droneLatitude, droneLongitude, pickupLatitude, pickupLongitude);
        var toDeliveryKm = DistanceCalculator.CalculateKm(pickupLatitude, pickupLongitude, deliveryLatitude, deliveryLongitude);
        var returnKm = DistanceCalculator.CalculateKm(deliveryLatitude, deliveryLongitude, droneLatitude, droneLongitude);

        var totalKm = toPickupKm + toDeliveryKm + returnKm;

        return totalKm * 1000 * DeliveryRules.DroneRangeSafetyMarginFactor;
    }

    public static bool HasSufficientRange(
        Drone drone,
        double pickupLatitude, double pickupLongitude,
        double deliveryLatitude, double deliveryLongitude)
    {
        if (drone.LastLatitude is null || drone.LastLongitude is null)
        {
            return false;
        }

        var requiredRangeMeters = CalculateRequiredRangeMeters(
            drone.LastLatitude.Value, drone.LastLongitude.Value,
            pickupLatitude, pickupLongitude,
            deliveryLatitude, deliveryLongitude);

        var availableRangeMeters = drone.MaxRangeMeters * (drone.BatteryPercentage / 100.0);

        return availableRangeMeters >= requiredRangeMeters;
    }
}
