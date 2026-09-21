using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuscaAi.Application.Customers;
using BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Api.Tests;

public sealed class CustomerFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static User User() => new("Cliente", $"{Guid.NewGuid()}@example.test", "unused");
    private static Address Address(Guid? owner) => new("Rua Teste", "10", "Sao Paulo", "SP", "01000000", -23.55, -46.63, userId: owner);

    [Theory]
    [InlineData("/api/addresses")]
    [InlineData("/api/delivery-requests/mine")]
    public async Task Customer_queries_require_authentication(string path)
    {
        using var client = factory.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Saving_and_listing_addresses_is_scoped_to_authenticated_customer()
    {
        var owner = User();
        var other = User();
        await factory.SeedAsync(owner, other, Address(other.Id), Address(null));
        using var client = factory.Client(owner);
        var response = await client.PostAsJsonAsync("/api/addresses", new
        {
            street = "Rua Nova", number = "20", city = "Sao Paulo", state = "sp", zipCode = "01000-000",
            latitude = -23.5, longitude = -46.6, userId = other.Id
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var address = await factory.ReadAsync<Address>(body.GetProperty("id").GetGuid());
        Assert.Equal(owner.Id, address.UserId);
        var saved = await client.GetFromJsonAsync<CustomerAddressDto[]>("/api/addresses");
        Assert.Single(saved!);
        Assert.Equal(address.Id, saved![0].Id);
        Assert.Equal("SP", saved[0].State);
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(0, -181)]
    public async Task Address_coordinates_are_validated(double latitude, double longitude)
    {
        using var client = factory.Client(User());
        var response = await client.PostAsJsonAsync("/api/addresses", new
        { street = "Rua", number = "1", city = "Cidade", state = "SP", zipCode = "01000000", latitude, longitude });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Missing_coordinates_are_not_silently_saved_as_zero()
    {
        using var client = factory.Client(User());
        var response = await client.PostAsJsonAsync("/api/addresses", new
        { street = "Rua", number = "1", city = "Cidade", state = "SP", zipCode = "01000000" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Foreign_or_legacy_address_cannot_be_used_for_new_request(bool legacy)
    {
        var owner = User();
        var pickup = Address(legacy ? null : Guid.NewGuid());
        var destination = Address(owner.Id);
        await factory.SeedAsync(owner, pickup, destination);
        using var client = factory.Client(owner);
        var response = await client.PostAsJsonAsync("/api/delivery-requests", new
        { customerId = owner.Id, pickupAddressId = pickup.Id, deliveryAddressId = destination.Id, itemDescription = "Documento", itemCategory = 0, deliveryMode = 0 });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Empty((await client.GetFromJsonAsync<CustomerDeliveryPage>("/api/delivery-requests/mine"))!.Items);
    }

    [Fact]
    public async Task History_is_paginated_and_never_includes_other_customers()
    {
        var owner = User();
        var requests = Enumerable.Range(0, 21).Select(i => new DeliveryRequest(owner.Id, Guid.NewGuid(), Guid.NewGuid(),
            $"Item {i}", ItemCategory.Other, DeliveryMode.Driver, 20, 15, 25)).ToArray();
        var foreign = new DeliveryRequest(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Private", ItemCategory.Other, DeliveryMode.Driver, 20, 15, 25);
        await factory.SeedAsync(requests.Cast<object>().Append(foreign).ToArray());
        using var client = factory.Client(owner);
        var first = (await client.GetFromJsonAsync<CustomerDeliveryPage>("/api/delivery-requests/mine"))!;
        var second = (await client.GetFromJsonAsync<CustomerDeliveryPage>("/api/delivery-requests/mine?page=2"))!;
        Assert.Equal(20, first.Items.Count);
        Assert.True(first.HasMore);
        Assert.Single(second.Items);
        Assert.False(second.HasMore);
        var ids = first.Items.Concat(second.Items).Select(x => x.Id).ToArray();
        Assert.Equal(21, ids.Distinct().Count());
        Assert.DoesNotContain(foreign.Id, ids);
        Assert.Equal(requests.Last().Id, first.Items.First().Id);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/delivery-requests/mine?page=0")).StatusCode);
    }

    [Theory]
    [InlineData(DeliveryMode.Driver)]
    [InlineData(DeliveryMode.Drone)]
    public async Task Customer_can_create_read_and_accept_offer_without_exposing_pins_in_queries(DeliveryMode mode)
    {
        var owner = User();
        var pickup = Address(owner.Id);
        var destination = Address(owner.Id);
        await factory.SeedAsync(owner, pickup, destination);
        using var client = factory.Client(owner);
        var response = await client.PostAsJsonAsync("/api/delivery-requests", new
        {
            customerId = owner.Id, pickupAddressId = pickup.Id, deliveryAddressId = destination.Id,
            itemDescription = "Documento", itemCategory = 0, deliveryMode = mode,
            itemWeightGrams = mode == DeliveryMode.Drone ? 200 : (int?)null
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<CreateDeliveryRequestResult>())!;
        Assert.Matches("^[0-9]{4}$", created.PickupPin);
        var detail = await client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        var json = await detail.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        foreach (var field in new[] { "pickupPin", "deliveryPin", "pickupPinHash", "deliveryPinHash" })
            Assert.False(document.RootElement.TryGetProperty(field, out _));
        using var foreignClient = factory.Client(User());
        Assert.Equal(HttpStatusCode.NotFound, (await foreignClient.GetAsync($"/api/delivery-requests/{created.Id}")).StatusCode);

        Guid offerId;
        if (mode == DeliveryMode.Driver)
        {
            var offer = new DriverOffer(created.Id, Guid.NewGuid(), 19, DateTimeOffset.UtcNow.AddMinutes(2));
            await factory.SeedAsync(offer); offerId = offer.Id;
        }
        else
        {
            var offer = new DroneOffer(created.Id, Guid.NewGuid(), Guid.NewGuid(), 19, DateTimeOffset.UtcNow.AddMinutes(2));
            await factory.SeedAsync(offer); offerId = offer.Id;
        }
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync($"/api/delivery-requests/{created.Id}/offers/{offerId}/accept", null)).StatusCode);
        var selected = (await client.GetFromJsonAsync<CustomerDeliveryDto>($"/api/delivery-requests/{created.Id}"))!;
        Assert.Equal(offerId, selected.SelectedOfferId);
        Assert.Equal(19m, selected.AcceptedPrice);
        Assert.Equal("ProviderSelected", selected.Status);
        Assert.Equal(pickup.Id, selected.PickupAddress!.Id);
        var history = (await client.GetFromJsonAsync<CustomerDeliveryPage>("/api/delivery-requests/mine"))!;
        Assert.Equal(created.Id, Assert.Single(history.Items).Id);
    }
}
