using FluentValidation;

namespace Rotamo.Fleet.Application.Queries.ListVehicles;

/// <summary>The input rules of <see cref="ListVehiclesQuery"/>.</summary>
public sealed class ListVehiclesQueryValidator : AbstractValidator<ListVehiclesQuery>
{
    private const int MaximumPageSize = 100;

    /// <summary>Declares the rules.</summary>
    public ListVehiclesQueryValidator()
    {
        RuleFor(query => query.Status).IsInEnum();
        RuleFor(query => query.Category).IsInEnum();
        RuleFor(query => query.EnergyType).IsInEnum();

        // The upper limit keeps the number of skipped rows within an int.
        RuleFor(query => query.Page).InclusiveBetween(1, int.MaxValue / MaximumPageSize);
        RuleFor(query => query.PageSize).InclusiveBetween(1, MaximumPageSize);
    }
}
