using MediatR;

namespace BuscaAi.Application.Stations.Commands.CreateStation;

public record CreateStationCommand(string Name, double Latitude, double Longitude, int Capacity) : IRequest<Guid>;
