using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Infrastructure.Airspace;
using BuscaAi.Infrastructure.Auth;
using BuscaAi.Infrastructure.Auth.ExternalAuth;
using BuscaAi.Infrastructure.Geo;
using BuscaAi.Infrastructure.Persistence;
using BuscaAi.Infrastructure.Repositories;
using BuscaAi.Infrastructure.Weather;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace BuscaAi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não configurada.");

        services.AddDbContext<BuscaAiDbContext>(options => options.UseNpgsql(connectionString));

        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("ConnectionStrings:Redis não configurada.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProviderReadRepository, ProviderReadRepository>();
        services.AddScoped<IDeliveryRequestRepository, DeliveryRequestRepository>();
        services.AddScoped<IOperationsReadRepository, OperationsReadRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<IDroneRepository, DroneRepository>();
        services.AddScoped<IFleetOperatorRepository, FleetOperatorRepository>();
        services.AddScoped<IDriverOfferRepository, DriverOfferRepository>();
        services.AddScoped<IDroneOfferRepository, DroneOfferRepository>();
        services.AddScoped<IFlightPlanRepository, FlightPlanRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStationRepository, StationRepository>();
        services.AddSingleton<IGeoLocationService, RedisGeoLocationService>();
        services.AddSingleton<INoFlyZoneProvider, StaticNoFlyZoneProvider>();
        services.AddSingleton<IWeatherProvider, StaticWeatherProvider>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.Configure<ExternalAuthOptions>(configuration.GetSection(ExternalAuthOptions.SectionName));
        services.AddSingleton<IExternalAuthTokenValidator, ExternalAuthTokenValidator>();

        return services;
    }
}
