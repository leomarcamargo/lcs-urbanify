using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rotamo.Setup.Abstractions;
using Rotamo.Setup.Catalogs;
using Rotamo.Setup.Options;

namespace Rotamo.Setup.Databases;

/// <summary>
/// Creates one database and one SQL login per service. The login can only use its own database, where it is the owner,
/// so a service can run its own migrations but cannot read another service's data.
/// </summary>
/// <param name="connectionString">The administrator connection string of the SQL Server instance.</param>
/// <param name="options">The Setup settings, with the login passwords.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class DatabaseProvisioningStep(
    string connectionString,
    IOptions<SetupOptions> options,
    ILogger<DatabaseProvisioningStep> logger) : ISetupStep
{
    // Runs in the master database. The password cannot be a parameter of CREATE LOGIN, so it is escaped as a literal;
    // names are validated beforehand and quoted with QUOTENAME.
    private const string Script = """
        DECLARE @sql nvarchar(max);
        DECLARE @db nvarchar(258) = QUOTENAME(@database);
        DECLARE @lg nvarchar(258) = QUOTENAME(@login);
        DECLARE @literal nvarchar(max) = N'N''' + REPLACE(@password, N'''', N'''''') + N'''';

        IF DB_ID(@database) IS NULL
        BEGIN
            SET @sql = N'CREATE DATABASE ' + @db;
            EXEC(@sql);
        END;

        IF SUSER_ID(@login) IS NULL
            SET @sql = N'CREATE LOGIN ' + @lg + N' WITH PASSWORD = ' + @literal + N', CHECK_POLICY = OFF';
        ELSE
            SET @sql = N'ALTER LOGIN ' + @lg + N' WITH PASSWORD = ' + @literal;
        EXEC(@sql);

        SET @sql = N'USE ' + @db + N';
            IF USER_ID(' + QUOTENAME(@login, '''') + N') IS NULL
                CREATE USER ' + @lg + N' FOR LOGIN ' + @lg + N';
            ALTER ROLE db_owner ADD MEMBER ' + @lg + N';';
        EXEC(@sql);
        """;

    /// <inheritdoc />
    public string Name => "SQL databases and logins";

    /// <inheritdoc />
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        foreach (var service in ServiceCatalog.Services)
        {
            if (!options.Value.Logins.TryGetValue(service, out var login))
            {
                throw new InvalidOperationException($"No login password is configured for the '{service}' service.");
            }

            var database = SqlIdentifier.Validate(ServiceCatalog.DatabaseOf(service));
            var loginName = SqlIdentifier.Validate(service);

            await using var command = connection.CreateCommand();
            command.CommandText = Script;
            command.Parameters.AddWithValue("@database", database);
            command.Parameters.AddWithValue("@login", loginName);
            command.Parameters.AddWithValue("@password", login.Password);

            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            LogProvisioned(logger, database, loginName);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Database {Database} and login {Login} are ready.")]
    private static partial void LogProvisioned(
        ILogger logger,
        string database,
        string login);
}
