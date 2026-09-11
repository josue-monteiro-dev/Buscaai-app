using BuscaAi.Domain.Enums;
using BuscaAi.Domain.Services;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Domain.Services;

public class PricingServiceTests
{
    private readonly PricingService _sut = new();

    [Fact]
    public void Calculate_ForDriver_AppliesBaseFarePerKmAndComplexityFee()
    {
        var result = _sut.Calculate(DeliveryMode.Driver, distanceKm: 5, itemWeightGrams: null);

        // 8.00 base + (5 * 2.00) + 4.00 complexidade = 22.00
        result.SuggestedPrice.Should().Be(22.00m);
        result.MinSuggestedPrice.Should().Be(18.70m);
        result.MaxSuggestedPrice.Should().Be(25.30m);
    }

    [Theory]
    [InlineData(500, 5.00 + 5 + 2.00 + 0.00)]
    [InlineData(1000, 5.00 + 5 + 2.00 + 1.00)]
    [InlineData(2000, 5.00 + 5 + 2.00 + 2.00)]
    public void Calculate_ForDrone_AppliesWeightSurchargeByTier(int itemWeightGrams, double expectedSuggestedPrice)
    {
        var result = _sut.Calculate(DeliveryMode.Drone, distanceKm: 5, itemWeightGrams);

        result.SuggestedPrice.Should().Be((decimal)expectedSuggestedPrice);
    }

    [Fact]
    public void Calculate_ForDrone_WithoutWeight_TreatsAsLightestTier()
    {
        var result = _sut.Calculate(DeliveryMode.Drone, distanceKm: 0, itemWeightGrams: null);

        // 5.00 base + 0 distância + 2.00 estação + 0.00 (faixa <= 500g)
        result.SuggestedPrice.Should().Be(7.00m);
    }

    [Fact]
    public void Calculate_WithNegativeDistance_Throws()
    {
        var act = () => _sut.Calculate(DeliveryMode.Driver, distanceKm: -1, itemWeightGrams: null);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
