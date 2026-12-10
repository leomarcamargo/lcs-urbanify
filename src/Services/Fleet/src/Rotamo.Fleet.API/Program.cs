using Rotamo.Fleet.API.Endpoints;
using Rotamo.Fleet.Application.Extensions;
using Rotamo.Fleet.Infrastructure.Data.Extensions;
using Rotamo.Infrastructure.Api.Extensions;
using Rotamo.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddFleetData();
builder.Services.AddFleetApplication();
builder.Services.AddApiDefaults();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.MapVehicleEndpoints();

await app.RunAsync().ConfigureAwait(false);
