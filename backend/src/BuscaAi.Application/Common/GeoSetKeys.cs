namespace BuscaAi.Application.Common;

// Chaves dos GEO sets no Redis usadas para localizar entregadores e drones próximos (seção 15 do PRODUCT_SPEC).
public static class GeoSetKeys
{
    public const string Drivers = "geo:drivers";
    public const string Drones = "geo:drones";
}
