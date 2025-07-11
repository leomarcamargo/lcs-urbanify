namespace LCS.Urbanify.Core.LIB.Domain.Abstractions;

public abstract class BaseEntity : IEquatable<BaseEntity>
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public bool IsDeleted { get; set; }

    public bool Equals(BaseEntity? other)
    {
        return other != null && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as BaseEntity);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}