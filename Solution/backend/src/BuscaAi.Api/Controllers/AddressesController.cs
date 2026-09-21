using BuscaAi.Api.Authorization;
using BuscaAi.Application.Customers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/addresses")]
public sealed class AddressesController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
        => Ok(await sender.Send(new ListCustomerAddressesQuery(access.UserId), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateAddressRequest request, CancellationToken cancellationToken)
    {
        var id = await sender.Send(new CreateCustomerAddressCommand(access.UserId, request.Street, request.Number,
            request.City, request.State, request.ZipCode, request.Latitude, request.Longitude, request.Complement), cancellationToken);
        return CreatedAtAction(nameof(List), new { id });
    }
}
public record CreateAddressRequest(string Street, string Number, string City, string State,
    string ZipCode, [property: JsonRequired] double Latitude, [property: JsonRequired] double Longitude, string? Complement = null);
