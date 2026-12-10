using Aspire.Hosting.Docker.Resources.ServiceNodes;

namespace Rotamo.AppHost.Compose;

/// <summary>
/// The container healthchecks of the generated Compose file. Aspire probes its resources from the AppHost, so Compose
/// needs its own. Each command only uses tools that the image already has.
/// </summary>
/// <remarks>
/// Compose replaces <c>${NAME}</c> with a value of the <c>.env</c> file, and turns <c>$$NAME</c> into a variable that
/// the shell inside the container expands.
/// </remarks>
internal static class ComposeHealthchecks
{
    public static Healthcheck SqlServer => Create(
        "CMD-SHELL",
        "/opt/mssql-tools18/bin/sqlcmd -C -b -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -Q \"SELECT 1\"");

    public static Healthcheck Redis => Create(
        "CMD-SHELL",
        "redis-cli --no-auth-warning -a \"$$REDIS_PASSWORD\" ping | grep -q PONG");

    public static Healthcheck RabbitMq => Create("CMD", "rabbitmq-diagnostics", "-q", "check_port_connectivity");

    public static Healthcheck Azurite => Create(
        "CMD",
        "node",
        "-e",
        "require('net').connect(10000,'127.0.0.1').on('connect',()=>process.exit(0)).on('error',()=>process.exit(1))");

    public static Healthcheck MailPit => Create("CMD", "/mailpit", "readyz");

    public static Healthcheck Keycloak => Http("9000", "/health/ready");

    // The seed runs after the server starts answering, so the check reads the seeded secret instead of the server status.
    public static Healthcheck OpenBao => Create(
        "CMD-SHELL",
        "BAO_TOKEN=\"$$BAO_DEV_ROOT_TOKEN_ID\" bao kv get secret/rotamo/sample/example > /dev/null");

    /// <summary>Checks that an HTTP GET answers 200, with bash alone: the images have neither curl nor wget.</summary>
    /// <param name="port">The container port, or the <c>${NAME}</c> placeholder that holds it.</param>
    /// <param name="path">The path to request.</param>
    /// <returns>The healthcheck.</returns>
    public static Healthcheck Http(
        string port,
        string path) => Create(
            "CMD",
            "bash",
            "-c",
            $@"exec 3<>/dev/tcp/127.0.0.1/{port} && printf 'GET {path} HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n' >&3 && head -n 1 <&3 | grep -q ' 200 '");

    private static Healthcheck Create(params string[] test) => new()
    {
        Test = [.. test],
        Interval = "5s",
        Timeout = "5s",
        Retries = 30,
        StartPeriod = "10s",
    };
}
