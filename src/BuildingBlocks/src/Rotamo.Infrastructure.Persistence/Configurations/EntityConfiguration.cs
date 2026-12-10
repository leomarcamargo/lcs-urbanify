using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rotamo.Infrastructure.Persistence.Abstractions;

namespace Rotamo.Infrastructure.Persistence.Configurations;

/// <summary>
/// Base class for entity mappings. It applies the shared conventions (audit columns and <c>rowversion</c>) and leaves
/// the entity-specific mapping to <see cref="ConfigureEntity"/>.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public abstract class EntityConfiguration<T> : IEntityTypeConfiguration<T>
    where T : class
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<T> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (typeof(IAuditable).IsAssignableFrom(typeof(T)))
        {
            builder.Property(nameof(IAuditable.CreatedAt)).IsRequired();
            builder.Property(nameof(IAuditable.UpdatedAt));
        }

        if (typeof(IVersioned).IsAssignableFrom(typeof(T)))
        {
            builder.Property(nameof(IVersioned.RowVersion)).IsRowVersion();
        }

        ConfigureEntity(builder);
    }

    /// <summary>Maps the properties, keys, indexes and relationships specific to <typeparamref name="T"/>.</summary>
    /// <param name="builder">The builder for the entity type.</param>
    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}
