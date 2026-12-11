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
        var timeProvider = new FakeTimeProvider(_start);
        await using var dbContext = CreateContext(timeProvider);

        var note = new Note("first");
        dbContext.Notes.Add(note);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        note.CreatedAt.ShouldBe(_start);
        note.UpdatedAt.ShouldBeNull();
    }

    [Fact]
    public async Task SaveChangesAsync_WhenTheEntityChanged_ShouldSetUpdatedAtAndKeepCreatedAt()
    {
        var timeProvider = new FakeTimeProvider(_start);
        await using var dbContext = CreateContext(timeProvider);
        var note = new Note("first");
        dbContext.Notes.Add(note);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        timeProvider.Advance(TimeSpan.FromHours(2));
        note.Rename("second");
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        note.CreatedAt.ShouldBe(_start);
        note.UpdatedAt.ShouldBe(_start.AddHours(2));
    }

    [Fact]
    public void SaveChanges_WhenCalledSynchronously_ShouldStampTheEntity()
    {
        var timeProvider = new FakeTimeProvider(_start);
        using var dbContext = CreateContext(timeProvider);

        var note = new Note("first");
        dbContext.Notes.Add(note);
        dbContext.SaveChanges();

        note.CreatedAt.ShouldBe(_start);
    }

    [Fact]
    public async Task SaveChangesAsync_WhenTheEntityIsNotAuditable_ShouldNotThrow()
    {
        var timeProvider = new FakeTimeProvider(_start);
        await using var dbContext = CreateContext(timeProvider);

        dbContext.Plain.Add(new PlainEntity { Id = 1 });

        await Should.NotThrowAsync(() => dbContext.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    private static TestDbContext CreateContext(TimeProvider timeProvider)
    {
        var dbContextOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditSaveChangesInterceptor(timeProvider))
            .Options;
        return new TestDbContext(dbContextOptions);
    }
}
