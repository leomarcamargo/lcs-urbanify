using LCS.Urbanify.Rides.API.DTO;
using LCS.Urbanify.Rides.API.Service;

namespace LCS.Urbanify.Rides.API.Endpoint;

public static class RideEndpoints
{
    public static WebApplication MapRideEndpoints(this WebApplication app)
    {
        app.MapGet("/rides", async (RideService rideService) =>
            {
                var rides = await rideService.GetAllAsync();
                var result = rides.Select(ride => new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                });
                return Results.Ok(result);
            })
            .Produces<List<RideDto>>();

        app.MapGet("/rides/{id:guid}", async (Guid id, RideService rideService) =>
            {
                var ride = await rideService.GetByIdAsync(id);
                if (ride is null)
                    return Results.NotFound(ride);
                
                var rideDto = new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                };
                return Results.Ok(rideDto);
            })
            .Produces<RideDto>()
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/rides", async (CreateRideDto createDto, RideService rideService) =>
            {
                var ride = await rideService.StartRideAsync(createDto);
                var result = new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                };
                return Results.Created($"/rides/{ride.Id}", result);
            })
            .Produces<RideDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);
        app.MapPatch("/rides/{id:guid}/finish", async (Guid id, RideService rideService) =>
            {
                var ride = await rideService.FinishRideAsync(id);
                var result = new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                };
                return Results.Ok(result);
            })
            .Produces<RideDto>()
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);

        app.MapPatch("/rides/{id:guid}/cancel", async (Guid id, RideService rideService) =>
            {
                var ride = await rideService.CancelRideAsync(id);
                var result = new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                };
                return Results.Ok(result);
            })
            .Produces<RideDto>()
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);

        app.MapGet("/rides/vehicle/{vehicleId:guid}", async (Guid vehicleId, RideService rideService) =>
            {
                var rides = await rideService.GetByVehicleIdAsync(vehicleId);
                var result = rides.Select(ride => new RideDto
                {
                    Id = ride.Id,
                    VehicleId = ride.VehicleId,
                    StartedAt = ride.StartedAt,
                    FinishedAt = ride.FinishedAt,
                    Status = ride.Status
                });
                return Results.Ok(result);
            })
            .Produces<List<RideDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}