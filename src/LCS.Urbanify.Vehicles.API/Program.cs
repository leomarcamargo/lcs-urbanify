using LCS.Urbanify.Vehicles.API.Data.Contexts;
using LCS.Urbanify.Vehicles.API.Data.Repositories;
using LCS.Urbanify.Vehicles.API.Endpoint;
using LCS.Urbanify.Vehicles.API.Service;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using LCS.Urbanify.Core.LIB.Extension;
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddCustomJsonOptions();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var connectionString = builder.Configuration.GetConnectionString("vehicle-db");
builder.Services.AddDbContext<VehiclesDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<VehicleService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapDefaultEndpoints();
app.MapVehicleEndpoints();

// Migrate database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VehiclesDbContext>();
    db.Database.Migrate();
}

app.Run();