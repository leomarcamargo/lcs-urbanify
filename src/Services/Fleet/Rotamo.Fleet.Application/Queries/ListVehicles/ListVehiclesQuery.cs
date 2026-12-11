using Mediator;
using Rotamo.Application.Core.Pagination;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Queries.ListVehicles;

/// <summary>Lists one page of the vehicles that match the filters.</summary>
/// <param name="Status">Only this status, when given.</param>
/// <param name="Category">Only this category, when given.</param>
/// <param name="EnergyType">Only this energy type, when given.</param>
/// <param name="Page">The page number, starting at 1.</param>
/// <param name="PageSize">How many vehicles a page holds.</param>
public sealed record ListVehiclesQuery(
    VehicleStatus? Status,
    VehicleCategory? Category,
    EnergyType? EnergyType,
    int Page,
    int PageSize) : IRequest<PagedResult<VehicleDto>>;
