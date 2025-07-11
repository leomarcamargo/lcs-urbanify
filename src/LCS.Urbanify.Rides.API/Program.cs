using LCS.Urbanify.Rides.API.Client.Vehicles;
using LCS.Urbanify.Rides.API.Data.Contexts;
using LCS.Urbanify.Rides.API.Data.Repositories;
using LCS.Urbanify.Rides.API.Endpoint;
using LCS.Urbanify.Rides.API.Service;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;
using System.Text.Json.Serialization;
using LCS.Urbanify.Core.LIB.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCustomJsonOptions();

var redisConnectionString = builder.Configuration.GetConnectionString("redis");
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));

builder.Services.AddSingleton<IDistributedLockFactory>(sp =>
{
    var multiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
    var redLockMultiplexer = new RedLockMultiplexer(multiplexer);
    return RedLockFactory.Create(new List<RedLockMultiplexer>
    {
        redLockMultiplexer
    });
});

var connectionString = builder.Configuration.GetConnectionString("ride-db");
builder.Services.AddDbContext<RidesDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddHttpClient<VehiclesApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://vehicles");
});

builder.Services.AddScoped<RideRepository>();
builder.Services.AddScoped<RideService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapDefaultEndpoints(); 
app.MapRideEndpoints();

// Migrate database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RidesDbContext>();
    db.Database.Migrate();
}

app.Run();

