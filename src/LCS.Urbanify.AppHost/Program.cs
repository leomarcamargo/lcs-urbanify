var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis")
    .WithRedisInsight()
    .WithLifetime(ContainerLifetime.Persistent);

var sqlServer = builder.AddSqlServer("sql-server")
    .WithLifetime(ContainerLifetime.Persistent);

var rideDatabase = sqlServer.AddDatabase("ride-db");
var vehicleDatabase = sqlServer.AddDatabase("vehicle-db");

var vehiclesApi = builder.AddProject<Projects.LCS_Urbanify_Vehicles_API>("vehicles")
    .WithReference(redis)
    .WithReference(vehicleDatabase)
    .WaitFor(redis)
    .WaitFor(vehicleDatabase);

builder.AddProject<Projects.LCS_Urbanify_Rides_API>("rides")
    .WithReference(redis)
    .WithReference(rideDatabase)
    .WithReference(vehiclesApi)
    .WaitFor(redis)
    .WaitFor(rideDatabase)
    .WaitFor(vehiclesApi);

builder.Build().Run();
