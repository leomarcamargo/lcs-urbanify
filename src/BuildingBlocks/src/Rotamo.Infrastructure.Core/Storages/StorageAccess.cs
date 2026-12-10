namespace Rotamo.Infrastructure.Core.Storages;

/// <summary>The operation a signed storage URL allows.</summary>
public enum StorageAccess
{
    /// <summary>Download the object.</summary>
    Read,

    /// <summary>Create or overwrite the object.</summary>
    Write,
}
