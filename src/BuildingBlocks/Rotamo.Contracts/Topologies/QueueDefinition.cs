namespace Rotamo.Contracts.Topologies;

/// <summary>A durable quorum queue owned by one consuming service, such as <c>billing.rides-events</c>.</summary>
/// <param name="Name">The queue name.</param>
public sealed record QueueDefinition(string Name);
