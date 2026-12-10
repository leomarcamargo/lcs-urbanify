using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Rotamo.BuildingBlocks.Tests.Fakes;
using Rotamo.Infrastructure.Persistence.Interceptors;
using Shouldly;

namespace Rotamo.BuildingBlocks.Tests.Interceptors;

public sealed class AuditSaveChangesInterceptorTests
{
    private static readonly DateTimeOffset _start = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Saving_a_new_entity_sets_CreatedAt_and_leaves_UpdatedAt_empty()
    {
        var clock = new FakeTimeProvider(_start);
        await using var context = CreateContext(clock);

        var note = new Note("first");
        context.Notes.Add(note);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        note.CreatedAt.ShouldBe(_start);
        note.UpdatedAt.ShouldBeNull();
    }

    [Fact]
    public async Task Saving_a_changed_entity_sets_UpdatedAt_and_keeps_CreatedAt()
    {
        var clock = new FakeTimeProvider(_start);
        await using var context = CreateContext(clock);
        var note = new Note("first");
        context.Notes.Add(note);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        clock.Advance(TimeSpan.FromHours(2));
        note.Rename("second");
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        note.CreatedAt.ShouldBe(_start);
        note.UpdatedAt.ShouldBe(_start.AddHours(2));
    }

    [Fact]
    public void Synchronous_save_is_also_stamped()
    {
        var clock = new FakeTimeProvider(_start);
        using var context = CreateContext(clock);

        var note = new Note("first");
        context.Notes.Add(note);
        context.SaveChanges();

        note.CreatedAt.ShouldBe(_start);
    }

    [Fact]
    public async Task Entities_that_are_not_auditable_are_ignored()
    {
        var clock = new FakeTimeProvider(_start);
        await using var context = CreateContext(clock);

        context.Plain.Add(new PlainEntity { Id = 1 });

        await Should.NotThrowAsync(() => context.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    private static TestDbContext CreateContext(TimeProvider clock)
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditSaveChangesInterceptor(clock))
            .Options;
        return new TestDbContext(options);
    }
}
