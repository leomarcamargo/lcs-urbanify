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
    public async Task SaveChangesAsync_WhenTheEntityIsNew_ShouldSetCreatedAtOnly()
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
    public async Task SaveChangesAsync_WhenTheEntityChanged_ShouldSetUpdatedAtAndKeepCreatedAt()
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
    public void SaveChanges_WhenCalledSynchronously_ShouldStampTheEntity()
    {
        var clock = new FakeTimeProvider(_start);
        using var context = CreateContext(clock);

        var note = new Note("first");
        context.Notes.Add(note);
        context.SaveChanges();

        note.CreatedAt.ShouldBe(_start);
    }

    [Fact]
    public async Task SaveChangesAsync_WhenTheEntityIsNotAuditable_ShouldNotThrow()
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
