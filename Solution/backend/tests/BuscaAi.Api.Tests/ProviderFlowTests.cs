using System.Net;
using System.Net.Http.Json;
using BuscaAi.Application.Providers;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Api.Tests;

public sealed class ProviderFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static User User() => new("Entregador", $"{Guid.NewGuid()}@example.test", "unused");
    private static DeliveryRequest Request(Address pickup, Address destination, Guid? customerId = null) => new(
        customerId ?? Guid.NewGuid(), pickup.Id, destination.Id, "Envelope", ItemCategory.Documents,
        DeliveryMode.Driver, 22, 18, 28, pickupPin: "1234", deliveryPin: "5678");

    [Fact]
    public async Task Provider_dashboard_requires_authentication()
    {
        using var client = factory.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/providers/me")).StatusCode);
    }

    [Fact]
    public async Task New_customer_has_empty_provider_dashboard()
    {
        using var client = factory.Client(User());
        var result = await client.GetFromJsonAsync<ProviderDashboardDto>("/api/providers/me");
        Assert.Null(result!.Driver);
        Assert.Empty(result.Opportunities);
        Assert.Empty(result.ActiveDeliveries);
    }

    [Fact]
    public async Task Driver_registration_is_idempotent_by_user()
    {
        var user = User();
        await factory.SeedAsync(user);
        using var client = factory.Client(user);
        var body = new { userId = user.Id, documentNumber = "123", vehicleType = "Bike" };
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/drivers", body)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/drivers", body)).StatusCode);
    }

    [Fact]
    public async Task Online_driver_sees_only_nearby_driver_opportunities_and_not_full_addresses()
    {
        var user = User();
        var driver = new Driver(user.Id, "123", "Bike");
        driver.UpdateLocation(-23.5505, -46.6333);
        driver.GoOnline();
        var nearbyPickup = new Address("Rua Privada", "10", "Sao Paulo", "SP", "01000000", -23.551, -46.634);
        var nearbyDestination = new Address("Destino Privado", "20", "Sao Paulo", "SP", "02000000", -23.56, -46.64);
        var farPickup = new Address("Rua Longe", "30", "Campinas", "SP", "13000000", -22.90, -47.06);
        var near = Request(nearbyPickup, nearbyDestination); near.MarkSearchingProvider();
        var far = Request(farPickup, nearbyDestination); far.MarkSearchingProvider();
        var drone = new DeliveryRequest(Guid.NewGuid(), nearbyPickup.Id, nearbyDestination.Id, "Drone", ItemCategory.Other,
            DeliveryMode.Drone, 20, 15, 25, itemWeightGrams: 100); drone.MarkSearchingProvider();
        await factory.SeedAsync(user, driver, nearbyPickup, nearbyDestination, farPickup, near, far, drone);
        using var client = factory.Client(user);
        var response = await client.GetAsync("/api/providers/me");
        var json = await response.Content.ReadAsStringAsync();
        var result = await response.Content.ReadFromJsonAsync<ProviderDashboardDto>();
        var opportunity = Assert.Single(result!.Opportunities.Where(x => x.DeliveryRequestId == near.Id));
        Assert.Equal(near.Id, opportunity.DeliveryRequestId);
        Assert.DoesNotContain(result.Opportunities, x => x.DeliveryRequestId == far.Id || x.DeliveryRequestId == drone.Id);
        Assert.Equal("Sao Paulo", opportunity.PickupCity);
        Assert.DoesNotContain("Rua Privada", json);
        Assert.DoesNotContain("Destino Privado", json);
    }

    [Fact]
    public async Task Offer_appears_in_dashboard_once_and_selected_job_reveals_addresses()
    {
        var provider = User();
        var customer = User();
        var driver = new Driver(provider.Id, "123", "Bike");
        driver.UpdateLocation(-23.5505, -46.6333); driver.GoOnline();
        var pickup = new Address("Rua A", "10", "Sao Paulo", "SP", "01000000", -23.551, -46.634, userId: customer.Id);
        var destination = new Address("Rua B", "20", "Sao Paulo", "SP", "02000000", -23.56, -46.64, userId: customer.Id);
        var request = Request(pickup, destination, customer.Id); request.MarkSearchingProvider();
        await factory.SeedAsync(provider, customer, driver, pickup, destination, request);

        using var providerClient = factory.Client(provider);
        var offerResponse = await providerClient.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/driver-offers",
            new { driverId = driver.Id, proposedPrice = 21 });
        Assert.Equal(HttpStatusCode.Created, offerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await providerClient.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/driver-offers",
            new { driverId = driver.Id, proposedPrice = 22 })).StatusCode);
        var dashboard = await providerClient.GetFromJsonAsync<ProviderDashboardDto>("/api/providers/me");
        var opportunity = Assert.Single(dashboard!.Opportunities.Where(x => x.DeliveryRequestId == request.Id));
        Assert.NotNull(opportunity.CurrentOfferId);
        Assert.Equal(21, opportunity.CurrentOfferPrice);

        using var customerClient = factory.Client(customer);
        Assert.Equal(HttpStatusCode.NoContent,
            (await customerClient.PostAsync($"/api/delivery-requests/{request.Id}/offers/{opportunity.CurrentOfferId}/accept", null)).StatusCode);
        dashboard = await providerClient.GetFromJsonAsync<ProviderDashboardDto>("/api/providers/me");
        Assert.DoesNotContain(dashboard!.Opportunities, x => x.DeliveryRequestId == request.Id);
        var active = Assert.Single(dashboard.ActiveDeliveries.Where(x => x.DeliveryRequestId == request.Id));
        Assert.Equal("Rua A, 10 - Sao Paulo/SP", active.PickupAddress);
        Assert.Equal(21, active.AcceptedPrice);
    }

    [Fact]
    public async Task Selected_driver_can_complete_the_full_status_sequence_with_pins()
    {
        var provider = User();
        var driver = new Driver(provider.Id, "123", "Bike");
        var pickup = new Address("Rua A", "10", "Sao Paulo", "SP", "01000000", -23.55, -46.63);
        var destination = new Address("Rua B", "20", "Sao Paulo", "SP", "02000000", -23.56, -46.64);
        var request = Request(pickup, destination); request.MarkSearchingProvider();
        var offer = new DriverOffer(request.Id, driver.Id, 21, DateTimeOffset.UtcNow.AddMinutes(2));
        offer.Accept(); request.SelectOffer(offer.Id);
        await factory.SeedAsync(provider, driver, pickup, destination, request, offer);
        using var client = factory.Client(provider);
        foreach (var step in new[]
        {
            (DeliveryRequestStatus.GoingToPickup, (string?)null),
            (DeliveryRequestStatus.ArrivedAtPickup, null),
            (DeliveryRequestStatus.ItemPickedUp, "1234"),
            (DeliveryRequestStatus.InTransit, null),
            (DeliveryRequestStatus.ArrivedAtDestination, null),
            (DeliveryRequestStatus.Delivered, "5678")
        })
        {
            Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/status",
                new { status = step.Item1, pin = step.Item2 })).StatusCode);
        }
        Assert.Equal(DeliveryRequestStatus.Delivered, (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
        Assert.Empty((await client.GetFromJsonAsync<ProviderDashboardDto>("/api/providers/me"))!.ActiveDeliveries);
    }
}
