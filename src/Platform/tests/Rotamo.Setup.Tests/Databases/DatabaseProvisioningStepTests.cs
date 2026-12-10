using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Rotamo.Setup.Catalogs;
using Rotamo.Setup.Databases;
using Rotamo.Setup.Options;
using Shouldly;
using Testcontainers.MsSql;

namespace Rotamo.Setup.Tests.Databases;

/// <summary>Runs the step against a real SQL Server container. Requires Docker.</summary>
public sealed class DatabaseProvisioningStepTests : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-CU9-ubuntu-24.04").Build();

    public async ValueTask InitializeAsync() => await _sql.StartAsync();

    public async ValueTask DisposeAsync() => await _sql.DisposeAsync();

    [Fact]
    public async Task Creates_a_database_and_a_login_per_service_limited_to_its_own_database()
    {
        await CreateStep().RunAsync(TestContext.Current.CancellationToken);

        foreach (var service in ServiceCatalog.Services)
        {
            await using var connection = new SqlConnection(LoginConnectionString(service));
            await connection.OpenAsync(TestContext.Current.CancellationToken);
            (await ScalarAsync(connection, "SELECT DB_NAME()")).ShouldBe(ServiceCatalog.DatabaseOf(service));
        }

        // The fleet login has no user in the rides database, so it cannot read it.
        await using var fleet = new SqlConnection(LoginConnectionString("fleet"));
        await fleet.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = fleet.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM [rides-db].sys.tables";
        await Should.ThrowAsync<SqlException>(() => command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Can_run_again_and_applies_a_changed_password()
    {
        await CreateStep().RunAsync(TestContext.Current.CancellationToken);
        await CreateStep(passwordSuffix: "-changed").RunAsync(TestContext.Current.CancellationToken);

        await using var connection = new SqlConnection(LoginConnectionString("fleet", passwordSuffix: "-changed"));
        await Should.NotThrowAsync(() => connection.OpenAsync(TestContext.Current.CancellationToken));
    }

    private static string PasswordOf(
        string service,
        string suffix) => $"P@ssw0rd-{service}'{suffix}";

    private DatabaseProvisioningStep CreateStep(string passwordSuffix = "")
    {
        var options = new SetupOptions();
        foreach (var service in ServiceCatalog.Services)
        {
            options.Logins[service] = new LoginOptions { Password = PasswordOf(service, passwordSuffix) };
        }

        return new DatabaseProvisioningStep(
            _sql.GetConnectionString(),
            Microsoft.Extensions.Options.Options.Create(options),
            NullLogger<DatabaseProvisioningStep>.Instance);
    }

    private string LoginConnectionString(
        string service,
        string passwordSuffix = "")
    {
        var builder = new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            UserID = service,
            Password = PasswordOf(service, passwordSuffix),
            InitialCatalog = ServiceCatalog.DatabaseOf(service),
        };
        return builder.ConnectionString;
    }

    private static async Task<string?> ScalarAsync(
        SqlConnection connection,
        string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return (await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))?.ToString();
    }
}
