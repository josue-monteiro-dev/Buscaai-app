using BuscaAi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Persistence;

public class BuscaAiDbContext(DbContextOptions<BuscaAiDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<FleetOperator> FleetOperators => Set<FleetOperator>();
    public DbSet<Drone> Drones => Set<Drone>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<DeliveryRequest> DeliveryRequests => Set<DeliveryRequest>();
    public DbSet<DriverOffer> DriverOffers => Set<DriverOffer>();
    public DbSet<DroneOffer> DroneOffers => Set<DroneOffer>();
    public DbSet<FlightPlan> FlightPlans => Set<FlightPlan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BuscaAiDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
