using System.Security.Claims;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Api.Authorization;

public sealed class ForbiddenException : Exception
{
    public ForbiddenException() : base("Voce nao tem permissao para acessar este recurso.") { }
}

// Resource ownership is checked before dispatching commands to the application layer.
public sealed class ResourceAccess(
    IHttpContextAccessor contextAccessor,
    IDeliveryRequestRepository requests,
    IDriverRepository drivers,
    IFleetOperatorRepository operators,
    IDroneRepository drones,
    IAddressRepository addresses,
    IDriverOfferRepository driverOffers,
    IDroneOfferRepository droneOffers)
{
    private ClaimsPrincipal Principal => contextAccessor.HttpContext!.User;
    public Guid UserId => Principal.Identity?.IsAuthenticated == true
        && Guid.TryParse(Principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && id != Guid.Empty
        ? id : throw new UnauthorizedAccessException("Identidade de usuario invalida.");

    private bool CanManage => Principal.IsInRole("Admin") || Principal.IsInRole("Ops");
    private bool CanRead => CanManage || Principal.IsInRole("Support");

    public void RequireSelf(Guid userId)
    {
        if (UserId != userId) throw new ForbiddenException();
    }

    public async Task RequireAddressAsync(Guid addressId, CancellationToken cancellationToken)
    {
        var userId = UserId;
        var address = await addresses.GetByIdAsync(addressId, cancellationToken)
            ?? throw new KeyNotFoundException("Endereco nao encontrado.");
        if (address.UserId != userId) throw new ForbiddenException();
    }

    public async Task RequireCustomerAsync(Guid requestId, CancellationToken cancellationToken, bool readOnly = false)
    {
        var userId = UserId;
        var request = await requests.GetByIdAsync(requestId, cancellationToken)
            ?? throw new KeyNotFoundException("Solicitacao nao encontrada.");
        if (request.CustomerId != userId && !(readOnly ? CanRead : CanManage))
            throw new ForbiddenException();
    }

    public async Task RequireDriverAsync(Guid driverId, CancellationToken cancellationToken)
    {
        var userId = UserId;
        var driver = await drivers.GetByIdAsync(driverId, cancellationToken)
            ?? throw new KeyNotFoundException("Entregador nao encontrado.");
        if (driver.UserId != userId && !CanManage) throw new ForbiddenException();
    }

    public async Task RequireOperatorAsync(Guid operatorId, CancellationToken cancellationToken)
    {
        var userId = UserId;
        var fleetOperator = await operators.GetByIdAsync(operatorId, cancellationToken)
            ?? throw new KeyNotFoundException("Operador nao encontrado.");
        // Legacy operators have no owner and remain staff-managed until explicitly linked.
        if (fleetOperator.UserId != userId && !CanManage) throw new ForbiddenException();
    }

    public async Task RequireDroneAsync(Guid droneId, CancellationToken cancellationToken)
    {
        var drone = await drones.GetByIdAsync(droneId, cancellationToken)
            ?? throw new KeyNotFoundException("Drone nao encontrado.");
        await RequireOperatorAsync(drone.FleetOperatorId, cancellationToken);
    }

    public async Task RequireSelectedProviderAsync(Guid requestId, CancellationToken cancellationToken)
    {
        _ = UserId;
        var request = await requests.GetByIdAsync(requestId, cancellationToken)
            ?? throw new KeyNotFoundException("Solicitacao nao encontrada.");
        if (CanManage) return;
        if (request.SelectedOfferId is not Guid offerId) throw new ForbiddenException();

        if (request.DeliveryMode == DeliveryMode.Driver)
        {
            var offer = await driverOffers.GetByIdAsync(offerId, cancellationToken);
            if (offer is null || offer.DeliveryRequestId != requestId || offer.Status != OfferStatus.Accepted)
                throw new ForbiddenException();
            await RequireDriverAsync(offer.DriverId, cancellationToken);
        }
        else
        {
            var offer = await droneOffers.GetByIdAsync(offerId, cancellationToken);
            if (offer is null || offer.DeliveryRequestId != requestId || offer.Status != OfferStatus.Accepted)
                throw new ForbiddenException();
            await RequireOperatorAsync(offer.FleetOperatorId, cancellationToken);
            await RequireDroneAsync(offer.DroneId, cancellationToken);
        }
    }
}
