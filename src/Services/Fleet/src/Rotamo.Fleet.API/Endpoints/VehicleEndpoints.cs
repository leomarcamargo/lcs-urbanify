using Microsoft.AspNetCore.Http.HttpResults;
using Rotamo.Fleet.API.Dtos;
using Rotamo.Fleet.Application.Handlers;

namespace Rotamo.Fleet.API.Endpoints;

/// <summary>The vehicle routes.</summary>
internal static class VehicleEndpoints
{
    /// <summary>Maps <c>/vehicles</c>.</summary>
    /// <param name="app">The route builder.</param>
    /// <returns>The same route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder app)
    {
        var vehicles = app.MapGroup("/vehicles");

        vehicles.MapGet("/", ListAsync);

        vehicles.MapGet("/{id:guid}", GetAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapGet("/{id:guid}/status", GetStatusAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapPatch("/{id:guid}/status", UpdateStatusAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapPost("/", CreateAsync)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Ok<List<VehicleResponse>>> ListAsync(
        ListVehiclesHandler handler,
        CancellationToken cancellationToken)
    {
        var vehicles = await handler.HandleAsync(cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(vehicles.Select(VehicleResponse.From).ToList());
    }

    private static async Task<Ok<VehicleResponse>> GetAsync(
        Guid id,
        GetVehicleHandler handler,
        CancellationToken cancellationToken)
    {
        var vehicle = await handler.HandleAsync(id, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(VehicleResponse.From(vehicle));
    }

    private static async Task<Ok<VehicleStatusResponse>> GetStatusAsync(
        Guid id,
        GetVehicleHandler handler,
        CancellationToken cancellationToken)
    {
        var vehicle = await handler.HandleAsync(id, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(new VehicleStatusResponse(vehicle.Status));
    }

    private static async Task<Ok> UpdateStatusAsync(
        Guid id,
        UpdateVehicleStatusRequest request,
        UpdateVehicleStatusHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(id, request.Status, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok();
    }

    private static async Task<Created<VehicleResponse>> CreateAsync(
        CreateVehicleRequest request,
        CreateVehicleHandler handler,
        CancellationToken cancellationToken)
    {
        var vehicle = await handler.HandleAsync(request.Plate, request.Status, cancellationToken).ConfigureAwait(false);
        return TypedResults.Created($"/vehicles/{vehicle.Id}", VehicleResponse.From(vehicle));
    }
}
