namespace Rotamo.Contracts.Topologies;

/// <summary>Routes the messages of an exchange that match a routing key to a queue.</summary>
/// <param name="Exchange">The source exchange name.</param>
/// <param name="Queue">The destination queue name.</param>
/// <param name="RoutingKey">The versioned routing key, such as <c>ride.finished.v1</c>.</param>
public sealed record BindingDefinition(
    string Exchange,
    string Queue,
    string RoutingKey);
