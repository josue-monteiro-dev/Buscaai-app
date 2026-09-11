using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Domain.Entities;

public class DeliveryRequestStateTests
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
    public void MarkSearchingProvider_MovesDraftToSearchingProvider()
    {
        var request = CreateDriverRequest();

        request.MarkSearchingProvider();

        request.Status.Should().Be(DeliveryRequestStatus.SearchingProvider);
    }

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

    [Fact]
    public void Lifecycle_WithCorrectPins_ReachesDelivered()
    {
        var request = new DeliveryRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Documento", ItemCategory.Documents, DeliveryMode.Driver,
            suggestedPrice: 20m, minSuggestedPrice: 18m, maxSuggestedPrice: 22m,
            pickupPin: "1234", deliveryPin: "5678");

        request.MarkSearchingProvider();
        request.MarkReceivingOffers();
        request.SelectOffer(Guid.NewGuid());
        request.StartPickup();
        request.MarkArrivedAtPickup();
        request.ConfirmPickup("1234");
        request.StartTransit();
        request.MarkArrivedAtDestination();
        request.ConfirmDelivery("5678");

        request.Status.Should().Be(DeliveryRequestStatus.Delivered);
    }

    [Fact]
    public void ConfirmDelivery_WithWrongPin_DoesNotAdvanceStatus()
    {
        var request = new DeliveryRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Documento", ItemCategory.Documents, DeliveryMode.Driver,
            suggestedPrice: 20m, minSuggestedPrice: 18m, maxSuggestedPrice: 22m,
            pickupPin: "1234", deliveryPin: "5678");
        request.MarkSearchingProvider();
        request.MarkReceivingOffers();
        request.SelectOffer(Guid.NewGuid());
        request.StartPickup();
        request.MarkArrivedAtPickup();
        request.ConfirmPickup("1234");
        request.StartTransit();
        request.MarkArrivedAtDestination();

        var act = () => request.ConfirmDelivery("9999");

        act.Should().Throw<InvalidOperationException>();
        request.Status.Should().Be(DeliveryRequestStatus.ArrivedAtDestination);
    }
}
