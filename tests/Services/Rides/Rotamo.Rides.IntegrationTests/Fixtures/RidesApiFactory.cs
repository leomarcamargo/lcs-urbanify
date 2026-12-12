using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Rides.Infrastructure.Data.Contexts;
using Rotamo.Rides.IntegrationTests.Fakes;
using Testcontainers.MsSql;
using Testcontainers.Redis;

namespace Rotamo.Rides.IntegrationTests.Fixtures;

/// <summary>Hosts the Rides API against SQL Server and Redis containers, with a fake Fleet. Requires Docker.</summary>
public sealed class RidesApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-CU9-ubuntu-24.04").Build();
    private readonly RedisContainer _redisContainer = new RedisBuilder("redis:8.12.2").Build();

    public FakeFleetHandler FleetHandler { get; } = new();

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_sqlContainer.StartAsync(), _redisContainer.StartAsync());

        // The API never migrates (Rotamo.Setup does), so the test applies the migrations itself.
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<RidesDbContext>().Database.MigrateAsync();
    }

    /// <summary>Stops the Redis container, as an outage would. It is not started again.</summary>
    /// <returns>A task that completes when Redis is down.</returns>
    public Task StopRedisAsync() => _redisContainer.StopAsync();

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = new SqlConnectionStringBuilder(_sqlContainer.GetConnectionString()) { InitialCatalog = "rides-db" };
        builder.UseSetting("ConnectionStrings:rides-db", connectionString.ConnectionString);
        builder.UseSetting("ConnectionStrings:redis", _redisContainer.GetConnectionString());
        builder.ConfigureTestServices(services =>
            services.ConfigureHttpClientDefaults(http => http.ConfigurePrimaryHttpMessageHandler(() => FleetHandler)));
    }
}
