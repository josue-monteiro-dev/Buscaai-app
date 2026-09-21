using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.Stations.Commands.CreateStation;

public class CreateStationCommandHandler(IStationRepository stationRepository)
    : IRequestHandler<CreateStationCommand, Guid>
{
    public async Task<Guid> Handle(CreateStationCommand request, CancellationToken cancellationToken)
    {
        var station = new Station(request.Name, request.Latitude, request.Longitude, request.Capacity);
        await stationRepository.AddAsync(station, cancellationToken);

        return station.Id;
    }
}
