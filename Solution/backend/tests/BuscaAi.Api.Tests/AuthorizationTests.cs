using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Api.Tests;

public sealed class AuthorizationTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;
    public AuthorizationTests(ApiFactory factory) => this.factory = factory;
    private static User NewUser(UserRole role = UserRole.Customer) => new("Test", $"{Guid.NewGuid()}@example.test", "unused", role: role);
    private static DeliveryRequest NewRequest(User owner, DeliveryMode mode = DeliveryMode.Driver) => new(
        owner.Id, Guid.NewGuid(), Guid.NewGuid(), "Documentos", ItemCategory.Documents, mode, 20, 15, 25,
        itemWeightGrams: mode == DeliveryMode.Drone ? 200 : null, pickupPin: "1234", deliveryPin: "5678");

    [Theory]
    [InlineData("GET", "/api/operations/requests")]
    [InlineData("POST", "/api/delivery-requests")]
    [InlineData("POST", "/api/drivers")]
    [InlineData("POST", "/api/drones")]
    [InlineData("POST", "/api/fleet-operators")]
    [InlineData("POST", "/api/stations")]
    [InlineData("POST", "/hubs/operations/negotiate?negotiateVersion=1")]
    public async Task Anonymous_requests_are_rejected(string method, string path)
    {
        using var client = factory.Client();
        using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Health_and_login_remain_public()
    {
        using var client = factory.Client();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/auth/login", new { email = "", password = "" })).StatusCode);
    }

    [Fact]
    public async Task Invalid_bearer_token_is_rejected()
    {
        using var client = factory.Client();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "invalid-token");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/operations/requests")).StatusCode);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.Forbidden)]
    [InlineData(true, HttpStatusCode.Created)]
    public async Task Driver_offers_require_driver_ownership(bool ownsDriver, HttpStatusCode expected)
    {
        var actor = NewUser();
        var driver = new Driver(ownsDriver ? actor.Id : Guid.NewGuid(), "12345678901", "Bike");
        driver.GoOnline();
        var request = NewRequest(NewUser());
        request.MarkSearchingProvider();
        await factory.SeedAsync(driver, request);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/driver-offers", new { driverId = driver.Id, proposedPrice = 20 });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(ownsDriver ? DeliveryRequestStatus.ReceivingOffers : DeliveryRequestStatus.SearchingProvider,
            (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.Forbidden)]
    [InlineData(true, HttpStatusCode.Created)]
    public async Task Drone_registration_requires_fleet_ownership(bool ownsFleet, HttpStatusCode expected)
    {
        var actor = NewUser();
        var fleet = new FleetOperator("Frota", "LIC-1", ownsFleet ? actor.Id : Guid.NewGuid());
        await factory.SeedAsync(fleet);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync("/api/drones", new { fleetOperatorId = fleet.Id, model = "Test", maxPayloadGrams = 2000, maxRangeMeters = 10000 });
        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Owning_operator_cannot_offer_another_operators_drone()
    {
        var actor = NewUser();
        var owned = new FleetOperator("Owned", "LIC-1", actor.Id);
        var other = new FleetOperator("Other", "LIC-2", Guid.NewGuid());
        var drone = new Drone(other.Id, "Test", 2000, 10000);
        var request = NewRequest(NewUser(), DeliveryMode.Drone);
        request.MarkSearchingProvider();
        await factory.SeedAsync(owned, other, drone, request);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/drone-offers",
            new { droneId = drone.Id, fleetOperatorId = owned.Id, proposedPrice = 20 });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(DeliveryRequestStatus.SearchingProvider, (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.Forbidden)]
    [InlineData(true, HttpStatusCode.NoContent)]
    public async Task Drone_delivery_requires_selected_fleet_owner(bool isSelected, HttpStatusCode expected)
    {
        var actor = NewUser();
        var fleet = new FleetOperator("Frota", "LIC-1", isSelected ? actor.Id : Guid.NewGuid());
        var drone = new Drone(fleet.Id, "Test", 2000, 10000);
        var request = NewRequest(actor, DeliveryMode.Drone);
        request.MarkSearchingProvider();
        var offer = new DroneOffer(request.Id, drone.Id, fleet.Id, 20, DateTimeOffset.UtcNow.AddMinutes(5));
        offer.Accept();
        request.SelectOffer(offer.Id);
        request.ApproveFlightPlan(Guid.NewGuid());
        await factory.SeedAsync(fleet, drone, request, offer);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/status", new { status = DeliveryRequestStatus.GoingToPickup });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(isSelected ? DeliveryRequestStatus.GoingToPickup : DeliveryRequestStatus.FlightPlanApproved,
            (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
    }

    [Theory]
    [InlineData("0000", HttpStatusCode.BadRequest)]
    [InlineData("1234", HttpStatusCode.NoContent)]
    public async Task Selected_provider_still_requires_correct_pickup_pin(string pin, HttpStatusCode expected)
    {
        var actor = NewUser();
        var driver = new Driver(actor.Id, "12345678901", "Bike");
        var request = NewRequest(NewUser());
        request.MarkSearchingProvider();
        var offer = new DriverOffer(request.Id, driver.Id, 20, DateTimeOffset.UtcNow.AddMinutes(5));
        offer.Accept();
        request.SelectOffer(offer.Id);
        request.StartPickup();
        request.MarkArrivedAtPickup();
        await factory.SeedAsync(driver, request, offer);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/status", new { status = DeliveryRequestStatus.ItemPickedUp, pin });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(expected == HttpStatusCode.NoContent ? DeliveryRequestStatus.ItemPickedUp : DeliveryRequestStatus.ArrivedAtPickup,
            (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
    }

    [Fact]
    public async Task Customer_cannot_impersonate_another_customer_or_driver()
    {
        using var client = factory.Client(NewUser());
        var other = Guid.NewGuid();
        var response = await client.PostAsJsonAsync("/api/delivery-requests", new
        {
            customerId = other, pickupAddressId = Guid.NewGuid(), deliveryAddressId = Guid.NewGuid(),
            itemDescription = "Documentos", itemCategory = 0, deliveryMode = 0
        });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        response = await client.PostAsJsonAsync("/api/drivers", new { userId = other, documentNumber = "12345678901", vehicleType = "Bike" });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Customer_can_create_their_own_request()
    {
        var owner = NewUser();
        var pickup = new Address("Rua A", "1", "Sao Paulo", "SP", "01000000", -23.55, -46.63, userId: owner.Id);
        var destination = new Address("Rua B", "2", "Sao Paulo", "SP", "01000001", -23.56, -46.64, userId: owner.Id);
        await factory.SeedAsync(owner, pickup, destination);
        using var client = factory.Client(owner);
        var response = await client.PostAsJsonAsync("/api/delivery-requests", new
        {
            customerId = owner.Id, pickupAddressId = pickup.Id, deliveryAddressId = destination.Id,
            itemDescription = "Documentos", itemCategory = 0, deliveryMode = 0
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var stored = await factory.ReadAsync<DeliveryRequest>(json.GetProperty("id").GetGuid());
        Assert.Equal(owner.Id, stored.CustomerId);
    }

    [Theory]
    [InlineData(UserRole.Customer, false, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Customer, true, HttpStatusCode.OK)]
    [InlineData(UserRole.Support, false, HttpStatusCode.OK)]
    public async Task Offers_are_visible_only_to_customer_or_staff(UserRole role, bool ownsRequest, HttpStatusCode expected)
    {
        var actor = NewUser(role);
        var request = NewRequest(ownsRequest ? actor : NewUser());
        await factory.SeedAsync(request);
        using var client = factory.Client(actor);
        Assert.Equal(expected, (await client.GetAsync($"/api/delivery-requests/{request.Id}/offers")).StatusCode);
    }

    [Theory]
    [InlineData(UserRole.Customer, false, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Support, false, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Customer, true, HttpStatusCode.NoContent)]
    [InlineData(UserRole.Ops, false, HttpStatusCode.NoContent)]
    public async Task Accepting_offer_requires_customer_or_operations_access(UserRole role, bool ownsRequest, HttpStatusCode expected)
    {
        var actor = NewUser(role);
        var request = NewRequest(ownsRequest ? actor : NewUser());
        request.MarkSearchingProvider();
        var offer = new DriverOffer(request.Id, Guid.NewGuid(), 20, DateTimeOffset.UtcNow.AddMinutes(5));
        await factory.SeedAsync(request, offer);
        using var client = factory.Client(actor);
        Assert.Equal(expected, (await client.PostAsync($"/api/delivery-requests/{request.Id}/offers/{offer.Id}/accept", null)).StatusCode);
        Assert.Equal(expected == HttpStatusCode.NoContent ? OfferStatus.Accepted : OfferStatus.Pending,
            (await factory.ReadAsync<DriverOffer>(offer.Id)).Status);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.Forbidden)]
    [InlineData(true, HttpStatusCode.NoContent)]
    public async Task Driver_can_update_only_their_own_location(bool ownsDriver, HttpStatusCode expected)
    {
        var actor = NewUser();
        var driver = new Driver(ownsDriver ? actor.Id : Guid.NewGuid(), "12345678901", "Bike");
        await factory.SeedAsync(driver);
        using var client = factory.Client(actor);
        var response = await client.PutAsJsonAsync($"/api/drivers/{driver.Id}/location", new { latitude = -23.5, longitude = -46.6 });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(ownsDriver ? -23.5 : (double?)null, (await factory.ReadAsync<Driver>(driver.Id)).LastLatitude);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.Forbidden)]
    [InlineData(true, HttpStatusCode.NoContent)]
    public async Task Only_selected_driver_can_advance_delivery(bool isSelected, HttpStatusCode expected)
    {
        var actor = NewUser();
        var driver = new Driver(isSelected ? actor.Id : Guid.NewGuid(), "12345678901", "Bike");
        var request = NewRequest(actor); // Being the customer alone must not grant provider permissions.
        request.MarkSearchingProvider();
        var offer = new DriverOffer(request.Id, driver.Id, 20, DateTimeOffset.UtcNow.AddMinutes(5));
        offer.Accept();
        request.SelectOffer(offer.Id);
        await factory.SeedAsync(driver, request, offer);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync($"/api/delivery-requests/{request.Id}/status", new { status = DeliveryRequestStatus.GoingToPickup });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(isSelected ? DeliveryRequestStatus.GoingToPickup : DeliveryRequestStatus.ProviderSelected,
            (await factory.ReadAsync<DeliveryRequest>(request.Id)).Status);
    }

    [Theory]
    [InlineData(false, false, HttpStatusCode.Forbidden)]
    [InlineData(false, true, HttpStatusCode.Forbidden)]
    [InlineData(true, false, HttpStatusCode.NoContent)]
    public async Task Drone_telemetry_requires_fleet_ownership(bool ownsFleet, bool legacyFleet, HttpStatusCode expected)
    {
        var actor = NewUser();
        var fleet = new FleetOperator("Frota", "LIC-1", legacyFleet ? null : ownsFleet ? actor.Id : Guid.NewGuid());
        var drone = new Drone(fleet.Id, "Test", 2000, 10000);
        await factory.SeedAsync(fleet, drone);
        using var client = factory.Client(actor);
        var response = await client.PutAsJsonAsync($"/api/drones/{drone.Id}/telemetry", new { latitude = -23.5, longitude = -46.6, batteryPercentage = 80 });
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(ownsFleet ? 80 : 100, (await factory.ReadAsync<Drone>(drone.Id)).BatteryPercentage);
    }

    [Fact]
    public async Task Fleet_registration_binds_owner_to_authenticated_user()
    {
        var actor = NewUser();
        await factory.SeedAsync(actor);
        using var client = factory.Client(actor);
        var response = await client.PostAsJsonAsync("/api/fleet-operators", new { name = "Frota", licenseNumber = "LIC-1", userId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(actor.Id, (await factory.ReadAsync<FleetOperator>(json.GetProperty("id").GetGuid())).UserId);
    }

    [Theory]
    [InlineData(UserRole.Customer, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Support, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Ops, HttpStatusCode.Created)]
    [InlineData(UserRole.Admin, HttpStatusCode.Created)]
    public async Task Station_creation_is_restricted_to_operations(UserRole role, HttpStatusCode expected)
    {
        using var client = factory.Client(NewUser(role));
        Assert.Equal(expected, (await client.PostAsJsonAsync("/api/stations", new { name = "Hub", latitude = -23.5, longitude = -46.6, capacity = 5 })).StatusCode);
    }

    [Theory]
    [InlineData(UserRole.Customer, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Support, HttpStatusCode.OK)]
    [InlineData(UserRole.Ops, HttpStatusCode.OK)]
    [InlineData(UserRole.Admin, HttpStatusCode.OK)]
    public async Task Operations_snapshot_requires_staff_role(UserRole role, HttpStatusCode expected)
    {
        using var client = factory.Client(NewUser(role));
        Assert.Equal(expected, (await client.GetAsync("/api/operations/requests")).StatusCode);
    }
}
