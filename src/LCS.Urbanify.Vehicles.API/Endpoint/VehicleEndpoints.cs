using LCS.Urbanify.Vehicles.API.DTO;
using LCS.Urbanify.Vehicles.API.Service;

namespace LCS.Urbanify.Vehicles.API.Endpoint;

public static class VehicleEndpoints
{
    public static WebApplication MapVehicleEndpoints(this WebApplication app)
    {
        app.MapGet("/vehicles", async (VehicleService vehicleService) =>
            {
                var vehicles = await vehicleService.GetAllAsync();
                var result = vehicles.Select(vehicle => new VehicleDto
                {
                    Id = vehicle.Id,
                    Plate = vehicle.Plate,
                    Status = vehicle.Status
                });
                return Results.Ok(result);
            })
            .Produces<List<VehicleDto>>();

        app.MapGet("/vehicles/{id:guid}", async (Guid id,
                VehicleService vehicleService) =>
            {
                var vehicle = await vehicleService.GetByIdAsync(id);
                var vehicleDto = new VehicleDto
                {
                    Id = vehicle.Id,
                    Plate = vehicle.Plate,
                    Status = vehicle.Status
                };
                return Results.Ok(vehicleDto);
            })
            .Produces<VehicleDto>()
            .Produces(StatusCodes.Status404NotFound);

        app.MapGet("/vehicles/{id:guid}/status", async (Guid id,
                VehicleService vehicleService) =>
            {
                var vehicle = await vehicleService.GetByIdAsync(id);
                var vehicleStatusDto = new GetVehicleStatusDto
                {
                    Status = vehicle.Status
                };
                return Results.Ok(vehicleStatusDto);
            })
            .Produces<GetVehicleStatusDto>()
            .Produces(StatusCodes.Status404NotFound);

        app.MapPatch("/vehicles/{id:guid}/status", async (Guid id,
                UpdateVehicleStatusDto updateDto,
                VehicleService vehicleService) =>
            {
                await vehicleService.UpdateStatusAsync(id, updateDto.Status);
                return Results.Ok();
            })
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/vehicles", async (CreateVehicleDto createVehicle,
                VehicleService vehicleService) =>
            {
                var vehicle = await vehicleService.AddAsync(createVehicle.Plate, createVehicle.Status);
                var result = new VehicleDto
                {
                    Id = vehicle.Id,
                    Plate = vehicle.Plate,
                    Status = vehicle.Status
                };
                return Results.Created($"/vehicles/{vehicle.Id}", result);
            })
            .Produces<VehicleDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        return app;
    }
}