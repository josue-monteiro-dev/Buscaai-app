using BuscaAi.Application.DeliveryRequests.Commands.AdvanceDeliveryStatus;
using BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;
using BuscaAi.Application.FlightPlans.Commands.CreateFlightPlan;
using BuscaAi.Application.Matching.Queries.FindNearbyProviders;
using BuscaAi.Application.Offers.Commands.AcceptOffer;
using BuscaAi.Application.Offers.Commands.CreateDriverOffer;
using BuscaAi.Application.Offers.Commands.CreateDroneOffer;
using BuscaAi.Application.Offers.Queries.ListDeliveryRequestOffers;
using MediatR;
using BuscaAi.Api.Authorization;
using BuscaAi.Application.Customers;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/delivery-requests")]
public class DeliveryRequestsController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpGet("mine")]
    public async Task<IActionResult> ListMine(CancellationToken cancellationToken, [FromQuery] int page = 1)
        => Ok(await sender.Send(new ListCustomerDeliveriesQuery(access.UserId, page), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetCustomerDeliveryQuery(access.UserId, id), cancellationToken));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateDeliveryRequestCommand command, CancellationToken cancellationToken)
    {
        access.RequireSelf(command.CustomerId);
        await access.RequireAddressAsync(command.PickupAddressId, cancellationToken);
        await access.RequireAddressAsync(command.DeliveryAddressId, cancellationToken);
        var result = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AdvanceStatus(Guid id, AdvanceDeliveryStatusRequest request, CancellationToken cancellationToken)
    {
        await access.RequireSelectedProviderAsync(id, cancellationToken);
        await sender.Send(new AdvanceDeliveryStatusCommand(id, request.Status, request.Pin), cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/matches")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindMatches(Guid id, CancellationToken cancellationToken)
    {
        await access.RequireCustomerAsync(id, cancellationToken, readOnly: true);
        var matches = await sender.Send(new FindNearbyProvidersQuery(id), cancellationToken);
        return Ok(matches);
    }

    [HttpGet("{id:guid}/offers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListOffers(Guid id, CancellationToken cancellationToken)
    {
        await access.RequireCustomerAsync(id, cancellationToken, readOnly: true);
        var offers = await sender.Send(new ListDeliveryRequestOffersQuery(id), cancellationToken);
        return Ok(offers);
    }

    [HttpPost("{id:guid}/driver-offers")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDriverOffer(Guid id, CreateDriverOfferRequest request, CancellationToken cancellationToken)
    {
        await access.RequireDriverAsync(request.DriverId, cancellationToken);
        var offerId = await sender.Send(new CreateDriverOfferCommand(id, request.DriverId, request.ProposedPrice), cancellationToken);
        return CreatedAtAction(nameof(CreateDriverOffer), new { id, offerId }, new { id = offerId });
    }

    [HttpPost("{id:guid}/drone-offers")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDroneOffer(Guid id, CreateDroneOfferRequest request, CancellationToken cancellationToken)
    {
        await access.RequireOperatorAsync(request.FleetOperatorId, cancellationToken);
        await access.RequireDroneAsync(request.DroneId, cancellationToken);
        var offerId = await sender.Send(new CreateDroneOfferCommand(id, request.DroneId, request.FleetOperatorId, request.ProposedPrice), cancellationToken);
        return CreatedAtAction(nameof(CreateDroneOffer), new { id, offerId }, new { id = offerId });
    }

    [HttpPost("{id:guid}/offers/{offerId:guid}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AcceptOffer(Guid id, Guid offerId, CancellationToken cancellationToken)
    {
        await access.RequireCustomerAsync(id, cancellationToken);
        await sender.Send(new AcceptOfferCommand(id, offerId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/flight-plan")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFlightPlan(Guid id, CreateFlightPlanRequest request, CancellationToken cancellationToken)
    {
        await access.RequireSelectedProviderAsync(id, cancellationToken);
        await access.RequireDroneAsync(request.DroneId, cancellationToken);
        var flightPlanId = await sender.Send(new CreateFlightPlanCommand(id, request.DroneId), cancellationToken);
        return CreatedAtAction(nameof(CreateFlightPlan), new { id }, new { id = flightPlanId });
    }
}

public record CreateDriverOfferRequest(Guid DriverId, decimal ProposedPrice);

public record CreateDroneOfferRequest(Guid DroneId, Guid FleetOperatorId, decimal ProposedPrice);

public record CreateFlightPlanRequest(Guid DroneId);

public record AdvanceDeliveryStatusRequest(BuscaAi.Domain.Enums.DeliveryRequestStatus Status, string? Pin = null);

