using System.Security.Cryptography;

namespace BuscaAi.Domain.Services;

public static class PinGenerator
{
    public static string Generate() => RandomNumberGenerator.GetInt32(0, 10_000).ToString("D4");
}