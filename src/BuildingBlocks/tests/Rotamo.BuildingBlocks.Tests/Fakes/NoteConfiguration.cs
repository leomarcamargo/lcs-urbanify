using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rotamo.Infrastructure.Persistence.Configurations;

namespace Rotamo.BuildingBlocks.Tests.Fakes;

internal sealed class NoteConfiguration : EntityConfiguration<Note>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Note> builder) => builder.HasKey(note => note.Id);
}
