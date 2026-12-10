using Rotamo.Infrastructure.Persistence.Abstractions;


namespace Rotamo.BuildingBlocks.Tests.Fakes;

internal sealed class Note(string text) : IAuditable
{
    public int Id { get; private set; }

    public string Text { get; private set; } = text;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public void Rename(string text) => Text = text;
}
