using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using MediatR;

namespace BuscaAi.Application.Drivers.Commands.UpdateDriverLocation;

public class UpdateDriverLocationCommandHandler(
    IDriverRepository driverRepository,
    IGeoLocationService geoLocationService,
    IOperationsRealtimeNotifier operationsRealtimeNotifier) : IRequestHandler<UpdateDriverLocationCommand>
{
    public async Task Handle(UpdateDriverLocationCommand request, CancellationToken cancellationToken)
    {
        var driver = await driverRepository.GetByIdAsync(request.DriverId, cancellationToken)
            ?? throw new KeyNotFoundException($"Entregador '{request.DriverId}' não encontrado.");

        driver.UpdateLocation(request.Latitude, request.Longitude);
        await driverRepository.UpdateAsync(driver, cancellationToken);

        if (driver.IsOnline)
        {
            await geoLocationService.UpdateLocationAsync(GeoSetKeys.Drivers, driver.Id.ToString(), request.Latitude, request.Longitude, cancellationToken);
        }

        await operationsRealtimeNotifier.PublishDriverLocationUpdatedAsync(driver.Id, request.Latitude, request.Longitude, cancellationToken);
    }
}
