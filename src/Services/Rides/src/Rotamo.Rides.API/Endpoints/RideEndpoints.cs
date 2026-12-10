using Microsoft.AspNetCore.Http.HttpResults;
using Rotamo.Rides.API.Dtos;
using Rotamo.Rides.Application.Handlers;

namespace Rotamo.Rides.API.Endpoints;

/// <summary>The ride routes.</summary>
internal static class RideEndpoints
{
    /// <summary>Maps <c>/rides</c>.</summary>
    /// <param name="app">The route builder.</param>
    /// <returns>The same route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapRideEndpoints(this IEndpointRouteBuilder app)
    {
        var rides = app.MapGroup("/rides");

        rides.MapGet("/", ListAsync);

        rides.MapGet("/vehicle/{vehicleId:guid}", ListByVehicleAsync);

        rides.MapGet("/{id:guid}", GetAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        rides.MapPost("/", StartAsync)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        rides.MapPatch("/{id:guid}/finish", FinishAsync)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        rides.MapPatch("/{id:guid}/cancel", CancelAsync)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Ok<List<RideResponse>>> ListAsync(
        ListRidesHandler handler,
        CancellationToken cancellationToken)
    {
        var rides = await handler.HandleAsync(cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(rides.Select(RideResponse.From).ToList());
    }

    private static async Task<Ok<List<RideResponse>>> ListByVehicleAsync(
        Guid vehicleId,
        ListVehicleRidesHandler handler,
        CancellationToken cancellationToken)
    {
        var rides = await handler.HandleAsync(vehicleId, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(rides.Select(RideResponse.From).ToList());
    }

    private static async Task<Ok<RideResponse>> GetAsync(
        Guid id,
        GetRideHandler handler,
        CancellationToken cancellationToken)
    {
        var ride = await handler.HandleAsync(id, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(RideResponse.From(ride));
    }

    private static async Task<Created<RideResponse>> StartAsync(
        CreateRideRequest request,
        StartRideHandler handler,
        CancellationToken cancellationToken)
    {
        var ride = await handler.HandleAsync(request.VehicleId, cancellationToken).ConfigureAwait(false);
        return TypedResults.Created($"/rides/{ride.Id}", RideResponse.From(ride));
    }

    private static async Task<Ok<RideResponse>> FinishAsync(
        Guid id,
        FinishRideHandler handler,
        CancellationToken cancellationToken)
    {
        var ride = await handler.HandleAsync(id, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(RideResponse.From(ride));
    }

    private static async Task<Ok<RideResponse>> CancelAsync(
        Guid id,
        CancelRideHandler handler,
        CancellationToken cancellationToken)
    {
        var ride = await handler.HandleAsync(id, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok(RideResponse.From(ride));
    }
}
