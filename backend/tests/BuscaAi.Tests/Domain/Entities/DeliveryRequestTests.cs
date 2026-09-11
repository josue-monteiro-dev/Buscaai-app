using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Domain.Entities;

public class DeliveryRequestTests
{
    private static DeliveryRequest CreateDriverRequest() => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
        "Notebook", ItemCategory.Electronics, DeliveryMode.Driver,
        suggestedPrice: 30m, minSuggestedPrice: 25m, maxSuggestedPrice: 35m);

    private static DeliveryRequest CreateDroneRequest() => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
        "Documentos", ItemCategory.Documents, DeliveryMode.Drone,
        suggestedPrice: 20m, minSuggestedPrice: 17m, maxSuggestedPrice: 23m,
        itemWeightGrams: 500);

    [Fact]
    public void SelectOffer_WhileSearchingOrReceivingOffers_MovesToProviderSelected()
    {
        var request = CreateDriverRequest();
        request.MarkReceivingOffers();

        var offerId = Guid.NewGuid();
        request.SelectOffer(offerId);

        request.Status.Should().Be(DeliveryRequestStatus.ProviderSelected);
        request.SelectedOfferId.Should().Be(offerId);
    }

    [Fact]
    public void SelectOffer_AfterAlreadySelected_Throws()
    {
        var request = CreateDriverRequest();
        request.MarkReceivingOffers();
        request.SelectOffer(Guid.NewGuid());

        var act = () => request.SelectOffer(Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ApproveFlightPlan_ForDriverMode_Throws()
    {
        var request = CreateDriverRequest();

        var act = () => request.ApproveFlightPlan(Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ApproveFlightPlan_ForDroneMode_SetsFlightPlanApprovedStatus()
    {
        var request = CreateDroneRequest();
        request.MarkReceivingOffers();
        request.SelectOffer(Guid.NewGuid());

        var flightPlanId = Guid.NewGuid();
        request.ApproveFlightPlan(flightPlanId);

        request.Status.Should().Be(DeliveryRequestStatus.FlightPlanApproved);
        request.FlightPlanId.Should().Be(flightPlanId);
    }
}
