namespace Rotamo.Application.Core.Pagination;

/// <summary>One page of a list.</summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="Items">The items of the page.</param>
/// <param name="Page">The page number, starting at 1.</param>
/// <param name="PageSize">How many items a page holds.</param>
/// <param name="TotalCount">How many items all the pages hold.</param>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
