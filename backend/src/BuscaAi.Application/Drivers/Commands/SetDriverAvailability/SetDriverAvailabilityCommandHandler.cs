using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using MediatR;

namespace BuscaAi.Application.Drivers.Commands.SetDriverAvailability;

public class SetDriverAvailabilityCommandHandler(
    IDriverRepository driverRepository,
    IGeoLocationService geoLocationService) : IRequestHandler<SetDriverAvailabilityCommand>
{
    public async Task Handle(SetDriverAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var driver = await driverRepository.GetByIdAsync(request.DriverId, cancellationToken)
            ?? throw new KeyNotFoundException($"Entregador '{request.DriverId}' não encontrado.");

        if (request.IsOnline)
        {
            driver.GoOnline();
            if (driver.LastLatitude is double latitude && driver.LastLongitude is double longitude)
            {
                await geoLocationService.UpdateLocationAsync(GeoSetKeys.Drivers, driver.Id.ToString(), latitude, longitude, cancellationToken);
            }
        }
        else
        {
            driver.GoOffline();
            await geoLocationService.RemoveAsync(GeoSetKeys.Drivers, driver.Id.ToString(), cancellationToken);
        }

        await driverRepository.UpdateAsync(driver, cancellationToken);
    }
}
