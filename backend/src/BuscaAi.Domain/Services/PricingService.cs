using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Services;

public record PriceEstimate(decimal SuggestedPrice, decimal MinSuggestedPrice, decimal MaxSuggestedPrice);

public interface IPricingService
{
    PriceEstimate Calculate(DeliveryMode deliveryMode, double distanceKm, int? itemWeightGrams);
}

// Implementa as fórmulas da seção 9 do PRODUCT_SPEC (uma por modalidade).
public class PricingService : IPricingService
{
    private const decimal DriverBaseFare = 8.00m;
    private const decimal DriverPricePerKm = 2.00m;
    private const decimal DriverComplexityFee = 4.00m;

    private const decimal DroneBaseFare = 5.00m;
    private const decimal DronePricePerKm = 1.00m;
    private const decimal DroneStationFee = 2.00m;

    private const decimal PriceRangeMargin = 0.15m;

    public PriceEstimate Calculate(DeliveryMode deliveryMode, double distanceKm, int? itemWeightGrams)
    {
        if (distanceKm < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceKm), "A distância não pode ser negativa.");
        }

        var suggestedPrice = deliveryMode == DeliveryMode.Drone
            ? CalculateDronePrice(distanceKm, itemWeightGrams)
            : CalculateDriverPrice(distanceKm);

        var minSuggestedPrice = Math.Round(suggestedPrice * (1 - PriceRangeMargin), 2);
        var maxSuggestedPrice = Math.Round(suggestedPrice * (1 + PriceRangeMargin), 2);

        return new PriceEstimate(Math.Round(suggestedPrice, 2), minSuggestedPrice, maxSuggestedPrice);
    }

    private static decimal CalculateDriverPrice(double distanceKm)
    {
        return DriverBaseFare + ((decimal)distanceKm * DriverPricePerKm) + DriverComplexityFee;
    }

    private static decimal CalculateDronePrice(double distanceKm, int? itemWeightGrams)
    {
        var weightSurcharge = GetWeightSurcharge(itemWeightGrams ?? 0);
        return DroneBaseFare + ((decimal)distanceKm * DronePricePerKm) + DroneStationFee + weightSurcharge;
    }

    private static decimal GetWeightSurcharge(int itemWeightGrams) => itemWeightGrams switch
    {
        <= 500 => 0.00m,
        <= 1000 => 1.00m,
        <= 2000 => 2.00m,
        _ => 3.00m
    };
}
