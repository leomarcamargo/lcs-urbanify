using System.Text.Json.Serialization;
using Rotamo.Infrastructure.CrossCutting.Redis.Extensions;
using Rotamo.Rides.API.Clients;
using Rotamo.Rides.API.Endpoints;
using Rotamo.Rides.API.ErrorHandling;
using Rotamo.Rides.API.Extensions;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Infrastructure.Data.Extensions;
using Rotamo.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRidesData();
builder.AddRedisClient("redis");
builder.Services.AddRedisDistributedLock();
builder.Services.AddRidesHandlers();

// "fleet" is resolved by service discovery.
builder.Services.AddHttpClient<IFleetClient, FleetClient>(client => client.BaseAddress = new Uri("http://fleet"));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.MapRideEndpoints();

await app.RunAsync().ConfigureAwait(false);
