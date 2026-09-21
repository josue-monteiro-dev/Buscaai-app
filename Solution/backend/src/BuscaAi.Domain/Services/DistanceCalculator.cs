namespace BuscaAi.Domain.Services;

// Cálculo simples de distância em linha reta (Haversine), suficiente para a estimativa de preço do MVP.
public static class DistanceCalculator
{
    private const double EarthRadiusKm = 6371.0;

    public static double CalculateKm(double originLatitude, double originLongitude, double destinationLatitude, double destinationLongitude)
    {
        var deltaLatitude = DegreesToRadians(destinationLatitude - originLatitude);
        var deltaLongitude = DegreesToRadians(destinationLongitude - originLongitude);

        var a = Math.Sin(deltaLatitude / 2) * Math.Sin(deltaLatitude / 2)
                + Math.Cos(DegreesToRadians(originLatitude)) * Math.Cos(DegreesToRadians(destinationLatitude))
                * Math.Sin(deltaLongitude / 2) * Math.Sin(deltaLongitude / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}
