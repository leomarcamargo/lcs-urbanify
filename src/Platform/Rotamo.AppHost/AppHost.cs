var builder = DistributedApplication.CreateBuilder(args);

// Local infrastructure. Every resource listens on a fixed host port, so tools and the generated Compose file can rely
// on the same addresses. Image tags are pinned: a new tag is a reviewed change.
//
// Containers with a persistent lifetime and a data volume survive AppHost restarts. Their passwords are read from the
// AppHost user secrets (Parameters:<name>); the dashboard asks for any value that is missing. Changing a password
// after the first run requires removing the container and its volume, because the server keeps the original one.

var sqlPassword = builder.AddParameter("sql-password", secret: true);

builder.AddSqlServer("sql", sqlPassword, port: 14333)
    .WithImageTag("2025-CU9-ubuntu-24.04")
    .WithDataVolume("rotamo-sql-data")
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddRedis("redis", port: 6380)
    .WithImageTag("8.12.2")
    .WithDataVolume("rotamo-redis-data")
    .WithLifetime(ContainerLifetime.Persistent);

var rabbitMqUser = builder.AddParameter("rabbitmq-user", secret: true);
var rabbitMqPassword = builder.AddParameter("rabbitmq-password", secret: true);

builder.AddRabbitMQ("rabbitmq", rabbitMqUser, rabbitMqPassword, port: 5672)
    .WithManagementPlugin(port: 15672)
    .WithImageTag("4.4.1-management")
    .WithDataVolume("rotamo-rabbitmq-data")
    .WithLifetime(ContainerLifetime.Persistent);

// Only the Blob service is used (profile photos, vehicle images, raw telemetry, receipts). The "blobs" resource is
// what services reference, and it carries the health check shown in the dashboard.
builder.AddAzureStorage("storage")
    .RunAsEmulator(azurite => azurite
        .WithBlobPort(10000)
        .WithDataVolume("rotamo-azurite-data")
        .WithLifetime(ContainerLifetime.Persistent))
    .AddBlobs("blobs");

// Mailpit keeps no data between runs: it only captures the e-mails sent during a session. The integration already
// adds its /readyz health check.
builder.AddMailPit("mailpit", httpPort: 8025, smtpPort: 1025);

await builder.Build().RunAsync().ConfigureAwait(false);
