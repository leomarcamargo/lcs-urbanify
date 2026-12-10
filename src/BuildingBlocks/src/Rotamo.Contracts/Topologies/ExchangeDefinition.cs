namespace Rotamo.Contracts.Topologies;

/// <summary>A topic exchange owned by one bounded context, such as <c>rotamo.rides</c>.</summary>
/// <param name="Name">The exchange name.</param>
public sealed record ExchangeDefinition(string Name);
