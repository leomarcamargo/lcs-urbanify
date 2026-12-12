using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Rotamo.Rides.API.Requests;
using Rotamo.Rides.Application.Commands.CancelRide;
using Rotamo.Rides.Application.Commands.FinishRide;
using Rotamo.Rides.Application.Commands.StartRide;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Queries.GetAllRides;
using Rotamo.Rides.Application.Queries.GetRideById;
using Rotamo.Rides.Application.Queries.GetRidesByVehicle;

namespace Rotamo.Rides.API.Endpoints;

/// <summary>The ride routes.</summary>
internal static class RideEndpoints
{
    // Stands in for the token subject until Accounts and the gateway arrive.
    private const string RiderIdHeader = "X-Rider-Id";

    /// <summary>Maps <c>/rides</c>.</summary>
    /// <param name="app">The route builder.</param>
    /// <returns>The same route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapRideEndpoints(this IEndpointRouteBuilder app)
    {
        var rides = app.MapGroup("/rides");

        rides.MapGet("/", GetAllAsync);

        rides.MapGet("/vehicle/{vehicleId:guid}", GetByVehicleAsync);

        rides.MapGet("/{id:guid}", GetByIdAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        rides.MapPost("/", StartAsync)
            .ProducesValidationProblem()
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

    private static async Task<Ok<IReadOnlyList<RideDto>>> GetAllAsync(
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetAllRidesQuery(), cancellationToken));

    private static async Task<Ok<IReadOnlyList<RideDto>>> GetByVehicleAsync(
        Guid vehicleId,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetRidesByVehicleQuery(vehicleId), cancellationToken));

    private static async Task<Ok<RideDto>> GetByIdAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetRideByIdQuery(id), cancellationToken));

    private static async Task<Created<RideDto>> StartAsync(
        StartRideRequest request,
        [FromHeader(Name = RiderIdHeader)] string? riderId,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        // A missing or malformed header becomes an empty id, which the validator refuses with a 400.
        var parsedRiderId = Guid.TryParse(riderId, out var parsed) ? parsed : Guid.Empty;
        var command = new StartRideCommand(request.VehicleId, parsedRiderId);
        var ride = await mediator.Send(command, cancellationToken);
        return TypedResults.Created($"/rides/{ride.Id}", ride);
    }

    private static async Task<Ok<RideDto>> FinishAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new FinishRideCommand(id), cancellationToken));

    private static async Task<Ok<RideDto>> CancelAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new CancelRideCommand(id), cancellationToken));
}
