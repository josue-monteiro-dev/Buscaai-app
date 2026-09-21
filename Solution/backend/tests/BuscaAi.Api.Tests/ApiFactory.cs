using System.Net.Http.Headers;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Auth;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;

namespace BuscaAi.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string databaseName = Guid.NewGuid().ToString();
    private static readonly JwtOptions Jwt = new()
    {
        Key = "integration-test-signing-key-not-for-production-123456789",
        Issuer = "buscaai-tests", Audience = "buscaai-tests", ExpirationMinutes = 5
    };

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Minimal hosting reads required settings before ConfigureWebHost services run.
        builder.ConfigureHostConfiguration(configuration => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=unused",
                ["ConnectionStrings:Redis"] = "localhost:6379",
                ["ApplyMigrations"] = "false",
                ["Jwt:Key"] = Jwt.Key,
                ["Jwt:Issuer"] = Jwt.Issuer,
                ["Jwt:Audience"] = Jwt.Audience
            }));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<BuscaAiDbContext>>();
            services.RemoveAll<BuscaAiDbContext>();
            services.AddDbContext<BuscaAiDbContext>(options => options.UseInMemoryDatabase(databaseName));
            services.RemoveAll<IGeoLocationService>();
            services.AddSingleton<IGeoLocationService, TestGeo>();
        });
    }

    public HttpClient Client(User? user = null)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        if (user is not null)
        {
            var (token, _) = new JwtTokenGenerator(Options.Create(Jwt)).GenerateToken(user);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    public async Task SeedAsync(params object[] entities)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BuscaAiDbContext>();
        db.AddRange(entities);
        await db.SaveChangesAsync();
    }

    public async Task<T> ReadAsync<T>(Guid id) where T : class
    {
        using var scope = Services.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<BuscaAiDbContext>().Set<T>().FindAsync(id))!;
    }

    private sealed class TestGeo : IGeoLocationService
    {
        public Task UpdateLocationAsync(string setKey, string memberId, double latitude, double longitude, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task RemoveAsync(string setKey, string memberId, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<IReadOnlyList<NearbyGeoResult>> FindNearbyAsync(string setKey, double latitude, double longitude, double radiusKm, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<NearbyGeoResult>>([]);
    }
}
