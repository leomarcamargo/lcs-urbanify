using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using Rotamo.Fleet.API.Dtos;
using Rotamo.Fleet.Application.Commands.CreateVehicle;
using Rotamo.Fleet.Application.Commands.UpdateVehicleStatus;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Queries.GetAllVehicles;
using Rotamo.Fleet.Application.Queries.GetVehicleById;
using Rotamo.Fleet.Application.Queries.GetVehicleStatus;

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

        vehicles.MapGet("/", GetAllAsync);

        vehicles.MapGet("/{id:guid}", GetByIdAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapGet("/{id:guid}/status", GetStatusAsync)
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapPatch("/{id:guid}/status", UpdateStatusAsync)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapPost("/", CreateAsync)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Ok<IReadOnlyList<VehicleDto>>> GetAllAsync(
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetAllVehiclesQuery(), cancellationToken).ConfigureAwait(false));

    private static async Task<Ok<VehicleDto>> GetByIdAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetVehicleByIdQuery(id), cancellationToken).ConfigureAwait(false));

    private static async Task<Ok<GetVehicleStatusResult>> GetStatusAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await mediator.Send(new GetVehicleStatusQuery(id), cancellationToken).ConfigureAwait(false));

    private static async Task<Ok> UpdateStatusAsync(
        Guid id,
        UpdateVehicleStatusRequest request,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateVehicleStatusCommand(id, request.Status), cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok();
    }

    private static async Task<Created<VehicleDto>> CreateAsync(
        CreateVehicleCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var vehicle = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return TypedResults.Created($"/vehicles/{vehicle.Id}", vehicle);
    }
}
