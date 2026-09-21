using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class Station : BaseEntity
{
    public string Name { get; private set; } = null!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public int Capacity { get; private set; }

    private Station() { }

    public Station(string name, double latitude, double longitude, int capacity)
    {
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        Capacity = capacity;
    }
}
