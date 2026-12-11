using Microsoft.EntityFrameworkCore;

namespace Rotamo.BuildingBlocks.Tests.Fakes;

internal sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();

    public DbSet<PlainEntity> Plain => Set<PlainEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new NoteConfiguration());
}
