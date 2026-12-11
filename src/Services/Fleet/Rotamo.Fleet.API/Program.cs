using Rotamo.Fleet.API.Endpoints;
using Rotamo.Fleet.API.Jobs;
using Rotamo.Fleet.Application.Extensions;
using Rotamo.Fleet.Application.Options;
using Rotamo.Fleet.Infrastructure.Data.Extensions;
using Rotamo.Infrastructure.Api.Extensions;
using Rotamo.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddFleetData();
builder.Services.AddFleetApplication();
builder.Services.AddApiDefaults();
builder.Services.AddOpenApi();
builder.Services.AddOptions<ReservationOptions>()
    .BindConfiguration(ReservationOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<ReservationExpiryJob>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapDefaultEndpoints();
app.MapVehicleEndpoints();
app.MapReservationEndpoints();

await app.RunAsync();
