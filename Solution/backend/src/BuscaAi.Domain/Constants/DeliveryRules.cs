namespace BuscaAi.Domain.Constants;

// Regras de negócio da seção 8 do PRODUCT_SPEC.
public static class DeliveryRules
{
    public const int MaxDroneItemWeightGrams = 2000;

    // Raios de busca por modalidade (seção 15 do PRODUCT_SPEC).
    public const double DriverMatchRadiusKm = 3.0;
    public const double DroneMatchRadiusKm = 5.0;

    // Tempo de expiração de propostas (seção 8 do PRODUCT_SPEC).
    public const int OfferExpirationMinutes = 2;

    // Margem de segurança sobre a autonomia necessária para o trajeto completo do drone (ida + entrega + retorno).
    public const double DroneRangeSafetyMarginFactor = 1.2;
}
