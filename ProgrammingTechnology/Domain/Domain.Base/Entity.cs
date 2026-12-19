namespace Domain.Base;

public abstract class Entity<TId>(TId id) where TId : struct, IEquatable<TId>
{
    public TId Id { get; } = id.Equals(default)
        ? throw new ArgumentOutOfRangeException(nameof(id), id, "Идентификатор не может быть пустым.")
        : id;
}
