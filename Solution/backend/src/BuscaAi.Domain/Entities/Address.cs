using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class Address : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string Street { get; private set; } = null!;
    public string Number { get; private set; } = null!;
    public string? Complement { get; private set; }
    public string City { get; private set; } = null!;
    public string State { get; private set; } = null!;
    public string ZipCode { get; private set; } = null!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    private Address() { }

    public Address(string street, string number, string city, string state, string zipCode, double latitude, double longitude, string? complement = null, Guid? userId = null)
    {
        UserId = userId;
        Street = street;
        Number = number;
        Complement = complement;
        City = city;
        State = state;
        ZipCode = zipCode;
        Latitude = latitude;
        Longitude = longitude;
    }
}
