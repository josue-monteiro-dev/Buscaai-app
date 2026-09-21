using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Providers;
using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Enums;
using BuscaAi.Domain.Services;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public sealed class ProviderReadRepository(BuscaAiDbContext db) : IProviderReadRepository
{
    public async Task<ProviderDashboardDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken)
    {
        var driver = await db.Drivers.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        if (driver is null)
            return new(null, [], []);

        var profile = new DriverProfileDto(driver.Id, driver.VehicleType, driver.IsOnline, driver.LastLatitude, driver.LastLongitude);
        var opportunities = driver.IsOnline && driver.LastLatitude.HasValue && driver.LastLongitude.HasValue
            ? await ListOpportunitiesAsync(driver.Id, driver.LastLatitude.Value, driver.LastLongitude.Value, cancellationToken)
            : [];
        var active = await ListActiveAsync(driver.Id, cancellationToken);
        return new(profile, opportunities, active);
    }

    private async Task<IReadOnlyList<ProviderOpportunityDto>> ListOpportunitiesAsync(
        Guid driverId, double latitude, double longitude, CancellationToken cancellationToken)
    {
        var candidates = await (
            from request in db.DeliveryRequests.AsNoTracking()
            join pickup in db.Addresses.AsNoTracking() on request.PickupAddressId equals pickup.Id
            join destination in db.Addresses.AsNoTracking() on request.DeliveryAddressId equals destination.Id
            where request.DeliveryMode == DeliveryMode.Driver
                && (request.Status == DeliveryRequestStatus.SearchingProvider || request.Status == DeliveryRequestStatus.ReceivingOffers)
            orderby request.CreatedAt descending
            select new { Request = request, Pickup = pickup, Destination = destination })
            .Take(100).ToListAsync(cancellationToken);

        var requestIds = candidates.Select(x => x.Request.Id).ToArray();
        var now = DateTimeOffset.UtcNow;
        var offers = await db.DriverOffers.AsNoTracking()
            .Where(x => x.DriverId == driverId && requestIds.Contains(x.DeliveryRequestId)
                && x.Status == OfferStatus.Pending && x.ExpiresAt > now)
            .ToDictionaryAsync(x => x.DeliveryRequestId, cancellationToken);

        return candidates.Select(x => new
        {
            Value = x,
            Distance = DistanceCalculator.CalculateKm(latitude, longitude, x.Pickup.Latitude, x.Pickup.Longitude)
        })
        .Where(x => x.Distance <= DeliveryRules.DriverMatchRadiusKm)
        .OrderBy(x => x.Distance)
        .Take(30)
        .Select(x =>
        {
            offers.TryGetValue(x.Value.Request.Id, out var offer);
            return new ProviderOpportunityDto(x.Value.Request.Id, x.Value.Request.ItemDescription,
                x.Value.Request.ItemCategory.ToString(), x.Value.Request.ItemWeightGrams,
                x.Value.Pickup.City, x.Value.Destination.City, Math.Round(x.Distance, 2),
                x.Value.Request.SuggestedPrice, x.Value.Request.MinSuggestedPrice, x.Value.Request.MaxSuggestedPrice,
                offer?.Id, offer?.ProposedPrice, offer?.ExpiresAt);
        }).ToList();
    }

    private async Task<IReadOnlyList<ProviderDeliveryDto>> ListActiveAsync(Guid driverId, CancellationToken cancellationToken)
    {
        var rows = await (
            from offer in db.DriverOffers.AsNoTracking()
            join request in db.DeliveryRequests.AsNoTracking() on offer.Id equals request.SelectedOfferId
            join pickup in db.Addresses.AsNoTracking() on request.PickupAddressId equals pickup.Id
            join destination in db.Addresses.AsNoTracking() on request.DeliveryAddressId equals destination.Id
            where offer.DriverId == driverId && offer.Status == OfferStatus.Accepted
                && request.Status != DeliveryRequestStatus.Delivered
                && request.Status != DeliveryRequestStatus.Cancelled
            orderby request.CreatedAt descending
            select new { Request = request, OfferPrice = offer.ProposedPrice, Pickup = pickup, Destination = destination })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new ProviderDeliveryDto(x.Request.Id, x.Request.ItemDescription, x.Request.Status.ToString(),
            FormatAddress(x.Pickup.Street, x.Pickup.Number, x.Pickup.Complement, x.Pickup.City, x.Pickup.State),
            FormatAddress(x.Destination.Street, x.Destination.Number, x.Destination.Complement, x.Destination.City, x.Destination.State),
            x.Request.PickupInstructions, x.OfferPrice)).ToList();
    }

    private static string FormatAddress(string street, string number, string? complement, string city, string state)
        => $"{street}, {number}{(string.IsNullOrWhiteSpace(complement) ? "" : $" - {complement}")} - {city}/{state}";
}
