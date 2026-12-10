using System.Text.Json.Serialization;
using Rotamo.Fleet.API.Endpoints;
using Rotamo.Fleet.API.ErrorHandling;
using Rotamo.Fleet.API.Extensions;
using Rotamo.Fleet.Infrastructure.Data.Extensions;
using Rotamo.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddFleetData();
builder.Services.AddFleetHandlers();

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
app.MapVehicleEndpoints();

await app.RunAsync().ConfigureAwait(false);
